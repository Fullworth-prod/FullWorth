# Read-only Stripe provider configuration proof

Run this on the operator-managed isolated FullWorth acceptance environment, after its exact protected `.env.production` is configured. Use a restricted Stripe key with the minimum read permissions necessary for Account, Products, Prices, Payment Method Configurations, Billing Portal Configurations, and Webhook Endpoints. Store the credential in the existing protected secret mechanism; never paste it into chat, GitHub, or command arguments.

```sh
BILLWATCH_STRIPE_PROVIDER_PREFLIGHT=true \
BILLWATCH_STRIPE_PROVIDER_EXPECTED_MODE=test \
BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID=acct_1UoDsNRroFLxyS3d \
  sh deploy/verify-stripe-provider-configuration.sh /path/to/isolated/fullworth/deployment
```

The proof checks the account retrieved using the configured key, the two approved recurring prices and common active product, the dedicated card-only trial configuration, the default billing portal, and the enabled webhook matching the environment's exact API hostname and supported subscription events (including both invoice-payment events and refund, dispute, and early-fraud-warning events). It requires the trial flag on and enforcement off; operator preparation is not performed by the script. The key is read from a private mode-600 file, used in a temporary private curl configuration, and never printed or passed in command arguments. Only GET requests go to Stripe's API; redirects are not followed. Unexpected response bodies are not logged.

The sandbox is the default. A live read-only proof requires separate approval, an explicitly approved live account ID, expected mode `live`, and `BILLWATCH_STRIPE_PROVIDER_ALLOW_LIVE_READ=true`; it never changes billing or enables charges. Verify tax registrations, tax behavior, and customer-facing terms separately before accepting live payments. Do not copy test catalog IDs, webhook signing secrets, or configuration IDs between environments.

## Evidence boundary

A passing result is evidence that the deployed environment's selected Stripe account and configured objects are correctly shaped. It does **not** establish that the signature secret matches the Stripe destination, actual signed event delivery/replay, webhook data migration, actual trial renewal success/failure, entitlement enforcement, hosted cancellation, live tax readiness, or production release acceptance. Use the controlled [subscription lifecycle proof](README-SUBSCRIPTION-ROLLOUT.md) against the exact deployed release and observe provider delivery logs before opening the cohort. Verify [risk event review and alert delivery](STRIPE-BILLING-RISK-REVIEW.md) separately. Add additional required event types to this verifier alongside the corresponding event handlers; never use a wildcard event subscription.

The regression suite `sh deploy/tests/stripe-provider-configuration-tests.sh` replaces curl with a synthetic fixture and tests mode, account, catalog, payment method, portal, webhook and secret-handling failures. It performs no Stripe network requests.
