# FullWorth seven-day free trial rollout

The trial is deliberately disabled by default. Enable `BILLWATCH_STRIPE_FREE_TRIAL_ENABLED=true` only for a configured sandbox or separately authorized guarded production rollout (keep the existing checkout cohort and enforcement controls). Existing subscribers and accounts with historical paid entitlements or any previous subscription at the linked Stripe customer are not offered another trial.

When enabled, both configured monthly and yearly prices support seven free days. Stripe Checkout collects a payment method upfront, discloses the renewal, and automatically charges the selected recurring price when the trial ends unless canceled. If the payment method is missing, Stripe cancels. The API validates the offered duration and Stripe's actual trial end controls the local entitlement. Create a separate active Stripe payment method configuration named FullWorth Trial in each intended Stripe environment. Turn **Card** on and every other payment method off (including express wallets if strict card entry is required). Set `STRIPE_FREE_TRIAL_PAYMENT_METHOD_CONFIGURATION_ID=pmc_...` in protected operator configuration. Grant the restricted API key read permission for Payment Method Configurations. The API verifies the selected configuration against Stripe before offering or starting a trial, and passes its ID to Checkout; a missing, inactive, non-card-only, or inaccessible configuration blocks trial signup without disabling existing subscribers' billing portal or webhook processing. Verify the actual hosted payment choices in sandbox after configuration; do not use the default permissive sandbox configuration. The trial Checkout idempotency key prevents concurrent creation of two trial sessions for one account within Stripe's idempotency window. The same selected plan may be retried; a different choice may require expiration of the prior session.

Before opening to real payments:
- Configure the separately approved live monthly and yearly price IDs, restricted key, signed endpoint and portal in protected operator configuration; never place secrets in source.
- Enable customer trial reminder emails, payment receipts, cancellation policy link, and Customer Portal cancellation. Confirm the renewal and cancellation disclosures in Checkout and on the plan page in both locales. Review applicable trial, subscription and tax requirements.
- Exercise the exact release in Stripe sandbox with new and returning users, both plan intervals, concurrent checkout, cancellation during trial, trial expiry, successful and failed first renewal, and replayed signed webhooks. Verify access revocation at expiry if no successful renewal.
- Keep the existing live account activation, webhook lifecycle, real-provider, privacy and release acceptance gates. A passing source test is not sandbox or live lifecycle evidence.

## Sandbox catalog and provider-only evidence

The separate FullWorth sandbox catalog created during rollout testing contains the approved USD recurring prices:

- Monthly: `price_1UobTNRroFLxyS3deh08RFkc` (999 USD cents, monthly)
- Yearly: `price_1UobTHRroFLxyS3dkj71j68Z` (9999 USD cents, annually)

These are non-secret **sandbox-only** identifiers, not production values. A manually constructed Stripe-hosted monthly Checkout session completed successfully with Stripe's test card, a zero-total invoice, a stored payment method, and a 604800-second trial. A cancellation-at-period-end API update scheduled cancellation at exactly the trial end. The sandbox portal is configured for cancellation at period end. These observations are provider-only evidence, not evidence of a FullWorth app checkout, actual automatic renewal, annual checkout completion, hosted cancellation, or webhook delivery. The default sandbox configuration exposed non-card options; use the dedicated card-only configuration before rerunning the app trial. Automatic tax was disabled for this approved sandbox-only test; determine real tax obligations before live billing.

Run the [read-only Stripe provider configuration proof](STRIPE-PROVIDER-PREFLIGHT.md) against the exact protected sandbox deployment configuration before testing actual hosted Checkout and signed delivery.
