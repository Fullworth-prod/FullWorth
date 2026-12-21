#!/bin/sh
# Operator-run acceptance against a dedicated Stripe sandbox simulation only.
# Advances one explicitly marked test clock; never creates a charge directly,
# creates/deletes a customer or subscription, or accesses live Stripe.
set +x
set -eu
umask 077

fail() { printf '%s\n' "$1" >&2; exit "${2:-1}"; }
[ "${BILLWATCH_STRIPE_SANDBOX_LIFECYCLE:-}" = true ] ||
    fail 'Set BILLWATCH_STRIPE_SANDBOX_LIFECYCLE=true to authorize advancing this dedicated sandbox clock.' 77
[ "$#" = 6 ] || fail 'Usage: verify-stripe-sandbox-trial-lifecycle.sh <protected-directory> <clock-id> <customer-id> <subscription-id> <monthly|yearly> <success|failure|cancel>' 64
for executable in curl jq stat awk grep mktemp sleep; do
    command -v "$executable" >/dev/null 2>&1 || fail "$executable is required." 64
done
env_file="$1/.env.production"
clock="$2" customer="$3" subscription="$4" interval="$5" scenario="$6"
[ -f "$env_file" ] && [ ! -L "$env_file" ] || fail 'Protected regular environment file required.' 77
[ "$(stat -c '%a' "$env_file")" = 600 ] && [ "$(stat -c '%u' "$env_file")" = "$(id -u)" ] ||
    fail 'The environment file must be owned by the operator and have mode 600.' 77
id_matches() { printf '%s' "$1" | grep -Eq "^$2[A-Za-z0-9]+$"; }
id_matches "$clock" 'clock_' && id_matches "$customer" 'cus_' && id_matches "$subscription" 'sub_' ||
    fail 'Invalid Stripe simulation object identifier.' 64
account="${BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID:-}"
id_matches "$account" 'acct_' || fail 'Set the expected sandbox account ID.' 64
case "$scenario" in success|failure|cancel) ;; *) fail 'Choose success, failure, or cancel.' 64 ;; esac
read_setting() {
    count="$(awk -F= -v k="$1" '$1 == k { n++ } END { print n + 0 }' "$env_file")"
    [ "$count" = 1 ] || fail "$1 must appear exactly once." 77
    awk -v prefix="$1=" 'index($0, prefix) == 1 { print substr($0, length(prefix)+1); exit }' "$env_file"
}
[ "$(read_setting BILLWATCH_STRIPE_ENABLED)" = true ] &&
    [ "$(read_setting BILLWATCH_STRIPE_FREE_TRIAL_ENABLED)" = true ] &&
    [ "$(read_setting BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED)" = false ] ||
    fail 'Require enabled sandbox billing and trial, with enforcement disabled.' 77
key="$(read_setting STRIPE_SECRET_KEY)"
printf '%s' "$key" | grep -Eq '^(rk|sk)_test_[A-Za-z0-9_]+$' || fail 'Only a Stripe test-mode key is permitted.' 77
case "$interval" in
    monthly) price="$(read_setting STRIPE_MONTHLY_PRICE_ID)"; cents=999; cadence=month ;;
    yearly) price="$(read_setting STRIPE_YEARLY_PRICE_ID)"; cents=9999; cadence=year ;;
    *) fail 'Choose monthly or yearly.' 64 ;;
esac
id_matches "$price" 'price_' || fail 'Invalid configured price.' 77
work="$(mktemp -d)"
chmod 700 "$work"
trap 'rm -rf "$work"' EXIT
trap 'exit 1' HUP INT TERM
auth="$work/stripe.curl" response="$work/response.json"
printf 'header = "Authorization: Bearer %s"\n' "$key" > "$auth"
unset key

stripe_request() {
    method="$1" path="$2" label="$3"
    shift 3
    if ! code="$(curl --disable --silent --show-error --request "$method" \
        --proto '=https' --tlsv1.2 --max-time 20 --max-redirs 0 \
        --config "$auth" --output "$response" --write-out '%{http_code}' \
        "$@" "https://api.stripe.com/v1/$path")"; then
        fail "Stripe request failed for $label." 69
    fi
    [ "$code" = 200 ] || fail "Stripe did not return HTTP 200 for $label." 69
    jq -e 'type == "object"' "$response" >/dev/null 2>&1 || fail "Invalid Stripe response for $label." 69
}
check() {
    label="$1"; shift
    jq -e "$@" "$response" >/dev/null 2>&1 || fail "$label" 69
}
stripe_request GET account 'approved account'
check 'Stripe account does not match the expected sandbox account.' --arg id "$account" '.id == $id'
stripe_request GET "prices/$price" 'approved price'
check 'Selected price is not the approved sandbox recurring price.' --arg id "$price" --arg cadence "$cadence" --argjson cents "$cents" '
    .id == $id and .object == "price" and .livemode == false and .active == true and
    .currency == "usd" and .unit_amount == $cents and .type == "recurring" and
    .billing_scheme == "per_unit" and .recurring.interval == $cadence and .recurring.interval_count == 1 and
    .recurring.usage_type == "licensed" and .recurring.meter == null and .recurring.trial_period_days == null and
    .transform_quantity == null and .custom_unit_amount == null'

stripe_request GET "test_helpers/test_clocks/$clock" 'dedicated simulation clock'
check 'Clock must be ready, test-mode, and named FullWorth trial acceptance <run-id>.' --arg id "$clock" '
    .id == $id and .object == "test_helpers.test_clock" and .livemode == false and .status == "ready" and
    (.name | type == "string" and test("^FullWorth trial acceptance [A-Za-z0-9-]+$")) and
    (.frozen_time | type == "number" and . > 0 and floor == .)'
run_id="$(jq -r '.name | sub("^FullWorth trial acceptance "; "")' "$response")"
frozen="$(jq -r '.frozen_time' "$response")"
stripe_request GET "customers/$customer" 'dedicated sandbox customer'
check 'Customer does not belong to the marked test clock and acceptance run.' --arg id "$customer" --arg clock "$clock" --arg run "$run_id" '
    .id == $id and .object == "customer" and .livemode == false and .deleted != true and
    .test_clock == $clock and .metadata.fullworth_acceptance_run == $run'
customer_payment_method="$(jq -r '.invoice_settings.default_payment_method // empty' "$response")"
# Do not advance a clock shared by another customer or subscription.
stripe_request GET "customers?test_clock=$clock&limit=100" 'clock customer isolation'
check 'Clock must contain exactly the designated customer.' --arg id "$customer" '
    .object == "list" and .has_more == false and (.data | length == 1) and .data[0].id == $id'
stripe_request GET "subscriptions?customer=$customer&status=all&limit=100" 'clock subscription isolation'
check 'Customer must contain exactly the designated subscription.' --arg id "$subscription" '
    .object == "list" and .has_more == false and (.data | length == 1) and .data[0].id == $id'

read_subscription() { stripe_request GET "subscriptions/$subscription?expand%5B%5D=latest_invoice" 'subscription lifecycle state'; }
check_subscription() {
    check 'Subscription ownership, mode or price differs from the requested scenario.' \
        --arg id "$subscription" --arg customer "$customer" --arg clock "$clock" --arg price "$price" '
        .id == $id and .object == "subscription" and .livemode == false and .customer == $customer and .test_clock == $clock and
        .collection_method == "charge_automatically" and .items.has_more == false and
        (.items.data | length == 1) and .items.data[0].price.id == $price and .items.data[0].quantity == 1 and
        (.latest_invoice | type == "object" and .object == "invoice" and .livemode == false and .currency == "usd" and .customer == $customer)'
}
read_subscription
check_subscription
check 'Subscription must be in its exact seven-day zero-dollar trial.' '
    .status == "trialing" and (.trial_start | type == "number" and floor == .) and
    (.trial_end | type == "number" and floor == .) and .trial_end - .trial_start == 604800 and
    .trial_settings.end_behavior.missing_payment_method == "cancel" and .automatic_tax.enabled == false and
    .latest_invoice.status == "paid" and .latest_invoice.amount_due == 0 and .latest_invoice.amount_paid == 0'
trial_start="$(jq -r '.trial_start' "$response")"
trial_end="$(jq -r '.trial_end' "$response")"
trial_invoice="$(jq -r '.latest_invoice.id' "$response")"
id_matches "$trial_invoice" 'in_' || fail 'Invalid trial invoice ID.' 69
[ "$frozen" -ge "$trial_start" ] && [ "$frozen" -lt "$trial_end" ] || fail 'Simulation must start before trial expiry.' 69
case "$scenario" in
    cancel) check 'Cancel scenario requires cancellation already scheduled at trial end.' '(.cancel_at_period_end == true or .cancel_at == .trial_end)' ;;
    *) check 'Renewal scenario must not be scheduled for cancellation.' '.cancel_at_period_end == false and .cancel_at == null' ;;
esac
payment_method="$(jq -r '.default_payment_method // empty' "$response")"
[ -n "$payment_method" ] || payment_method="$customer_payment_method"
id_matches "$payment_method" 'pm_' || fail 'Trial must have an attached default card payment method.' 69
stripe_request GET "payment_methods/$payment_method" 'attached sandbox card'
check 'Default payment method must be a sandbox card owned by this customer.' --arg id "$payment_method" --arg customer "$customer" '
    .id == $id and .object == "payment_method" and .livemode == false and .customer == $customer and .type == "card"'
printf '%s\n' 'PASS exact seven-day trial, zero-dollar paid invoice, approved price, and attached sandbox card'

advance_clock() {
    target="$1"
    [ "$target" -gt "$frozen" ] || fail 'Refusing to move a simulation backwards.' 69
    stripe_request POST "test_helpers/test_clocks/$clock/advance" 'advance marked sandbox clock' --data-urlencode "frozen_time=$target"
    check 'Advance response did not identify the approved sandbox test clock.' --arg id "$clock" '.id == $id and .livemode == false'
    attempts=0
    while [ "$attempts" -lt 90 ]; do
        stripe_request GET "test_helpers/test_clocks/$clock" 'wait for simulation clock'
        check 'Unexpected test clock state during advancement.' --arg id "$clock" '.id == $id and .livemode == false and (.status == "ready" or .status == "advancing")'
        if jq -e --argjson target "$target" '.status == "ready" and .frozen_time == $target' "$response" >/dev/null; then
            frozen="$target"
            return
        fi
        attempts=$((attempts + 1)); sleep 2
    done
    fail 'Timed out waiting for sandbox clock; inspect the simulation before retrying.' 69
}

reminder=$((trial_end - 259200 + 60))
if [ "$frozen" -lt "$reminder" ]; then
    advance_clock "$reminder"
    read_subscription; check_subscription
    check 'Subscription must remain trialing through the default reminder window.' '.status == "trialing" and .latest_invoice.amount_paid == 0'
    printf '%s\n' 'PASS trial remains active at the default reminder window; check the signed trial_will_end event separately'
fi
# Stripe finalizes automatic collection invoices after creation; allow two
# simulated hours for finalization/payment. A missed webhook can delay this.
advance_clock "$((trial_end + 7200))"
read_subscription; check_subscription
case "$scenario" in
    success)
        check 'First renewal did not settle at the approved USD price.' --arg old "$trial_invoice" --argjson cents "$cents" '
            .status == "active" and .latest_invoice.id != $old and .latest_invoice.status == "paid" and
            .latest_invoice.amount_due == $cents and .latest_invoice.amount_paid == $cents'
        printf '%s\n' 'PASS automatic first renewal settled at the selected plan price' ;;
    failure)
        check 'Expected a failed automatic renewal attempt with no paid amount.' --arg old "$trial_invoice" --argjson cents "$cents" '
            (.status == "active" or .status == "past_due" or .status == "unpaid" or .status == "canceled") and
            .latest_invoice.id != $old and (.latest_invoice.status == "open" or .latest_invoice.status == "uncollectible" or .latest_invoice.status == "void") and
            .latest_invoice.amount_due == $cents and .latest_invoice.amount_paid == 0 and
            .latest_invoice.attempted == true and .latest_invoice.attempt_count >= 1'
        printf '%s\n' 'PASS automatic first renewal was attempted but not paid' ;;
    cancel)
        check 'Scheduled trial cancellation did not terminate the subscription.' '.status == "canceled"'
        stripe_request GET "invoices?customer=$customer&subscription=$subscription&limit=100" 'canceled trial invoice history'
        check 'Cancellation must not create a nonzero invoice or payment.' '
            .object == "list" and .has_more == false and (.data | length > 0) and
            all(.data[]; .livemode == false and .amount_due == 0 and .amount_paid == 0)'
        printf '%s\n' 'PASS trial canceled without a renewal invoice or payment' ;;
esac
printf '%s\n' 'PASS sandbox provider lifecycle only. Separately verify signed webhook delivery, receipt, account entitlement, and customer-facing UX against the exact acceptance deployment.'
