using System.Buffers.Binary;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace FullWorth.API.Services.Subscriptions;

public sealed class StripeBillingService(
    HttpClient httpClient,
    StripeBillingOptions options,
    FullWorthDbContext dbContext,
    IIdentityUserExistenceGateway userExistenceGateway,
    TimeProvider timeProvider,
    ILogger<StripeBillingService>? logger = null)
{
    private const string StripeApiBaseUrl = "https://api.stripe.com/v1/";
    private const string UserMetadataKey = "billwatch_user_id";
    private static readonly TimeSpan WebhookTolerance = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan WebhookReceiptRetention = TimeSpan.FromDays(32);
    private const int WebhookReceiptCleanupBatchSize = 500;

    public bool IsConfigured => options.IsConfigured;

    public async Task<IReadOnlyList<StripeBillingPlan>> GetPlansAsync(
        CancellationToken cancellationToken)
    {
        if (!IsConfigured)
        {
            return [];
        }

        var monthly = await GetPriceAsync(
            "monthly",
            options.MonthlyPriceId,
            cancellationToken);

        var yearly = await GetPriceAsync(
            "yearly",
            options.YearlyPriceId,
            cancellationToken);

        return [monthly, yearly];
    }

    public async Task<int> GetTrialDaysAsync(
        Guid userId,
        string? email,
        CancellationToken cancellationToken)
    {
        if (!IsConfigured || !options.FreeTrialEnabled)
        {
            return 0;
        }

        var customerId = await FindCustomerIdAsync(userId, email, cancellationToken);
        return await GetTrialDaysForCustomerAsync(userId, customerId, cancellationToken);
    }

    private async Task<int> GetTrialDaysForCustomerAsync(
        Guid userId,
        string? customerId,
        CancellationToken cancellationToken)
    {
        if (!options.FreeTrialEnabled ||
            await dbContext.SubscriptionEntitlements.AsNoTracking().AnyAsync(
                entitlement => entitlement.UserId == userId &&
                    entitlement.Source == SubscriptionEntitlementSource.Paid,
                cancellationToken))
        {
            return 0;
        }

        if (string.IsNullOrWhiteSpace(customerId))
        {
            await RequireCardOnlyTrialConfigurationAsync(cancellationToken);
            return StripeBillingOptions.FreeTrialDays;
        }

        // Any previous provider subscription, including a canceled trial or a
        // retired price, makes this customer ineligible. No unbounded history
        // scan or current-plan-only filter can hide a prior subscription.
        using var history = await SendAsync(
            HttpMethod.Get,
            $"subscriptions?customer={Uri.EscapeDataString(customerId)}&status=all&limit=1",
            content: null,
            cancellationToken);

        if (history.RootElement.ValueKind != JsonValueKind.Object ||
            !history.RootElement.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Array ||
            GetBoolean(history.RootElement, "has_more") is not bool hasMore)
        {
            throw new StripeBillingException("FullWorth could not confirm free trial eligibility.");
        }

        if (data.GetArrayLength() != 0 || hasMore)
        {
            return 0;
        }

        await RequireCardOnlyTrialConfigurationAsync(cancellationToken);
        return StripeBillingOptions.FreeTrialDays;
    }

    private async Task RequireCardOnlyTrialConfigurationAsync(CancellationToken cancellationToken)
    {
        const string error = "The seven-day trial is temporarily unavailable because card-only checkout is not configured.";
        var configurationId = options.FreeTrialPaymentMethodConfigurationId;
        if (!configurationId.StartsWith("pmc_", StringComparison.Ordinal) ||
            configurationId.Length <= 4 ||
            !configurationId.Skip(4).All(char.IsAsciiLetterOrDigit))
        {
            throw new StripeBillingException(error);
        }

        using var document = await SendAsync(
            HttpMethod.Get,
            $"payment_method_configurations/{Uri.EscapeDataString(configurationId)}",
            content: null,
            cancellationToken);

        var configuration = document.RootElement;
        if (configuration.ValueKind != JsonValueKind.Object ||
            GetString(configuration, "id") != configurationId ||
            GetString(configuration, "object") != "payment_method_configuration" ||
            GetBoolean(configuration, "active") != true ||
            !configuration.TryGetProperty("card", out var card) ||
            card.ValueKind != JsonValueKind.Object ||
            GetBoolean(card, "available") != true ||
            !card.TryGetProperty("display_preference", out var cardPreference) ||
            cardPreference.ValueKind != JsonValueKind.Object ||
            GetString(cardPreference, "value") != "on")
        {
            throw new StripeBillingException(error);
        }

        // Inspect the provider's full configuration, not a stale hardcoded list
        // of payment methods. All other payment preferences must be off.
        foreach (var property in configuration.EnumerateObject())
        {
            if (property.NameEquals("card") || property.Value.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            if (property.Value.TryGetProperty("display_preference", out var preference) &&
                (preference.ValueKind != JsonValueKind.Object || GetString(preference, "value") != "off"))
            {
                throw new StripeBillingException(error);
            }
        }
    }

    public async Task<string> CreateCheckoutUrlAsync(
        Guid userId,
        string email,
        string billingInterval,
        CancellationToken cancellationToken,
        int? expectedTrialDays = null)
    {
        EnsureConfigured();

        var normalizedInterval = NormalizeBillingInterval(billingInterval);
        var priceId = normalizedInterval == "yearly"
            ? options.YearlyPriceId
            : options.MonthlyPriceId;

        // The direct API path must enforce the same price validation as the
        // plan display. A stale or miswired Stripe Price must not reach Checkout.
        await GetPriceAsync(
            normalizedInterval,
            priceId,
            cancellationToken);

        // The same account lease protects reservation/POST/bind, entitlement
        // reconciliation and self-service deletion. Revalidate identity AFTER
        // acquiring it: the controller's prior authentication may be stale.
        await using var checkoutLease = await AcquireCheckoutLeaseAsync(userId, cancellationToken);
        if (checkoutLease is null || !await userExistenceGateway.ExistsAsync(userId, cancellationToken))
            throw new StripeBillingException("FullWorth could not safely start checkout. Please retry.");

        var attemptStore = new StripeCheckoutAttemptStore(dbContext, timeProvider);
        var previousAttempt = await attemptStore.ReadAsync(userId, cancellationToken);
        var liveMode = RequireProviderMode();
        var customerId = await GetVerifiedCheckoutCustomerAsync(
            userId, email, previousAttempt, liveMode, cancellationToken);

        // Query the exact customer we just resolved or created. Stripe Search
        // is eventually consistent and must not make a new subscription invisible.
        var current = await GetCurrentSubscriptionForCustomerAsync(customerId, cancellationToken);

        if (current?.PreservePaidThrough == true)
        {
            throw new StripeBillingException(
                "Resolve the outstanding subscription payment in Manage billing before starting a new plan.");
        }

        if (current?.BlocksNewCheckout == true)
        {
            throw new StripeBillingException(
                "A FullWorth subscription already exists for this account. Manage billing before starting a new plan.");
        }

        var trialDays = await GetTrialDaysForCustomerAsync(userId, customerId, cancellationToken);
        if (expectedTrialDays is not null && expectedTrialDays != trialDays)
        {
            throw new StripeBillingException(
                "Free trial eligibility changed. Refresh your plan before starting checkout.");
        }

        var successUrl =
            $"{options.PublicWebBaseUrl}/app/subscription?checkout=success&session_id={{CHECKOUT_SESSION_ID}}";

        var cancelUrl =
            $"{options.PublicWebBaseUrl}/app/subscription?checkout=cancelled";

        var form = new Dictionary<string, string>
        {
            ["mode"] = "subscription",
            ["customer"] = customerId,
            ["client_reference_id"] = userId.ToString("D"),
            ["line_items[0][price]"] = priceId,
            ["line_items[0][quantity]"] = "1",
            ["success_url"] = successUrl,
            ["cancel_url"] = cancelUrl,
            [$"metadata[{UserMetadataKey}]"] = userId.ToString("D"),
            [$"subscription_data[metadata][{UserMetadataKey}]"] = userId.ToString("D")
        };

        if (trialDays > 0)
        {
            form["subscription_data[trial_period_days]"] =
                trialDays.ToString(CultureInfo.InvariantCulture);
            form["payment_method_collection"] = "always";
            form["payment_method_configuration"] = options.FreeTrialPaymentMethodConfigurationId;
            form["subscription_data[trial_settings][end_behavior][missing_payment_method]"] = "cancel";
        }

        var fingerprint = StripeCheckoutSessionProtocol.Fingerprint(form);
        var protocol = new StripeCheckoutSessionProtocol(
            (path, token) => SendAsync(HttpMethod.Get, path, null, token),
            timeProvider);

        // Check provider state BEFORE reserving a new key. An old open Checkout
        // (including sessions created by earlier releases) can still subscribe.
        var recovery = await protocol.InspectAsync(userId, customerId, liveMode, previousAttempt, cancellationToken);
        if (recovery.OpenSession is { } open)
        {
            if (previousAttempt is null || previousAttempt.TermsFingerprint != fingerprint)
                throw new StripeBillingException("A checkout with different terms is already open. Finish it or wait for it to expire.");
            var url = RequireCheckoutUrl(open);
            await attemptStore.RecordSessionAsync(userId, previousAttempt.AttemptId, previousAttempt.Revision,
                GetString(open, "id")!, previousAttempt.ExpiresAtUtc, cancellationToken);
            return url;
        }

        StripeCheckoutAttemptEntity attempt;
        if (previousAttempt is null)
        {
            attempt = await attemptStore.ReserveAsync(
                userId, customerId, liveMode, priceId, normalizedInterval, trialDays, fingerprint, cancellationToken);
        }
        else if (recovery.CanReplace)
        {
            attempt = await attemptStore.ReplaceVerifiedTerminalAsync(
                userId, previousAttempt.Revision, customerId, liveMode, priceId, normalizedInterval, trialDays, fingerprint, cancellationToken);
        }
        else
        {
            // The earlier POST might have succeeded despite a lost response.
            // Never rotate a key or alter its frozen parameters on a retry.
            if (previousAttempt.TermsFingerprint != fingerprint ||
                previousAttempt.ExpiresAtUtc <= timeProvider.GetUtcNow().AddMinutes(30))
                throw new StripeBillingException("The previous checkout is unresolved. Retry after it expires or contact support.");
            attempt = previousAttempt;
        }

        StripeCheckoutSessionProtocol.AddReservationFields(form, attempt);
        using var document = await SendFormAsync(
            HttpMethod.Post, "checkout/sessions", form, cancellationToken, attempt.IdempotencyKey);
        var session = document.RootElement;
        protocol.RequireOpenSession(session, attempt);
        var checkoutUrl = RequireCheckoutUrl(session);
        await attemptStore.RecordSessionAsync(userId, attempt.AttemptId, attempt.Revision,
            GetString(session, "id")!, attempt.ExpiresAtUtc, cancellationToken);
        return checkoutUrl;
    }

    private async Task<StripeAccountOperationLease?> AcquireCheckoutLeaseAsync(Guid userId, CancellationToken token)
    {
        try
        {
            return await StripeAccountOperationLease.TryAcquireAsync(dbContext, userId, token);
        }
        catch (Exception exception) when (exception is Npgsql.NpgsqlException or TimeoutException)
        {
            throw new StripeBillingException("FullWorth could not safely coordinate billing.");
        }
    }

    private static string RequireCheckoutUrl(JsonElement session)
    {
        var url = GetString(session, "url");
        if (!IsExpectedStripeHostedDestination(url, "checkout.stripe.com"))
            throw new StripeBillingException("The billing provider did not return a valid checkout URL.");
        return url!;
    }

    private bool RequireProviderMode()
    {
        var key = options.SecretKey;
        if (key.StartsWith("sk_test_", StringComparison.Ordinal) || key.StartsWith("rk_test_", StringComparison.Ordinal))
            return false;
        if (key.StartsWith("sk_live_", StringComparison.Ordinal) || key.StartsWith("rk_live_", StringComparison.Ordinal))
            return true;
        throw new StripeBillingException("FullWorth could not verify the billing environment.");
    }

    private async Task<string> GetVerifiedCheckoutCustomerAsync(
        Guid userId, string email, StripeCheckoutAttemptEntity? attempt, bool live, CancellationToken token)
    {
        const string invalid = "FullWorth could not verify a unique billing customer.";
        var ids = new HashSet<string>(StringComparer.Ordinal);
        if (attempt is not null)
        {
            if (attempt.LiveMode != live)
                throw new StripeBillingException(invalid);
            ids.Add(attempt.CustomerId);
        }

        var query = Uri.EscapeDataString($"metadata['{UserMetadataKey}']:'{userId:D}'");
        using (var search = await SendAsync(HttpMethod.Get, $"customers/search?query={query}&limit=100", null, token))
        {
            foreach (var customer in RequireCompleteCustomerList(search.RootElement, "search_result"))
                ids.Add(RequireExactCustomer(customer, userId, live));
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            using var list = await SendAsync(HttpMethod.Get,
                $"customers?email={Uri.EscapeDataString(email.Trim())}&limit=100", null, token);
            foreach (var customer in RequireCompleteCustomerList(list.RootElement, "list"))
            {
                if (HasUserMetadata(customer, userId))
                    ids.Add(RequireExactCustomer(customer, userId, live));
            }
        }

        if (ids.Count > 1)
            throw new StripeBillingException(invalid);

        string customerId;
        if (ids.Count == 0)
        {
            var form = new Dictionary<string, string>
            {
                ["email"] = email,
                [$"metadata[{UserMetadataKey}]"] = userId.ToString("D")
            };
            using var created = await SendFormAsync(HttpMethod.Post, "customers", form, token,
                $"fullworth-trial-customer-v1-{userId:D}");
            customerId = RequireExactCustomer(created.RootElement, userId, live);
        }
        else
            customerId = ids.Single();

        await VerifyExactCustomerAsync(customerId, userId, live, token);
        return customerId;
    }

    private static JsonElement.ArrayEnumerator RequireCompleteCustomerList(JsonElement root, string type)
    {
        if (root.ValueKind != JsonValueKind.Object || GetString(root, "object") != type ||
            GetBoolean(root, "has_more") != false ||
            !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
            throw new StripeBillingException("FullWorth could not verify a complete billing customer list.");
        return data.EnumerateArray();
    }

    private static string RequireExactCustomer(JsonElement customer, Guid userId, bool live)
    {
        if (customer.ValueKind != JsonValueKind.Object || GetString(customer, "object") != "customer" ||
            GetBoolean(customer, "livemode") != live || GetBoolean(customer, "deleted") == true ||
            GetString(customer, "id") is not { } id || !id.StartsWith("cus_", StringComparison.Ordinal) ||
            id.Length <= 4 || id.Length > 255 || !id.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') ||
            !HasUserMetadata(customer, userId))
            throw new StripeBillingException("FullWorth could not verify billing customer ownership.");
        return id;
    }

    private async Task VerifyExactCustomerAsync(string customerId, Guid userId, bool live, CancellationToken token)
    {
        using var exact = await SendAsync(HttpMethod.Get, $"customers/{Uri.EscapeDataString(customerId)}", null, token);
        if (RequireExactCustomer(exact.RootElement, userId, live) != customerId)
            throw new StripeBillingException("FullWorth could not verify billing customer ownership.");
    }

    public async Task<string> CreatePortalUrlAsync(
        Guid userId,
        string? email,
        CancellationToken cancellationToken)
    {
        EnsureConfigured();

        var customerId = await FindCustomerIdAsync(
            userId,
            email,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            throw new StripeBillingException(
                "No paid billing profile exists for this account.");
        }

        var form = new Dictionary<string, string>
        {
            ["customer"] = customerId,
            ["return_url"] = $"{options.PublicWebBaseUrl}/app/subscription"
        };

        using var document = await SendFormAsync(
            HttpMethod.Post,
            "billing_portal/sessions",
            form,
            cancellationToken);

        var url = GetString(document.RootElement, "url");

        if (!IsExpectedStripeHostedDestination(url, "billing.stripe.com"))
        {
            throw new StripeBillingException(
                "The billing provider did not return a valid management URL.");
        }

        return url!;
    }

    public async Task<StripeSubscriptionState?> GetCurrentSubscriptionAsync(
        Guid userId,
        string? email,
        CancellationToken cancellationToken)
    {
        if (!IsConfigured)
        {
            return null;
        }

        var customerId = await FindCustomerIdAsync(
            userId,
            email,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            return null;
        }

        return await GetCurrentSubscriptionForCustomerAsync(customerId, cancellationToken);
    }

    private async Task<StripeSubscriptionState?> GetCurrentSubscriptionForCustomerAsync(
        string customerId,
        CancellationToken cancellationToken)
    {
        const string invalidResponse = "The billing provider returned incomplete or inconsistent subscription data.";
        var basePath = $"subscriptions?customer={Uri.EscapeDataString(customerId)}&status=all&limit=100&expand%5B%5D=data.latest_invoice";
        StripeSubscriptionState? fallback = null;
        var now = timeProvider.GetUtcNow();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        string? cursor = null;

        // A partial history must never suggest that a customer is free to
        // create another subscription or that its paid entitlement was lost.
        // The generous bound protects against malformed looping pagination.
        for (var page = 0; page < 100; page++)
        {
            var path = cursor is null ? basePath : $"{basePath}&starting_after={Uri.EscapeDataString(cursor)}";
            using var document = await SendAsync(HttpMethod.Get, path, content: null, cancellationToken);

            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("data", out var data) ||
                data.ValueKind != JsonValueKind.Array ||
                GetBoolean(root, "has_more") is not bool hasMore)
            {
                throw new StripeBillingException(invalidResponse);
            }

            string? lastId = null;
            foreach (var item in data.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object ||
                    !string.Equals(GetExpandableId(item, "customer"), customerId, StringComparison.Ordinal) ||
                    GetString(item, "id") is not { } id ||
                    !id.StartsWith("sub_", StringComparison.Ordinal) ||
                    !seen.Add(id) ||
                    string.IsNullOrWhiteSpace(GetString(item, "status")) ||
                    !item.TryGetProperty("items", out var items) ||
                    items.ValueKind != JsonValueKind.Object ||
                    !items.TryGetProperty("data", out var itemData) ||
                    itemData.ValueKind != JsonValueKind.Array ||
                    itemData.GetArrayLength() == 0)
                {
                    throw new StripeBillingException(invalidResponse);
                }

                lastId = id;
                foreach (var line in itemData.EnumerateArray())
                {
                    if (line.ValueKind != JsonValueKind.Object ||
                        !line.TryGetProperty("price", out var price) ||
                        price.ValueKind != JsonValueKind.Object ||
                        string.IsNullOrWhiteSpace(GetString(price, "id")))
                    {
                        throw new StripeBillingException(invalidResponse);
                    }
                }

                // Require paid-invoice evidence in authenticated sync as well
                // as webhook reconciliation; a missing expansion is not payment.
                var state = ParseSubscription(item, requireInvoiceEvidence: true);
                if (!state.IsFullWorthPlan)
                {
                    if (GetBoolean(items, "has_more") == true)
                    {
                        throw new StripeBillingException(invalidResponse);
                    }
                    continue;
                }

                if (fallback is null ||
                    (state.BlocksNewCheckout && !fallback.BlocksNewCheckout) ||
                    (state.PreservePaidThrough && !fallback.PreservePaidThrough))
                {
                    fallback = state;
                }

                if (state.IsEntitled(now))
                {
                    return state;
                }
            }

            if (!hasMore)
            {
                return fallback;
            }

            if (lastId is null)
            {
                throw new StripeBillingException(invalidResponse);
            }
            cursor = lastId;
        }

        throw new StripeBillingException(invalidResponse);
    }

    public async Task SyncCurrentSubscriptionAsync(
        Guid userId,
        string? email,
        CancellationToken cancellationToken)
    {
        await using var transaction = await BeginReconciliationTransactionAsync(userId, cancellationToken);
        var state = await GetCurrentSubscriptionAsync(
            userId,
            email,
            cancellationToken);

        await SyncPaidEntitlementAsync(
            userId,
            state,
            cancellationToken);
        if (transaction is not null) await transaction.CommitAsync(cancellationToken);
    }

    private async Task<IDbContextTransaction?> BeginReconciliationTransactionAsync(
        Guid userId, CancellationToken cancellationToken)
    {
        if (!dbContext.Database.IsRelational()) return null;

        // One transaction-scoped advisory lock per FullWorth identity. A
        // provider state read and its entitlement/receipt commit must be
        // serialized across webhook and authenticated sync workers, including
        // separate application instances. PostgreSQL releases the lock on
        // transaction completion, rollback, cancellation or lost connection.
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes($"FullWorth.Stripe.Entitlement:v1:{userId:D}"));
        var key = BinaryPrimitives.ReadInt64LittleEndian(digest);
        var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock({key})", cancellationToken);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }

    public async Task HandleWebhookAsync(
        string payload,
        string signatureHeader,
        CancellationToken cancellationToken)
    {
        EnsureConfigured();

        if (!VerifyWebhookSignature(payload, signatureHeader))
        {
            throw new StripeWebhookSignatureException();
        }

        using var document = JsonDocument.Parse(payload);
        var root = document.RootElement;
        var eventId = GetString(root, "id");

        if (!IsValidWebhookEventId(eventId))
        {
            throw new StripeBillingException(
                "The billing provider sent an invalid webhook event.");
        }

        if (await dbContext.StripeWebhookEvents
                .AsNoTracking()
                .AnyAsync(
                    candidate => candidate.EventId == eventId,
                    cancellationToken))
        {
            return;
        }

        var eventType = GetString(root, "type") ?? string.Empty;

        if (!root.TryGetProperty("data", out var data) ||
            !data.TryGetProperty("object", out var objectElement))
        {
            await CompleteWebhookEventAsync(
                eventId!,
                cancellationToken);
            return;
        }

        if (string.Equals(
                eventType,
                "checkout.session.completed",
                StringComparison.Ordinal) ||
            string.Equals(
                eventType,
                "checkout.session.async_payment_succeeded",
                StringComparison.Ordinal))
        {
            // A completed trial can require no initial payment; ordinary
            // paid checkout needs a settled payment. Delayed payment methods
            // reconcile on the later successful event or invoice lifecycle.
            var paymentStatus = GetString(objectElement, "payment_status");
            if (GetString(objectElement, "mode") == "subscription" &&
                GetString(objectElement, "status") == "complete" &&
                (paymentStatus == "paid" ||
                    (eventType == "checkout.session.completed" && paymentStatus == "no_payment_required")))
            {
                if (await ReconcileSubscriptionReferenceAsync(
                    GetExpandableId(objectElement, "subscription"),
                    GetExpandableId(objectElement, "customer"),
                    objectElement,
                    eventId!,
                    cancellationToken))
                {
                    return;
                }
            }

            await CompleteWebhookEventAsync(
                eventId!,
                cancellationToken);
            return;
        }

        if (eventType is "charge.refunded" or "charge.dispute.created" or "radar.early_fraud_warning.created")
        {
            // Resolve from Stripe's current provider graph, not event metadata.
            // A refund, dispute, or warning requires operator review; it does
            // not by itself establish a safe entitlement or refund decision.
            var subscriptions = await StripeChargeRiskResolver.ResolveAsync(
                eventType,
                objectElement,
                (path, token) => SendAsync(HttpMethod.Get, path, content: null, cancellationToken: token),
                subscription => ParseSubscription(subscription).IsFullWorthPlan,
                cancellationToken);

            if (subscriptions.Count == 0)
            {
                logger?.LogWarning(
                    "Stripe risk review required: {StripeEventType} {StripeEventId}; no verified FullWorth subscription resolved.",
                    eventType, eventId);
            }
            else
            {
                foreach (var subscriptionId in subscriptions)
                {
                    logger?.LogWarning(
                        "Stripe risk review required: {StripeEventType} {StripeEventId}, verified subscription {StripeSubscriptionId}.",
                        eventType, eventId, subscriptionId);
                }
            }
        }
        else if (eventType is "invoice.paid" or "invoice.payment_failed")
        {
            // Event snapshots can arrive late or out of order. Resolve ownership
            // through the provider graph and reconcile its current state instead.
            if (await ReconcileInvoiceAsync(objectElement, eventId!, cancellationToken))
            {
                return;
            }
        }
        else if (eventType.StartsWith(
                "customer.subscription.",
                StringComparison.Ordinal))
        {
            // Do not resolve an account from event metadata alone. The exact
            // subscription/customer graph must establish ownership first.
            if (await ReconcileSubscriptionReferenceAsync(
                GetExpandableId(objectElement, "id"),
                GetExpandableId(objectElement, "customer"),
                objectElement,
                eventId!,
                cancellationToken))
            {
                return;
            }
        }

        await CompleteWebhookEventAsync(
            eventId!,
            cancellationToken);
    }

    private async Task<bool> ReconcileInvoiceAsync(
        JsonElement invoice,
        string eventId,
        CancellationToken cancellationToken)
    {
        var legacySubscriptionId = GetExpandableId(invoice, "subscription");
        string? parentSubscriptionId = null;

        if (invoice.TryGetProperty("parent", out var parent) &&
            parent.ValueKind == JsonValueKind.Object &&
            GetString(parent, "type") == "subscription_details" &&
            parent.TryGetProperty("subscription_details", out var details) &&
            details.ValueKind == JsonValueKind.Object)
        {
            parentSubscriptionId = GetExpandableId(details, "subscription");
        }

        // Newer invoice versions use parent.subscription_details.subscription.
        // Standalone invoices and contradictory ownership evidence are ignored.
        if (legacySubscriptionId is not null && parentSubscriptionId is not null &&
            !string.Equals(legacySubscriptionId, parentSubscriptionId, StringComparison.Ordinal))
        {
            return false;
        }

        return await ReconcileSubscriptionReferenceAsync(
            parentSubscriptionId ?? legacySubscriptionId,
            GetExpandableId(invoice, "customer"),
            eventOwnershipEvidence: null,
            eventId,
            cancellationToken);
    }

    // False means the caller may record an ignored event. True means the
    // receipt was already recorded or has been committed with reconciliation.
    private async Task<bool> ReconcileSubscriptionReferenceAsync(
        string? subscriptionId,
        string? customerId,
        JsonElement? eventOwnershipEvidence,
        string eventId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(subscriptionId) || !subscriptionId.StartsWith("sub_", StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(customerId) || !customerId.StartsWith("cus_", StringComparison.Ordinal))
        {
            return false;
        }

        using var subscriptionDocument = await SendAsync(
            HttpMethod.Get,
            $"subscriptions/{Uri.EscapeDataString(subscriptionId)}",
            content: null,
            cancellationToken);
        var subscription = subscriptionDocument.RootElement;

        if (!string.Equals(GetString(subscription, "id"), subscriptionId, StringComparison.Ordinal) ||
            !string.Equals(GetExpandableId(subscription, "customer"), customerId, StringComparison.Ordinal) ||
            !ParseSubscription(subscription).IsFullWorthPlan)
        {
            return false;
        }

        // FullWorth has no locally persisted Stripe customer ID. Resolve the
        // exact Customer first, then use its application metadata as the mapping.
        // Never use metadata from the invoice itself for ownership.
        using var customerDocument = await SendAsync(
            HttpMethod.Get,
            $"customers/{Uri.EscapeDataString(customerId)}",
            content: null,
            cancellationToken);
        var customer = customerDocument.RootElement;
        if (!string.Equals(GetString(customer, "id"), customerId, StringComparison.Ordinal) ||
            GetBoolean(customer, "deleted") == true ||
            !customer.TryGetProperty("metadata", out var metadata) ||
            metadata.ValueKind != JsonValueKind.Object ||
            !Guid.TryParse(GetString(metadata, UserMetadataKey), out var userId))
        {
            return false;
        }

        if (subscription.TryGetProperty("metadata", out var subscriptionMetadata) &&
            subscriptionMetadata.ValueKind == JsonValueKind.Object &&
            subscriptionMetadata.TryGetProperty(UserMetadataKey, out _) &&
            !HasUserMetadata(subscription, userId))
        {
            return false;
        }

        if (eventOwnershipEvidence is { } evidence &&
            (HasConflictingEventOwnership(evidence, userId)))
        {
            return false;
        }

        await using var transaction = await BeginReconciliationTransactionAsync(userId, cancellationToken);

        // Another delivery may have committed while ownership was being
        // resolved or while this worker waited on the account's lock.
        if (await dbContext.StripeWebhookEvents.AsNoTracking().AnyAsync(
                candidate => candidate.EventId == eventId, cancellationToken))
        {
            return true;
        }

        // If a historical duplicate customer exists, do not let its event
        // change the entitlement attached to the currently resolved customer.
        // Search can lag a newly created Customer, so an empty search is not
        // treated as contradictory evidence after the exact graph was verified.
        var resolvedCustomerId = await FindCustomerIdAsync(userId, email: null, cancellationToken: cancellationToken);
        if (resolvedCustomerId is not null &&
            !string.Equals(resolvedCustomerId, customerId, StringComparison.Ordinal))
        {
            return false;
        }

        // Resolve current state across the customer's FullWorth subscriptions,
        // not just the subscription referenced by a potentially old event.
        // An active subscription must have positive latest-invoice payment
        // evidence before this handler can create or extend paid access.
        var state = await GetCurrentSubscriptionForCustomerAsync(
            customerId, cancellationToken);
        if (state is null)
        {
            // A matching subscription was just retrieved; a missing list result
            // is inconsistent. Leave no receipt so Stripe can retry.
            throw new StripeBillingException(
                "The billing provider returned inconsistent subscription data.");
        }

        await SyncPaidEntitlementAsync(userId, state, cancellationToken, saveChanges: false);
        await CompleteWebhookEventAsync(eventId, cancellationToken);
        if (transaction is not null) await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task CompleteWebhookEventAsync(
        string eventId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var retentionCutoff = now - WebhookReceiptRetention;
        var expired = await dbContext.StripeWebhookEvents
            .Where(candidate => candidate.ProcessedAtUtc < retentionCutoff)
            .OrderBy(candidate => candidate.ProcessedAtUtc)
            .Take(WebhookReceiptCleanupBatchSize)
            .ToListAsync(cancellationToken);

        dbContext.StripeWebhookEvents.RemoveRange(expired);
        dbContext.StripeWebhookEvents.Add(
            new StripeWebhookEventEntity
            {
                EventId = eventId,
                ProcessedAtUtc = now
            });

        try
        {
            // The event receipt and any entitlement changes share one
            // SaveChanges transaction. A failed handler therefore leaves no
            // receipt that could suppress Stripe's retry.
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // A concurrent delivery can pass the initial read before the
            // winning request commits. The primary key is the final authority.
            dbContext.ChangeTracker.Clear();

            if (await dbContext.StripeWebhookEvents
                    .AsNoTracking()
                    .AnyAsync(
                        candidate => candidate.EventId == eventId,
                        cancellationToken))
            {
                return;
            }

            throw;
        }
    }

    private static bool IsValidWebhookEventId(
        string? eventId)
    {
        if (eventId is null ||
            eventId.Length is < 5 or > 255 ||
            !eventId.StartsWith("evt_", StringComparison.Ordinal))
        {
            return false;
        }

        for (var index = 4; index < eventId.Length; index++)
        {
            if (!char.IsAsciiLetterOrDigit(eventId[index]))
            {
                return false;
            }
        }

        return true;
    }

    private async Task SyncPaidEntitlementAsync(
        Guid userId,
        StripeSubscriptionState? state,
        CancellationToken cancellationToken,
        bool saveChanges = true)
    {
        // Stripe can advance the billing period before collecting the renewal.
        // Preserve any existing paid-through date until the payment succeeds.
        if (state?.PreservePaidThrough == true)
        {
            return;
        }

        var userExists =
            await userExistenceGateway.ExistsAsync(
                userId,
                cancellationToken);

        if (!userExists)
        {
            return;
        }

        var paidEntitlements = await dbContext.SubscriptionEntitlements
            .Where(entitlement =>
                entitlement.UserId == userId &&
                entitlement.Source == SubscriptionEntitlementSource.Paid)
            .OrderByDescending(entitlement => entitlement.UpdatedAtUtc)
            .ToListAsync(cancellationToken);

        var now = timeProvider.GetUtcNow();
        var isEntitled = state?.IsEntitled(now) == true;

        if (!isEntitled || state?.CurrentPeriodEndUtc is null)
        {
            foreach (var entitlement in paidEntitlements.Where(candidate => !candidate.IsRevoked))
            {
                entitlement.IsRevoked = true;
                entitlement.RevokedAtUtc = now;
                entitlement.UpdatedAtUtc = now;
            }

            if (saveChanges)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return;
        }

        var startsAt = state.CurrentPeriodStartUtc ?? now;
        var endsAt = state.CurrentPeriodEndUtc.Value;

        if (endsAt <= startsAt)
        {
            throw new StripeBillingException(
                "The billing provider returned an invalid subscription period.");
        }

        var effective = paidEntitlements.FirstOrDefault();

        if (effective is null)
        {
            effective = new SubscriptionEntitlementEntity
            {
                UserId = userId,
                Tier = FullWorthSubscriptionTier.Standard,
                Source = SubscriptionEntitlementSource.Paid,
                StartsAtUtc = startsAt,
                EndsAtUtc = endsAt,
                IsRevoked = false,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            dbContext.SubscriptionEntitlements.Add(effective);
        }
        else
        {
            effective.Tier = FullWorthSubscriptionTier.Standard;
            effective.StartsAtUtc = startsAt;
            effective.EndsAtUtc = endsAt;
            effective.IsRevoked = false;
            effective.RevokedAtUtc = null;
            effective.UpdatedAtUtc = now;
        }

        foreach (var duplicate in paidEntitlements.Skip(1))
        {
            if (!duplicate.IsRevoked)
            {
                duplicate.IsRevoked = true;
                duplicate.RevokedAtUtc = now;
                duplicate.UpdatedAtUtc = now;
            }
        }

        if (saveChanges)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<StripeBillingPlan> GetPriceAsync(
        string billingInterval,
        string priceId,
        CancellationToken cancellationToken)
    {
        using var document = await SendAsync(
            HttpMethod.Get,
            $"prices/{Uri.EscapeDataString(priceId)}",
            content: null,
            cancellationToken);

        var root = document.RootElement;
        var amount = GetInt64(root, "unit_amount");
        var currency = GetString(root, "currency");
        var expectedInterval = billingInterval == "yearly" ? "year" : "month";
        var expectedAmount = billingInterval == "yearly"
            ? StripeBillingOptions.YearlyPriceUsdCents
            : StripeBillingOptions.MonthlyPriceUsdCents;

        // The currently approved launch catalog is fixed-price USD. Verify
        // the actual provider price before displaying it or creating Checkout.
        if (!string.Equals(GetString(root, "id"), priceId, StringComparison.Ordinal) ||
            GetBoolean(root, "active") != true ||
            amount is null || amount.Value != expectedAmount ||
            !string.Equals(currency, "usd", StringComparison.OrdinalIgnoreCase) ||
            GetString(root, "type") != "recurring" ||
            GetString(root, "billing_scheme") != "per_unit" ||
            HasNonNullProperty(root, "transform_quantity") ||
            HasNonNullProperty(root, "custom_unit_amount") ||
            !root.TryGetProperty("recurring", out var recurring) ||
            recurring.ValueKind != JsonValueKind.Object ||
            GetString(recurring, "usage_type") != "licensed" ||
            HasNonNullProperty(recurring, "meter") ||
            HasNonNullProperty(recurring, "trial_period_days") ||
            !recurring.TryGetProperty("interval_count", out var intervalCount) ||
            intervalCount.ValueKind != JsonValueKind.Number ||
            !intervalCount.TryGetInt64(out var intervalCountValue) ||
            intervalCountValue != 1 ||
            !string.Equals(
                GetString(recurring, "interval"),
                expectedInterval,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new StripeBillingException(
                "The configured billing plan is unavailable or does not match the approved USD pricing and interval.");
        }

        return new StripeBillingPlan(
            billingInterval,
            amount.Value,
            "USD");
    }

    private async Task<string?> FindCustomerIdAsync(
        Guid userId,
        string? email,
        CancellationToken cancellationToken)
    {
        var attempt = await new StripeCheckoutAttemptStore(dbContext, timeProvider).ReadAsync(userId, cancellationToken);
        if (attempt is not null)
        {
            var live = RequireProviderMode();
            if (attempt.LiveMode != live)
                throw new StripeBillingException("FullWorth could not verify the billing environment.");
            await VerifyExactCustomerAsync(attempt.CustomerId, userId, live, cancellationToken);
            return attempt.CustomerId;
        }

        var query = Uri.EscapeDataString(
            $"metadata['{UserMetadataKey}']:'{userId:D}'");

        using (var searchDocument = await SendAsync(
                   HttpMethod.Get,
                   $"customers/search?query={query}&limit=1",
                   content: null,
                   cancellationToken))
        {
            if (TryGetFirstMatchingCustomerId(
                    searchDocument.RootElement,
                    userId,
                    out var searchCustomerId))
            {
                return searchCustomerId;
            }
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        using var listDocument = await SendAsync(
            HttpMethod.Get,
            $"customers?email={Uri.EscapeDataString(email.Trim())}&limit=100",
            content: null,
            cancellationToken);

        return TryGetFirstMatchingCustomerId(
            listDocument.RootElement,
            userId,
            out var listCustomerId)
                ? listCustomerId
                : null;
    }

    private static bool TryGetFirstMatchingCustomerId(
        JsonElement root,
        Guid userId,
        out string? customerId)
    {
        customerId = null;

        if (!root.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        foreach (var customer in data.EnumerateArray())
        {
            if (!HasUserMetadata(customer, userId))
            {
                continue;
            }

            var candidateId = GetString(customer, "id");

            if (string.IsNullOrWhiteSpace(candidateId))
            {
                continue;
            }

            customerId = candidateId;
            return true;
        }

        return false;
    }

    private static bool HasUserMetadata(
        JsonElement element,
        Guid userId)
    {
        return element.TryGetProperty("metadata", out var metadata) &&
               metadata.ValueKind == JsonValueKind.Object &&
               metadata.TryGetProperty(UserMetadataKey, out var userMetadata) &&
               userMetadata.ValueKind == JsonValueKind.String &&
               Guid.TryParse(userMetadata.GetString(), out var metadataUserId) &&
               metadataUserId == userId;
    }

    private StripeSubscriptionState ParseSubscription(
        JsonElement subscription,
        bool requireInvoiceEvidence = false)
    {
        var status = GetString(subscription, "status") ?? "unknown";
        var currentPeriodStart = FromUnixSeconds(GetInt64(subscription, "current_period_start"));
        var currentPeriodEnd = FromUnixSeconds(GetInt64(subscription, "current_period_end"));
        var billingInterval = "monthly";
        var isFullWorthPlan = false;

        if (subscription.TryGetProperty("items", out var items) &&
            items.TryGetProperty("data", out var itemData) &&
            itemData.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in itemData.EnumerateArray())
            {
                if (!item.TryGetProperty("price", out var price))
                {
                    continue;
                }

                var priceId = GetString(price, "id");

                if (string.Equals(priceId, options.YearlyPriceId, StringComparison.Ordinal))
                {
                    billingInterval = "yearly";
                }
                else if (string.Equals(priceId, options.MonthlyPriceId, StringComparison.Ordinal))
                {
                    billingInterval = "monthly";
                }
                else
                {
                    continue;
                }

                // Item periods belong to that item's product. Never borrow
                // another product's dates to grant or expire FullWorth access.
                // Retain root-period fallback for legacy provider responses.
                isFullWorthPlan = true;
                currentPeriodStart =
                    FromUnixSeconds(GetInt64(item, "current_period_start")) ?? currentPeriodStart;
                currentPeriodEnd =
                    FromUnixSeconds(GetInt64(item, "current_period_end")) ?? currentPeriodEnd;
                break;
            }
        }

        // A trial must end at Stripe's trial_end, not a possibly longer
        // subscription item billing period. Missing trial evidence fails closed.
        if (isFullWorthPlan && string.Equals(status, "trialing", StringComparison.OrdinalIgnoreCase))
        {
            currentPeriodStart = FromUnixSeconds(GetInt64(subscription, "trial_start")) ?? currentPeriodStart;
            currentPeriodEnd = FromUnixSeconds(GetInt64(subscription, "trial_end"));
        }

        // Stripe's portal can report a cancellation as a timestamp matching the item's period end.
        var cancelAt = FromUnixSeconds(GetInt64(subscription, "cancel_at"));
        var cancelAtPeriodEnd = GetBoolean(subscription, "cancel_at_period_end") == true ||
            (currentPeriodEnd is not null && cancelAt == currentPeriodEnd);

        // Billing periods can advance while a renewal invoice is still draft/open.
        // Expanded latest_invoice evidence prevents granting that unpaid period.
        // Invoice-triggered reconciliation also fails closed if expansion is absent.
        var hasLatestInvoice = subscription.TryGetProperty("latest_invoice", out var latestInvoice);
        var paymentPending = isFullWorthPlan &&
            string.Equals(status, "active", StringComparison.OrdinalIgnoreCase) &&
            (requireInvoiceEvidence || hasLatestInvoice) &&
            (!hasLatestInvoice || latestInvoice.ValueKind != JsonValueKind.Object ||
                GetString(latestInvoice, "status") != "paid");

        return new StripeSubscriptionState(
            status,
            billingInterval,
            currentPeriodStart,
            currentPeriodEnd,
            cancelAtPeriodEnd,
            isFullWorthPlan)
        {
            IsPaymentPending = paymentPending
        };
    }

    private static bool HasConflictingEventOwnership(JsonElement element, Guid userId)
    {
        if (element.TryGetProperty("metadata", out var metadata) &&
            metadata.ValueKind == JsonValueKind.Object &&
            metadata.TryGetProperty(UserMetadataKey, out _) &&
            !HasUserMetadata(element, userId))
        {
            return true;
        }

        // Checkout's client_reference_id is optional. If it is supplied,
        // it must agree with the verified customer, not override ownership.
        return element.TryGetProperty("client_reference_id", out var reference) &&
            reference.ValueKind != JsonValueKind.Null &&
            (reference.ValueKind != JsonValueKind.String ||
                !Guid.TryParse(reference.GetString(), out var referenceUserId) ||
                referenceUserId != userId);
    }

    private bool VerifyWebhookSignature(
        string payload,
        string signatureHeader)
    {
        if (string.IsNullOrWhiteSpace(signatureHeader))
        {
            return false;
        }

        long? timestamp = null;
        var signatures = new List<string>();

        foreach (var part in signatureHeader.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var pieces = part.Split('=', 2);

            if (pieces.Length != 2)
            {
                continue;
            }

            if (string.Equals(pieces[0], "t", StringComparison.Ordinal) &&
                long.TryParse(
                    pieces[1],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var parsedTimestamp))
            {
                timestamp = parsedTimestamp;
            }
            else if (string.Equals(pieces[0], "v1", StringComparison.Ordinal))
            {
                signatures.Add(pieces[1]);
            }
        }

        if (timestamp is null || signatures.Count == 0)
        {
            return false;
        }

        DateTimeOffset eventTime;

        try
        {
            eventTime = DateTimeOffset.FromUnixTimeSeconds(timestamp.Value);
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
        var difference = (timeProvider.GetUtcNow() - eventTime).Duration();

        if (difference > WebhookTolerance)
        {
            return false;
        }

        var signedPayload = $"{timestamp.Value}.{payload}";
        var secretBytes = Encoding.UTF8.GetBytes(options.WebhookSecret);
        var payloadBytes = Encoding.UTF8.GetBytes(signedPayload);
        var expected = HMACSHA256.HashData(secretBytes, payloadBytes);

        foreach (var candidate in signatures)
        {
            byte[] actual;

            try
            {
                actual = Convert.FromHexString(candidate);
            }
            catch (FormatException)
            {
                continue;
            }

            if (actual.Length == expected.Length &&
                CryptographicOperations.FixedTimeEquals(actual, expected))
            {
                return true;
            }
        }

        return false;
    }

    private async Task<JsonDocument> SendFormAsync(
        HttpMethod method,
        string relativePath,
        IReadOnlyDictionary<string, string> form,
        CancellationToken cancellationToken,
        string? idempotencyKey = null)
    {
        using var content = new FormUrlEncodedContent(form);

        return await SendAsync(
            method,
            relativePath,
            content,
            cancellationToken,
            idempotencyKey);
    }

    private async Task<JsonDocument> SendAsync(
        HttpMethod method,
        string relativePath,
        HttpContent? content,
        CancellationToken cancellationToken,
        string? idempotencyKey = null)
    {
        EnsureConfigured();

        using var request = new HttpRequestMessage(
            method,
            StripeApiBaseUrl + relativePath);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", options.SecretKey);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        request.Content = content;

        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        HttpResponseMessage response;

        try
        {
            response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new StripeBillingException(
                "The billing provider is temporarily unavailable.",
                exception);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new StripeBillingException(
                "The billing provider did not respond in time.",
                exception);
        }

        using (response)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new StripeBillingException(
                    "The billing provider could not complete that request.");
            }

            try
            {
                return JsonDocument.Parse(body);
            }
            catch (JsonException exception)
            {
                throw new StripeBillingException(
                    "The billing provider returned an invalid response.",
                    exception);
            }
        }
    }

    private void EnsureConfigured()
    {
        if (!IsConfigured)
        {
            throw new StripeBillingException(
                "Paid billing is not configured for this FullWorth environment.");
        }
    }

    // Only the standard Stripe-hosted domains are approved for FullWorth.
    // Reject lookalikes, credentials, non-default ports and parser ambiguity.
    private static bool IsExpectedStripeHostedDestination(string? url, string expectedHost) =>
        !string.IsNullOrWhiteSpace(url) &&
        url.StartsWith("https://", StringComparison.Ordinal) &&
        !url.Any(character => char.IsControl(character) || char.IsWhiteSpace(character) || character == '\\') &&
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) &&
        string.Equals(uri.IdnHost, expectedHost, StringComparison.OrdinalIgnoreCase) &&
        uri.IsDefaultPort &&
        string.IsNullOrEmpty(uri.UserInfo);

    private static string NormalizeBillingInterval(string? value) =>
        string.Equals(value, "yearly", StringComparison.OrdinalIgnoreCase)
            ? "yearly"
            : string.Equals(value, "monthly", StringComparison.OrdinalIgnoreCase)
                ? "monthly"
                : throw new StripeBillingException("Choose a monthly or yearly billing plan.");

    private static string? GetString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) &&
        property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    private static string? GetExpandableId(JsonElement element, string propertyName)
    {
        if (element.ValueKind != JsonValueKind.Object ||
            !element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        return property.ValueKind switch
        {
            JsonValueKind.String => property.GetString(),
            JsonValueKind.Object => GetString(property, "id"),
            _ => null
        };
    }

    private static bool HasNonNullProperty(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) &&
        property.ValueKind != JsonValueKind.Null;

    private static long? GetInt64(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) &&
        property.ValueKind == JsonValueKind.Number &&
        property.TryGetInt64(out var value)
            ? value
            : null;

    private static bool? GetBoolean(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var property) &&
        (property.ValueKind == JsonValueKind.True || property.ValueKind == JsonValueKind.False)
            ? property.GetBoolean()
            : null;

    private static DateTimeOffset? FromUnixSeconds(long? value) =>
        value is null
            ? null
            : DateTimeOffset.FromUnixTimeSeconds(value.Value);
}

public sealed record StripeBillingPlan(
    string BillingInterval,
    long UnitAmount,
    string Currency);

public sealed record StripeSubscriptionState(
    string Status,
    string BillingInterval,
    DateTimeOffset? CurrentPeriodStartUtc,
    DateTimeOffset? CurrentPeriodEndUtc,
    bool CancelAtPeriodEnd,
    bool IsFullWorthPlan)
{
    public bool IsPastDue =>
        IsFullWorthPlan && string.Equals(Status, "past_due", StringComparison.OrdinalIgnoreCase);

    public bool IsPaymentPending { get; init; }

    public bool PreservePaidThrough => IsPastDue || IsPaymentPending;

    // Only terminal statuses permit another checkout. Do not conflate
    // eligibility to initiate a new subscription with paid access.
    public bool BlocksNewCheckout =>
        IsFullWorthPlan &&
        !string.Equals(Status, "canceled", StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(Status, "incomplete_expired", StringComparison.OrdinalIgnoreCase);

    public bool NeedsBillingAttention(DateTimeOffset nowUtc) =>
        BlocksNewCheckout && !IsEntitled(nowUtc);

    public bool IsEntitled(DateTimeOffset nowUtc) =>
        IsFullWorthPlan && !IsPaymentPending &&
        (string.Equals(Status, "active", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(Status, "trialing", StringComparison.OrdinalIgnoreCase)) &&
        CurrentPeriodEndUtc is not null &&
        CurrentPeriodEndUtc > nowUtc;
}

public sealed class StripeBillingException : Exception
{
    public StripeBillingException(string message)
        : base(message)
    {
    }

    public StripeBillingException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class StripeWebhookSignatureException : Exception
{
    public StripeWebhookSignatureException()
        : base("The billing webhook signature was invalid.")
    {
    }
}
