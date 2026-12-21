# Subscription enforcement rollout gate

FullWorth private beta keeps `BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED=false` by default. The preflight in this directory is intentionally non-mutating: it proves configuration prerequisites while enforcement is still off. It does not enable billing enforcement, restart services, change Stripe objects, or claim that webhook delivery has been observed in production.

Run it only against the protected production deployment after Stripe products/prices, Customer Portal, webhook delivery, and the intended rollout cohort have been verified:

```sh
BILLWATCH_SUBSCRIPTION_ROLLOUT_PREFLIGHT=true \
BILLWATCH_SUBSCRIPTION_ROLLOUT_EXPECTED_STRIPE_MODE=test \
  sh deploy/verify-subscription-rollout-preflight.sh /opt/billwatch
```

The production `.env.production` must be a non-symlink mode-600 file. Preflight requires Stripe to be enabled, requires non-placeholder Stripe secret/webhook/price identifiers with expected prefixes, requires subscription enforcement to remain disabled, and requires the configured cohort to equal `InternalTester` unless an operator deliberately supplies `BILLWATCH_SUBSCRIPTION_ROLLOUT_EXPECTED_COHORT`. A repeated protected setting, identical monthly/yearly price IDs, or enabled trial without a correctly shaped payment method configuration ID fails the preflight. The expected key mode defaults to `test`; only separately approved live rollout should specify `BILLWATCH_SUBSCRIPTION_ROLLOUT_EXPECTED_STRIPE_MODE=live`. This is a local prefix check, not evidence that the key works or the provider configuration is correct.

## Seven-day free trial

The trial is off by default. See [the trial rollout guide](STRIPE-FREE-TRIAL.md) for opt-in configuration, Stripe reminders, cancellation, and sandbox evidence before enabling it.

## Controlled subscription lifecycle proof

After preflight passes, use `deploy/smoke-subscription-lifecycle.sh` with dedicated tester accounts. The harness is read-only by default: it authenticates, verifies the current subscription status, checks that the plans surface is healthy, validates expected paid/active state when supplied, and rejects responses that expose credentials or internal-storage fields.

Credentials must be supplied through a mode-600, non-symlink password file so the password is not placed in curl process arguments:

```sh
BILLWATCH_SUBSCRIPTION_SMOKE_EMAIL='unpaid-beta@example.com' \
BILLWATCH_SUBSCRIPTION_SMOKE_PASSWORD_FILE='/root/billwatch-subscription-smoke.password' \
BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_ACTIVE=false \
BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_PAID=false \
  sh deploy/smoke-subscription-lifecycle.sh https://api.fullworth.org
```

Run the same read-only proof against a controlled paid tester with `BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_ACTIVE=true` and `BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_PAID=true`. When a known provider state is part of the acceptance case, `BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_PROVIDER_STATUS` can require the exact state returned by FullWorth.

Stripe mutation-bearing probes remain independently disabled. Enable only the exact controlled action being proved:

```sh
BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_TRIAL_DAYS=7 # or 0 when proving a non-trial paid signup
BILLWATCH_SUBSCRIPTION_SMOKE_ALLOW_CHECKOUT=true
BILLWATCH_SUBSCRIPTION_SMOKE_ALLOW_PORTAL=true
BILLWATCH_SUBSCRIPTION_SMOKE_ALLOW_SYNC=true
```

When `BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_TRIAL_DAYS` is `0` or `7`, the harness uses `jq` to verify exactly one monthly USD 999-cent plan and one yearly USD 9999-cent plan, both with the expected `trialDays`. It rejects missing or mismatched values before contacting Checkout. Checkout opt-in requires this explicit expectation and includes it in the server request; `skip` is only allowed for read-only plans checks or other controlled probes. To prove plan selection and scheduled cancellation, set `BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_BILLING_INTERVAL=monthly` (or `yearly`) and `BILLWATCH_SUBSCRIPTION_SMOKE_EXPECT_CANCEL_AT_PERIOD_END=true` (or `false`) alongside the active/paid/provider-status expectations. A trial can have a paid entitlement without any charge, so `isPaid` alone is not evidence of successful billing.

Checkout-session creation requires a redirect on `https://checkout.stripe.com/`; Customer Portal creation requires `https://billing.stripe.com/`. The harness does not follow those redirects. Enabling checkout creates a Stripe Checkout Session but does not complete payment; an operator must complete the controlled purchase in Stripe's hosted UI. Provider sync can then be enabled to verify FullWorth's local entitlement state after the webhook/provider state exists.

For cancellation/expiration proof, perform the controlled change in Stripe, allow the signed webhook to arrive, then rerun the read-only status expectation. Do not treat session creation by itself as proof of payment, webhook delivery, cancellation, expiration, or entitlement enforcement.

Passing preflight and lifecycle smoke is still only an evidence checkpoint. The actual enforcement change remains a separate reviewed production action with rollback planning. Do not broaden the cohort and enable enforcement in the same unverified step.
