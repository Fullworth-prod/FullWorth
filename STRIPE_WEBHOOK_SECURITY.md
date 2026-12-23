# Stripe webhook security

FullWorth accepts Stripe events only at
`POST /api/subscription/webhooks/stripe`. The endpoint is anonymous because
Stripe cannot use a FullWorth session, but it is not unauthenticated in the
provider sense: the raw request body must pass Stripe-signature verification
before event data is parsed or used.

## Authentication and input boundary

The endpoint:

- returns 404 when Stripe billing is not fully configured;
- requires an `application/json` content type;
- rejects declared and chunked bodies above 256 KiB;
- requires a `Stripe-Signature` timestamp and at least one v1 signature;
- accepts timestamps only within five minutes of the application clock; and
- compares the HMAC-SHA256 signature in constant time against the protected
  webhook signing secret.

The raw body is signed exactly as received. Do not deserialize and reserialize it
before verification. The webhook signing secret is a production secret and must
remain outside source control and logs.

## Replay and duplicate-delivery boundary

Every accepted payload must contain a bounded Stripe event ID matching
`evt_` plus ASCII letters or digits, with a maximum length of 255 characters.
After successful handling, FullWorth stores only that provider event ID and the
completion timestamp in `StripeWebhookEvents`; it does not persist the webhook
payload in the receipt.

A receipt lookup short-circuits ordinary retries. The event ID is also the table
primary key, so concurrent deliveries have a database-enforced final authority.
The receipt and any paid-entitlement changes are committed by the same
`SaveChanges` transaction. A handler or database failure therefore leaves no
receipt that could suppress Stripe's retry.

Checkout completion/async-payment, customer-subscription, and invoice-payment
events reconcile through the same current provider ownership boundary instead
of trusting event metadata or delivery order. Checkout must be in subscription
mode and complete, with paid payment status (or no payment required for a
completed trial). The handler resolves the subscription reference (including
legacy or current invoice parent references), retrieves that subscription and
verifies its customer and FullWorth price, then retrieves the exact customer.
Checkout and subscription-event metadata or Checkout client reference, when
present, must agree with the verified owner. The current customer's subscription
list—not the referenced historical subscription alone—determines access.
Since FullWorth does not persist Stripe customer IDs locally, the verified
customer's FullWorth user metadata is the explicit mapping fallback; invoice
metadata never establishes ownership. Contradictory references, unrelated
products and mismatched ownership are ignored.

Current subscription reads request the expanded latest invoice. When an active
subscription's expanded invoice is not paid, the previously earned paid-through
date is preserved, with no new or extended entitlement. Webhook-triggered
reconciliation also requires positive payment evidence if the invoice expansion
is absent. A delayed paid event cannot restore a canceled subscription, and
a delayed failure cannot override a currently paid renewal. Trial access remains
bounded by the provider's trial end.

Refund, dispute, and early-fraud-warning events resolve the subscription via the
provider's Charge, Invoice (or paginated InvoicePayment), and Subscription
objects. They produce a structured operator-review warning with the Stripe
event ID, event type, and verified subscription ID only (or unresolved status).
They never automatically refund, revoke, or change entitlements. Provider
errors and inconsistent graph results leave no completed receipt; the operator
must verify alert routing and review in accordance with the
[billing risk review runbook](deploy/STRIPE-BILLING-RISK-REVIEW.md).

Completed receipts older than 32
days are pruned in bounded batches of 500; this exceeds Stripe's normal retry and
manual resend windows while preventing indefinite receipt retention.

## Verification and operations

Repository tests cover:

- invalid, missing, and out-of-range signatures;
- payload limits with and without `Content-Length`;
- non-JSON content;
- replay of both handled and ignored events;
- skipped provider work on replay;
- both legacy and current invoice references, mismatched ownership, unrelated
  invoices, failed/recovered renewals, missing invoice evidence, and delayed
  paid/failed events;
- Checkout completion state, zero-payment trials, mismatched Checkout client
  references, historical subscription events and missing paid-invoice evidence;
- atomic receipt persistence with entitlement changes; and
- expired-receipt pruning.

These tests establish the repository boundary. They do not prove live Stripe
delivery, production clock health, edge-network source filtering, or deployed
database migration state. Production acceptance still requires a guarded release
and provider-observed delivery against that exact deployed release.
