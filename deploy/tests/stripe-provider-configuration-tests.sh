#!/bin/sh
set -eu
root_dir=$(CDPATH= cd -- "$(dirname -- "$0")/../.." && pwd)
script="$root_dir/deploy/verify-stripe-provider-configuration.sh"
sh -n "$script"
temp_dir="$(mktemp -d)"
trap 'rm -rf "$temp_dir"' EXIT HUP INT TERM
fake_bin="$temp_dir/bin"
mkdir -p "$fake_bin" "$temp_dir/deployment"
env_file="$temp_dir/deployment/.env.production"
log="$temp_dir/curl.log"
fail() { printf 'Provider proof regression failed: %s\n' "$1" >&2; exit 1; }

cat > "$env_file" <<'ENV'
BILLWATCH_HOST=api.fullworth.test
BILLWATCH_STRIPE_ENABLED=true
BILLWATCH_STRIPE_FREE_TRIAL_ENABLED=true
BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED=false
STRIPE_SECRET_KEY=rk_test_SYNTHETIC_FIXTURE
STRIPE_WEBHOOK_SECRET=whsec_SYNTHETIC_FIXTURE
STRIPE_MONTHLY_PRICE_ID=price_monthtest
STRIPE_YEARLY_PRICE_ID=price_yeartest
STRIPE_FREE_TRIAL_PAYMENT_METHOD_CONFIGURATION_ID=pmc_trialtest
ENV
chmod 600 "$env_file"

cat > "$fake_bin/curl" <<'CURL'
#!/bin/sh
set -eu
# Never send real traffic. Record only method and resource, not the auth file.
method=""
url=""
output=""
config=""
for arg in "$@"; do
    case "$arg" in *SYNTHETIC_FIXTURE*) exit 17 ;; esac
done
while [ "$#" -gt 0 ]; do
    case "$1" in
        --request) method="$2"; shift 2 ;;
        --output) output="$2"; shift 2 ;;
        --config) config="$2"; shift 2 ;;
        --proto|--max-time|--max-redirs|--write-out) shift 2 ;;
        --disable|--silent|--show-error|--tlsv1.2) shift ;;
        https://api.stripe.com/v1/*) url="$1"; shift ;;
        *) exit 18 ;;
    esac
done
[ "$method" = GET ] && [ -n "$url" ] && [ -n "$output" ] && [ -f "$config" ] || exit 19
[ "$(stat -c '%a' "$config")" = 600 ] || exit 20
grep -q '^header = "Authorization: Bearer rk_test_SYNTHETIC_FIXTURE"$' "$config" || exit 21
printf '%s %s\n' "$method" "$url" >> "$STRIPE_PROOF_TEST_LOG"
case "$url" in
    */v1/account)
        if [ "${STRIPE_PROOF_TEST_FAILURE:-}" = account ]; then
            printf '%s' '{"id":"acct_wrong"}' > "$output"
        else
            printf '%s' '{"id":"acct_synthetic"}' > "$output"
        fi ;;
    */v1/prices/price_monthtest)
        fixture='{"id":"price_monthtest","object":"price","active":true,"livemode":false,"type":"recurring","currency":"usd","unit_amount":999,"billing_scheme":"per_unit","recurring":{"interval":"month","interval_count":1,"usage_type":"licensed"},"product":"prod_fullworth"}'
        case "${STRIPE_PROOF_TEST_FAILURE:-}" in
            price) mutation='.unit_amount = 1099' ;;
            wrong_currency) mutation='.currency = "eur"' ;;
            metered) mutation='.recurring.usage_type = "metered"' ;;
            meter) mutation='.recurring.meter = "mtr_test"' ;;
            default_trial) mutation='.recurring.trial_period_days = 7' ;;
            tiered) mutation='.billing_scheme = "tiered"' ;;
            transform) mutation='.transform_quantity = {"divide_by":2,"round":"down"}' ;;
            custom) mutation='.custom_unit_amount = {"minimum":1}' ;;
            *) mutation='.' ;;
        esac
        printf '%s' "$fixture" | jq -c "$mutation" > "$output" ;;
    */v1/prices/price_yeartest)
        if [ "${STRIPE_PROOF_TEST_FAILURE:-}" = mode ]; then live=true; else live=false; fi
        printf '{"id":"price_yeartest","object":"price","active":true,"livemode":%s,"type":"recurring","currency":"usd","unit_amount":9999,"billing_scheme":"per_unit","recurring":{"interval":"year","interval_count":1,"usage_type":"licensed"},"product":"prod_fullworth"}' "$live" > "$output" ;;
    */v1/products/prod_fullworth)
        printf '%s' '{"id":"prod_fullworth","object":"product","active":true,"livemode":false}' > "$output" ;;
    */v1/payment_method_configurations/pmc_trialtest)
        if [ "${STRIPE_PROOF_TEST_FAILURE:-}" = payment_methods ]; then other=on; else other=off; fi
        printf '{"id":"pmc_trialtest","object":"payment_method_configuration","active":true,"livemode":false,"card":{"available":true,"display_preference":{"value":"on"}},"cashapp":{"available":true,"display_preference":{"value":"%s"}}}' "$other" > "$output" ;;
    */v1/billing_portal/configurations?limit=100)
        if [ "${STRIPE_PROOF_TEST_FAILURE:-}" = portal ]; then cancel=false; else cancel=true; fi
        printf '{"object":"list","has_more":false,"data":[{"is_default":true,"active":true,"livemode":false,"features":{"subscription_cancel":{"enabled":%s,"mode":"at_period_end"},"payment_method_update":{"enabled":true},"invoice_history":{"enabled":true}}}]}' "$cancel" > "$output" ;;
    */v1/webhook_endpoints?limit=100)
        case "${STRIPE_PROOF_TEST_FAILURE:-}" in
            webhook) printf '%s' '{"object":"list","has_more":false,"data":[]}' > "$output" ;;
            wildcard) printf '%s' '{"object":"list","has_more":false,"data":[{"url":"https://api.fullworth.test/api/subscription/webhooks/stripe","status":"enabled","livemode":false,"enabled_events":["*"]}]}' > "$output" ;;
            missing_invoice) printf '%s' '{"object":"list","has_more":false,"data":[{"url":"https://api.fullworth.test/api/subscription/webhooks/stripe","status":"enabled","livemode":false,"enabled_events":["checkout.session.completed","checkout.session.async_payment_succeeded","customer.subscription.created","customer.subscription.updated","customer.subscription.deleted"]}]}' > "$output" ;;
            missing_risk) printf '%s' '{"object":"list","has_more":false,"data":[{"url":"https://api.fullworth.test/api/subscription/webhooks/stripe","status":"enabled","livemode":false,"enabled_events":["checkout.session.completed","checkout.session.async_payment_succeeded","customer.subscription.created","customer.subscription.updated","customer.subscription.deleted","invoice.paid","invoice.payment_failed"]}]}' > "$output" ;;
            *) printf '%s' '{"object":"list","has_more":false,"data":[{"url":"https://api.fullworth.test/api/subscription/webhooks/stripe","status":"enabled","livemode":false,"enabled_events":["checkout.session.completed","checkout.session.async_payment_succeeded","customer.subscription.created","customer.subscription.updated","customer.subscription.deleted","invoice.paid","invoice.payment_failed","charge.refunded","charge.dispute.created","radar.early_fraud_warning.created"]}]}' > "$output" ;;
        esac ;;
    *) exit 22 ;;
esac
printf '200'
CURL
chmod +x "$fake_bin/curl"

run_proof()
{
    PATH="$fake_bin:$PATH" \
    STRIPE_PROOF_TEST_LOG="$log" \
    BILLWATCH_STRIPE_PROVIDER_PREFLIGHT=true \
    BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID=acct_synthetic \
    sh "$script" "$temp_dir/deployment"
}

: > "$log"
run_proof > "$temp_dir/result" || fail "valid read-only provider check failed"
grep -q 'Actual signed delivery' "$temp_dir/result" ||
    fail "proof did not distinguish configuration from signed delivery"
[ "$(wc -l < "$log" | tr -d ' ')" = 7 ] || fail "expected seven provider reads"
if grep -v '^GET https://api.stripe.com/v1/' "$log"; then fail "unexpected provider call"; fi
if grep -q 'SYNTHETIC_FIXTURE' "$log" "$temp_dir/result"; then fail "secret-like fixture leaked"; fi

for failure in account price wrong_currency metered meter default_trial tiered transform custom mode payment_methods portal webhook wildcard missing_invoice missing_risk; do
    if STRIPE_PROOF_TEST_FAILURE="$failure" run_proof >/dev/null 2>&1; then
        fail "accepted wrong provider state: $failure"
    fi
done

: > "$log"
if BILLWATCH_STRIPE_PROVIDER_EXPECTED_MODE=live run_proof >/dev/null 2>&1; then
    fail "live provider read did not require explicit opt-in"
fi
[ ! -s "$log" ] || fail "live guard allowed a network request"
if BILLWATCH_STRIPE_PROVIDER_EXPECTED_MODE=live BILLWATCH_STRIPE_PROVIDER_ALLOW_LIVE_READ=true run_proof >/dev/null 2>&1; then
    fail "live mode accepted a test key"
fi
[ ! -s "$log" ] || fail "mismatched key allowed a network request"

chmod 644 "$env_file"
if run_proof >/dev/null 2>&1; then fail "weak file permissions were accepted"; fi
chmod 600 "$env_file"
if sh "$script" "$temp_dir/deployment" >/dev/null 2>&1; then fail "proof ran without opt-in"; fi

printf '%s\n' 'Stripe provider configuration tests passed.'
