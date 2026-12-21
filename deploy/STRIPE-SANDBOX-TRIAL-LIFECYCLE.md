# Stripe seven-day lifecycle acceptance (sandbox only)

Use a separate FullWorth sandbox and isolated acceptance deployment. The runner verifies actual Stripe simulation objects and advances **only** an explicitly marked test clock. It cannot demonstrate hosted Checkout, application entitlement, signed webhook delivery, or email receipt on its own. Do not run it against a production deployment or use a live key. A simulated payment does not move real money.

## Setup for each case

1. From the isolated deployment's protected configuration, run the read-only provider preflight (`verify-stripe-provider-configuration.sh`). Use the approved $9.99 USD monthly and $99.99 USD annual recurring prices and dedicated card-only trial payment method configuration. Keep enforcement disabled. Verify Stripe's sandbox default portal and signed webhook endpoint first.
2. Create a **new** simulation in the matching Stripe sandbox, named `FullWorth trial acceptance <run-id>`, where the run ID contains only letters, digits or hyphens; use a distinct ID for each case. Create one test customer on this clock, with metadata `fullworth_acceptance_run=<run-id>` and no other customers or subscriptions on the clock. Use synthetic identities, not real customer data.
3. Create one subscription with the approved price, quantity one, automatic collection, seven free days, and trial missing-payment-method behavior `cancel`. Use no discounts or automatic tax in these isolated simulations so the first invoice is exactly the catalog price. Attach a Stripe sandbox card and set it as the subscription or customer default payment method. Use Stripe's [test cards](https://docs.stripe.com/testing) (for example, 4242 4242 4242 4242 for success and 4000 0000 0000 0341 for a card that can attach but declines when charged). For the cancel scenario, schedule cancellation at trial end before advancement. Never substitute a real card.
4. Record the sandbox account, clock, customer, subscription and price IDs. Before starting, confirm the initial trial invoice was paid at zero dollars and the clock is ready before its trial end. If available, create the marked sandbox subscription through the exact release's Checkout; if provider limitations require a direct simulation subscription, record it as **provider-only** evidence and test hosted Checkout separately.
5. Run the matching scenario, one at a time, using the same isolated protected `.env.production` convention as the provider preflight (file owned by the operator, mode `600`; only a test-mode Stripe secret/restricted key with the necessary sandbox read and clock-advance permissions). Never paste the key into a command line, chat, release report or log.

```sh
BILLWATCH_STRIPE_SANDBOX_LIFECYCLE=true \
BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID=acct_REPLACE_WITH_SANDBOX_ID \
  sh deploy/verify-stripe-sandbox-trial-lifecycle.sh \
    /path/to/isolated-protected-directory clock_REPLACE cus_REPLACE sub_REPLACE monthly success
```

Use `monthly` or `yearly` and one of `success`, `failure`, `cancel`. Run all six combinations on six fresh isolated test clocks. The runner checks the marked clock, exact customer/subscription ownership and isolation, test mode and approved recurring price, attached card, seven-day period, zero trial invoice, cancellation schedule, reminder-window state and final renewal result. It advances through the default three-day reminder window if needed and then to two simulated hours past trial end for payment processing. Stripe can take longer to finalize an invoice if delivery fails; treat a non-settled scenario as a failure requiring investigation, not a reason to change billing terms or skip evidence. Do not re-run blindly after partial advancement—inspect the clock and current provider state. The script does not create/delete objects, call refund APIs, change a price, or cancel a customer. Inspect and retain simulation evidence before ending any dedicated simulation in the Stripe dashboard; finishing a clock can delete its associated sandbox test objects.

## Separate application acceptance requirements

| Scenario | Provider proof | Exact release app proof |
| --- | --- | --- |
| New customer, monthly and annual | Checkout card-only; free invoice; trial duration; selected catalog interval and price | Accurate date and automatic-renewal notice, paid-tier trial access, no duplicate subscriptions, no repeat trial |
| Reminder | Trial stays active at reminder-window time | Customer gets the configured reminder and working cancel/manage link; verify event if subscribed |
| Successful first renewal | New paid invoice at the selected price | Signed invoice/subscription events processed once; verified paid access through the correct new period |
| Failed first renewal | Attempted invoice with zero paid and payment not settled | No new paid-through period until payment settles; accessible billing-recovery UX |
| Cancel at trial end | Canceled, no nonzero renewal invoice or payment | Cancellation scheduled status/notice, no post-expiry paid access, no repeat trial |
| Delayed/replayed delivery | Stripe event IDs and delivery records | Out-of-order and duplicate events cannot extend or revoke access incorrectly |

The app's real clock and Stripe's simulated clock are distinct. Do not interpret a future-starting local entitlement as a successful current access check simply because the simulated Stripe invoice paid; use a controlled test time in an isolated acceptance harness, or a separate real-time sandbox acceptance test. Do not introduce a production clock bypass. Capture exact candidate SHA, scenario, selected plan, provider event IDs, HTTP delivery statuses, receipt/entitlement assertions and UI proof without customer PII or secrets. Actual customer email delivery and real-provider app acceptance remain separate requirements. No real payment, live configuration or production enforcement is authorized by this runbook.

Run the local no-network regression suite:

```sh
sh deploy/tests/stripe-sandbox-trial-lifecycle-tests.sh
```

References: Stripe's [Billing testing](https://docs.stripe.com/billing/testing), [test clock API usage](https://docs.stripe.com/billing/testing/test-clocks/api-advanced-usage), [Test Clock object](https://docs.stripe.com/api/test_clocks/object), and [customer list filter](https://docs.stripe.com/api/customers/list).
