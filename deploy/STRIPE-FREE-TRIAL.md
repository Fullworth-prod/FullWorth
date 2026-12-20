# FullWorth seven-day free trial rollout

The trial is deliberately disabled by default. Enable `BILLWATCH_STRIPE_FREE_TRIAL_ENABLED=true` only for a configured sandbox or separately authorized guarded production rollout (keep the existing checkout cohort and enforcement controls). Existing subscribers and accounts with historical paid entitlements or any previous subscription at the linked Stripe customer are not offered another trial.

When enabled, both configured monthly and yearly prices support seven free days. Stripe Checkout collects a payment method upfront, discloses the renewal, and automatically charges the selected recurring price when the trial ends unless canceled. If the payment method is missing, Stripe cancels. The API validates the offered duration and Stripe's actual trial end controls the local entitlement. Configure card payment acceptance in Stripe's payment methods settings; the API intentionally leaves eligible methods to Stripe. The trial Checkout idempotency key prevents concurrent creation of two trial sessions for one account within Stripe's idempotency window. The same selected plan may be retried; a different choice may require expiration of the prior session.

Before opening to real payments:
- Configure the separately approved live monthly and yearly price IDs, restricted key, signed endpoint and portal in protected operator configuration; never place secrets in source.
- Enable customer trial reminder emails, payment receipts, cancellation policy link, and Customer Portal cancellation. Confirm the renewal and cancellation disclosures in Checkout and on the plan page in both locales. Review applicable trial, subscription and tax requirements.
- Exercise the exact release in Stripe sandbox with new and returning users, both plan intervals, concurrent checkout, cancellation during trial, trial expiry, successful and failed first renewal, and replayed signed webhooks. Verify access revocation at expiry if no successful renewal.
- Keep the existing live account activation, webhook lifecycle, real-provider, privacy and release acceptance gates. A passing source test is not sandbox or live lifecycle evidence.
