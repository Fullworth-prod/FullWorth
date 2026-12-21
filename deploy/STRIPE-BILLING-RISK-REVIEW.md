# Stripe billing risk review

Required events for the isolated sandbox and eventual live billing destination:
`charge.refunded`, `charge.dispute.created`, and
`radar.early_fraud_warning.created`. The current destination preflight requires
these alongside Checkout, subscription, and invoice-payment events. Do not
subscribe to a wildcard.

FullWorth reads the current provider graph: Charge -> legacy Invoice, or
Charge -> PaymentIntent -> paginated paid InvoicePayments -> Invoice ->
Subscription. It checks provider IDs, customer consistency and the configured
FullWorth price. The restricted runtime key needs the minimum read access to
these resources as well as the existing billing permissions. See
[Stripe subscription risk events](https://docs.stripe.com/billing/subscriptions/webhooks#refund-events)
and [InvoicePayment listing](https://docs.stripe.com/api/invoice-payment/list).

## Operator response

The API logs a structured Warning containing `Stripe risk review required`,
the provider event type and event ID, plus the verified subscription ID (or
unresolved association). It does not persist the event payload or log card,
email, customer metadata, or payment amounts. Locate the event in Stripe
Workbench and use Stripe's Dashboard for the review. The warning is emitted
before receipt persistence so an interrupted delivery can retry; deduplicate
alerts using the Stripe event ID (and subscription ID if multiple associations).
A failure resolving a contradictory provider graph is returned as an error;
inspect unsuccessful Stripe webhook delivery attempts, rather than assuming
the event was acknowledged.

- Refund: confirm full versus partial refund, invoice/payment state, and the
  customer-specific refund policy before any entitlement action.
- Dispute: review the Stripe response deadline, underlying subscription and
  customer communication; determine whether evidence or acceptance is appropriate.
- Early fraud warning: investigate the charge and use Stripe Radar; decide on
  risk mitigation in accordance with the approved policy.

FullWorth does not automatically refund or cancel, and these alerts alone do
not change paid access. The operator must approve any customer-specific
financial or access action. A refund may be partial, a dispute can be resolved,
and a warning is not proof of fraud.

## Mandatory acceptance before billing launch

1. Configure an operator-controlled alert route for the API warning and failed
   webhook deliveries; enable appropriate Stripe Dashboard notifications.
2. In the isolated sandbox, produce signed test refund, dispute, and early
   warning deliveries (using provider-supported test mechanisms). Inspect
   the exact deployed release's receipt and restricted operator log.
3. Verify the alert reaches its actual intended recipient, test duplicate
   event delivery, and verify unrelated/unresolved charges do not change
   entitlements. Record event IDs and evidence privately without credentials
   or payment details.
4. Establish review ownership and procedures before any live cohort is
   opened. No live charge, refund, dispute response, subscription cancellation,
   or access change is authorized by this runbook.

A unit test, successful destination preflight, or API log alone is **not**
proof of operational alert delivery.
