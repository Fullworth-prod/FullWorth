#!/bin/sh
# Read-only Stripe configuration proof for the intended FullWorth environment.
# Does not deliver events, create sessions, charge money, or change Stripe.
set +x
set -eu
umask 077

fail() { printf '%s\n' "$1" >&2; exit "${2:-1}"; }

[ "${BILLWATCH_STRIPE_PROVIDER_PREFLIGHT:-}" = true ] ||
    fail "Set BILLWATCH_STRIPE_PROVIDER_PREFLIGHT=true to opt in to Stripe read-only provider checks." 77

directory="${1:-}"
[ -n "$directory" ] || fail "Usage: $0 <protected-deployment-directory>" 64
env_file="$directory/.env.production"
[ -f "$env_file" ] && [ ! -L "$env_file" ] ||
    fail "A regular, non-symlink protected .env.production is required." 77
[ "$(stat -c '%a' "$env_file")" = 600 ] ||
    fail "The environment file must have mode 600." 77
[ "$(stat -c '%u' "$env_file")" = "$(id -u)" ] ||
    fail "Run the proof as the owner of the protected environment file." 77

command -v jq >/dev/null 2>&1 || fail "jq is required." 64
command -v curl >/dev/null 2>&1 || fail "curl is required." 64

read_setting()
{
    setting="$1"
    count="$(awk -F= -v k="$setting" '$1 == k { n++ } END { print n + 0 }' "$env_file")"
    [ "$count" = 1 ] || fail "$setting must appear exactly once." 77
    awk -v prefix="$setting=" 'index($0, prefix) == 1 { print substr($0, length(prefix)+1); exit }' "$env_file"
}

mode="${BILLWATCH_STRIPE_PROVIDER_EXPECTED_MODE:-test}"
case "$mode" in
    test) live=false ;;
    live)
        [ "${BILLWATCH_STRIPE_PROVIDER_ALLOW_LIVE_READ:-}" = true ] ||
            fail "Live provider reads require separate explicit approval and BILLWATCH_STRIPE_PROVIDER_ALLOW_LIVE_READ=true." 77
        live=true ;;
    *) fail "BILLWATCH_STRIPE_PROVIDER_EXPECTED_MODE must be test or live." 64 ;;
esac

account="${BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID:-}"
printf '%s' "$account" | grep -Eq '^acct_[A-Za-z0-9]+$' ||
    fail "BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID must identify the intended Stripe account." 64

[ "$(read_setting BILLWATCH_STRIPE_ENABLED)" = true ] ||
    fail "Stripe integration must be enabled in the intended environment." 77
[ "$(read_setting BILLWATCH_STRIPE_FREE_TRIAL_ENABLED)" = true ] ||
    fail "The trial flag must be enabled in the isolated acceptance environment." 77
[ "$(read_setting BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED)" = false ] ||
    fail "Subscription enforcement must stay disabled for this proof." 77

host="$(read_setting BILLWATCH_HOST)"
printf '%s' "$host" | grep -Eq '^([A-Za-z0-9]+([A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z][A-Za-z0-9-]*$' ||
    fail "BILLWATCH_HOST must be a public DNS hostname, without a path or port." 77
case "$host" in localhost|*.localhost|*.local|*.internal) fail "BILLWATCH_HOST must be reachable by Stripe." 77 ;; esac
webhook_url="https://$host/api/subscription/webhooks/stripe"

stripe_key="$(read_setting STRIPE_SECRET_KEY)"
printf '%s' "$stripe_key" | grep -Eq "^(rk|sk)_${mode}_[A-Za-z0-9_]+$" ||
    fail "Stripe API key mode or format does not match the expected environment." 77
webhook_secret="$(read_setting STRIPE_WEBHOOK_SECRET)"
printf '%s' "$webhook_secret" | grep -Eq '^whsec_[A-Za-z0-9_]+$' ||
    fail "Stripe webhook signing secret is missing or malformed." 77
unset webhook_secret

monthly="$(read_setting STRIPE_MONTHLY_PRICE_ID)"
yearly="$(read_setting STRIPE_YEARLY_PRICE_ID)"
configuration="$(read_setting STRIPE_FREE_TRIAL_PAYMENT_METHOD_CONFIGURATION_ID)"
printf '%s' "$monthly" | grep -Eq '^price_[A-Za-z0-9]+$' ||
    fail "Monthly Stripe price identifier is malformed." 77
printf '%s' "$yearly" | grep -Eq '^price_[A-Za-z0-9]+$' ||
    fail "Yearly Stripe price identifier is malformed." 77
[ "$monthly" != "$yearly" ] || fail "Monthly and annual Stripe price IDs must differ." 77
printf '%s' "$configuration" | grep -Eq '^pmc_[A-Za-z0-9]+$' ||
    fail "A dedicated trial payment method configuration ID is required." 77

work="$(mktemp -d)"
chmod 700 "$work"
trap 'rm -rf "$work"' EXIT
trap 'exit 1' HUP INT TERM
auth="$work/stripe.curl"
response="$work/response.json"
# Key travels only inside a private curl configuration file, never in argv.
printf 'header = "Authorization: Bearer %s"\n' "$stripe_key" > "$auth"
unset stripe_key

stripe_get()
{
    path="$1"
    label="$2"
    if ! status="$(curl --disable --silent --show-error --request GET \
        --proto '=https' --tlsv1.2 --max-time 20 --max-redirs 0 \
        --config "$auth" --output "$response" --write-out '%{http_code}' \
        "https://api.stripe.com/v1/$path")"; then
        fail "Stripe read failed for $label." 69
    fi
    [ "$status" = 200 ] || fail "Stripe read did not return HTTP 200 for $label; check read permission and mode." 69
    jq -e 'type == "object"' "$response" >/dev/null 2>&1 ||
        fail "Stripe returned an invalid response for $label." 69
}

stripe_get account "account identity"
jq -e --arg account "$account" '.id == $account' "$response" >/dev/null 2>&1 ||
    fail "Authenticated Stripe account does not match the approved account." 69
printf '%s\n' 'PASS Stripe account identity'

check_price()
{
    id="$1"
    interval="$2"
    cents="$3"
    stripe_get "prices/$id" "$interval subscription price"
    jq -e --arg id "$id" --arg interval "$interval" --argjson cents "$cents" --argjson live "$live" '
        .id == $id and .object == "price" and .active == true and .livemode == $live and
        .type == "recurring" and .currency == "usd" and .unit_amount == $cents and
        .billing_scheme == "per_unit" and .transform_quantity == null and .custom_unit_amount == null and
        .recurring.interval == $interval and .recurring.interval_count == 1 and
        .recurring.usage_type == "licensed" and .recurring.meter == null and .recurring.trial_period_days == null and
        (.product | type == "string" and test("^prod_[A-Za-z0-9]+$"))
    ' "$response" >/dev/null 2>&1 ||
        fail "Configured $interval price does not match the approved USD recurring catalog." 69
    price_product="$(jq -r '.product' "$response")"
}
check_price "$monthly" month 999
product="$price_product"
check_price "$yearly" year 9999
[ "$product" = "$price_product" ] ||
    fail "Monthly and yearly prices must belong to the same FullWorth product." 69
stripe_get "products/$product" "subscription product"
jq -e --arg id "$product" --argjson live "$live" '
    .id == $id and .object == "product" and .active == true and .livemode == $live
' "$response" >/dev/null 2>&1 || fail "FullWorth subscription product is inactive or miswired." 69
printf '%s\n' 'PASS approved USD $9.99 monthly and $99.99 yearly catalog'

stripe_get "payment_method_configurations/$configuration" "trial payment method configuration"
jq -e --arg id "$configuration" --argjson live "$live" '
    .id == $id and .object == "payment_method_configuration" and .livemode == $live and
    .active == true and .card.available == true and .card.display_preference.value == "on" and
    (all(to_entries[]; .key == "card" or (.value | type) != "object" or
        ((.value | has("display_preference")) | not) or .value.display_preference.value == "off"))
' "$response" >/dev/null 2>&1 ||
    fail "The configured trial payment method configuration is not active and card-only." 69
printf '%s\n' 'PASS dedicated card-only trial payment configuration'

stripe_get 'billing_portal/configurations?limit=100' "billing portal configurations"
jq -e --argjson live "$live" '
    .object == "list" and .has_more == false and
    ([.data[] | select(.is_default == true and .active == true and .livemode == $live and
        .features.subscription_cancel.enabled == true and
        .features.subscription_cancel.mode == "at_period_end" and
        .features.payment_method_update.enabled == true and
        .features.invoice_history.enabled == true)] | length == 1)
' "$response" >/dev/null 2>&1 ||
    fail "The default portal must enable cancellation at period end, payment method updates and invoice history." 69
printf '%s\n' 'PASS default self-service billing portal configuration'

stripe_get 'webhook_endpoints?limit=100' "signed webhook destination configuration"
jq -e --arg url "$webhook_url" --argjson live "$live" '
    .object == "list" and .has_more == false and
    ([.data[] | select(.url == $url and .status == "enabled" and .livemode == $live and
      (.enabled_events as $events |
        ($events | type == "array" and index("*") == null) and
        (["checkout.session.completed", "checkout.session.async_payment_succeeded",
          "customer.subscription.created", "customer.subscription.updated", "customer.subscription.deleted",
          "invoice.paid", "invoice.payment_failed",
          "charge.refunded", "charge.dispute.created", "radar.early_fraud_warning.created"] -
          $events | length == 0)))] | length == 1)
' "$response" >/dev/null 2>&1 ||
    fail "Exactly one enabled webhook must target the configured API URL with the supported subscription lifecycle events." 69
printf '%s\n' 'PASS configured Stripe webhook destination and subscriptions'

printf '%s\n' 'Stripe read-only provider configuration passed. Actual signed delivery, event receipt, renewal, cancellation and entitlement tests remain required.'
