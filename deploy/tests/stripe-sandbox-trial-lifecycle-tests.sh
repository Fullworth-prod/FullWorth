#!/bin/sh
# No real network or Stripe credentials: the curl mock records all requests.
set -eu
umask 077
script_dir="$(CDPATH='' cd -- "$(dirname -- "$0")" && pwd)"
runner="$script_dir/../verify-stripe-sandbox-trial-lifecycle.sh"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
trap 'exit 1' HUP INT TERM
mkdir -p "$work/bin" "$work/protected"
export MOCK_STATE="$work/state" MOCK_LOG="$work/requests"
cat > "$work/bin/curl" <<'PY'
#!/usr/bin/env python3
import json, os, pathlib, sys
args = sys.argv[1:]
method = args[args.index('--request') + 1]
output = pathlib.Path(args[args.index('--output') + 1])
url = args[-1]
assert url.startswith('https://api.stripe.com/v1/'), 'unexpected remote URL'
path = url.removeprefix('https://api.stripe.com/v1/')
assert '--config' in args and not any('sk_test_' in arg for arg in args)
state = pathlib.Path(os.environ['MOCK_STATE'])
log = pathlib.Path(os.environ['MOCK_LOG'])
with log.open('a') as f: f.write(method + ' ' + path + '\n')
start = 1800000000; end = start + 604800
frozen = int(state.read_text()) if state.exists() else start
scenario = os.environ.get('MOCK_SCENARIO', 'success')
fault = os.environ.get('MOCK_FAULT', '')
interval = os.environ.get('MOCK_INTERVAL', 'monthly')
price = 'price_month' if interval == 'monthly' else 'price_year'
cents = 999 if interval == 'monthly' else 9999
live = fault == 'live_object'
base = {'livemode': live}
invoice = {'object': 'invoice', 'livemode': False, 'customer': 'cus_test', 'id': 'in_trial', 'status': 'paid', 'currency': 'usd', 'amount_due': 0, 'amount_paid': 0}
if path == 'account':
    data = {'id': 'acct_other' if fault == 'account' else 'acct_test'}
elif path == 'prices/' + price:
    data = {**base, 'id': price, 'object': 'price', 'active': True, 'currency': 'usd', 'unit_amount': cents + (fault == 'price'), 'type': 'recurring', 'billing_scheme': 'per_unit', 'recurring': {'interval': 'month' if interval == 'monthly' else 'year', 'interval_count': 1, 'usage_type': 'licensed'}}
elif path == 'test_helpers/test_clocks/clock_test':
    data = {**base, 'id': 'clock_test', 'object': 'test_helpers.test_clock', 'name': 'Unrelated' if fault == 'unmarked' else 'FullWorth trial acceptance run-123', 'status': 'ready', 'frozen_time': frozen}
elif path == 'customers/cus_test':
    data = {**base, 'object': 'customer', 'id': 'cus_test', 'test_clock': 'clock_other' if fault == 'ownership' else 'clock_test', 'metadata': {'fullworth_acceptance_run': 'other' if fault == 'metadata' else 'run-123'}, 'invoice_settings': {'default_payment_method': 'pm_test'}}
elif path == 'customers?test_clock=clock_test&limit=100':
    data = {'object': 'list', 'has_more': False, 'data': [{'id': 'cus_test'}] + ([{'id': 'cus_other'}] if fault == 'shared_clock' else [])}
elif path == 'subscriptions?customer=cus_test&status=all&limit=100':
    data = {'object': 'list', 'has_more': False, 'data': [{'id': 'sub_test'}] + ([{'id': 'sub_other'}] if fault == 'shared_customer' else [])}
elif path.startswith('subscriptions/sub_test?'):
    status = 'trialing'
    if frozen >= end:
        if scenario == 'cancel': status = 'canceled'
        else:
            status = 'active' if scenario == 'success' else 'past_due'
            invoice.update(id='in_renewal', status='paid' if scenario == 'success' else 'open', amount_due=cents, amount_paid=cents if scenario == 'success' else 0, attempted=True, attempt_count=1)
            if fault == 'renewal_amount': invoice['amount_paid'] += 1
            if fault == 'renewal_unsettled': invoice['status'] = 'open'
            if fault == 'not_attempted': invoice['attempted'] = False
    data = {**base, 'object': 'subscription', 'status': status, 'id': 'sub_test', 'customer': 'cus_test', 'test_clock': 'clock_test', 'collection_method': 'charge_automatically', 'automatic_tax': {'enabled': False}, 'trial_settings': {'end_behavior': {'missing_payment_method': 'cancel'}}, 'items': {'has_more': False, 'data': [{'price': {'id': price}, 'quantity': 1}]}, 'latest_invoice': invoice, 'trial_start': start, 'trial_end': end + (1 if fault == 'duration' else 0), 'cancel_at_period_end': scenario == 'cancel', 'cancel_at': end if scenario == 'cancel' else None}
elif path == 'payment_methods/pm_test':
    data = {**base, 'object': 'payment_method', 'id': 'pm_test', 'customer': 'cus_test', 'type': 'us_bank_account' if fault == 'non_card' else 'card'}
elif path == 'test_helpers/test_clocks/clock_test/advance':
    assert method == 'POST', 'clock advancement must be POST'
    assert fault not in {'account','price','live_object','unmarked','ownership','metadata','shared_clock','shared_customer','duration','non_card'}, 'unsafe test clock advance before preconditions'
    target = int(args[args.index('--data-urlencode') + 1].split('=')[1]); assert target > frozen
    state.write_text(str(target)); data = {'id': 'clock_test', 'livemode': False, 'status': 'advancing'}
elif path == 'invoices?customer=cus_test&subscription=sub_test&limit=100':
    if fault == 'cancel_invoice': invoice['amount_due'] = cents
    data = {'object': 'list', 'data': [invoice], 'has_more': False}
else:
    raise AssertionError('unexpected request: ' + path)
assert method in ('GET', 'POST') and (method == 'GET' or path.endswith('/advance'))
output.write_text(json.dumps(data)); print('200', end='')
PY
chmod 700 "$work/bin/curl"
export PATH="$work/bin:$PATH"
export BILLWATCH_STRIPE_PROVIDER_EXPECTED_ACCOUNT_ID=acct_test
export BILLWATCH_STRIPE_SANDBOX_LIFECYCLE=true
file="$work/protected/.env.production"
cat > "$file" <<'SETTINGS'
BILLWATCH_STRIPE_ENABLED=true
BILLWATCH_STRIPE_FREE_TRIAL_ENABLED=true
BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED=false
STRIPE_SECRET_KEY=sk_test_synthetic
STRIPE_MONTHLY_PRICE_ID=price_month
STRIPE_YEARLY_PRICE_ID=price_year
SETTINGS
chmod 600 "$file"
run() { sh "$runner" "$work/protected" clock_test cus_test sub_test "$1" "$2" > "$work/output" 2>&1; }
reset() { rm -f "$MOCK_STATE" "$MOCK_LOG"; }
for interval in monthly yearly; do
    for scenario in success failure cancel; do
        reset; export MOCK_INTERVAL="$interval" MOCK_SCENARIO="$scenario" MOCK_FAULT=''
        if ! run "$interval" "$scenario"; then cat "$work/output"; exit 1; fi
        [ "$(grep -c '^POST .*\/advance$' "$MOCK_LOG")" = 2 ]
        grep -q 'PASS sandbox provider lifecycle only' "$work/output"
    done
done
printf '%s\n' 'PASS monthly and yearly successful renewal, failed renewal, and cancellation simulation fixtures'
export MOCK_INTERVAL=monthly MOCK_SCENARIO=success
for fault in account price live_object unmarked ownership metadata shared_clock shared_customer duration non_card; do
    reset; export MOCK_FAULT="$fault"
    if run monthly success; then echo "Unexpected success: $fault"; exit 1; fi
    if grep -q '^POST ' "$MOCK_LOG"; then echo "Unexpected mutation: $fault"; exit 1; fi
done
printf '%s\n' 'PASS isolation, mode, ownership, approved catalog, exact trial, and card guards disallow advancement'
for fault in renewal_amount renewal_unsettled not_attempted cancel_invoice; do
    reset; export MOCK_FAULT="$fault" MOCK_SCENARIO=success
    [ "$fault" != not_attempted ] || export MOCK_SCENARIO=failure
    [ "$fault" != cancel_invoice ] || export MOCK_SCENARIO=cancel
    if run monthly "$MOCK_SCENARIO"; then echo "Unexpected acceptance: $fault"; exit 1; fi
    [ "$(grep -c '^POST .*\/advance$' "$MOCK_LOG")" = 2 ]
done
printf '%s\n' 'PASS incorrect renewal amount, unpaid renewal, missing failure attempt, and cancellation invoice rejected'
reset; export MOCK_FAULT='' MOCK_SCENARIO=success BILLWATCH_STRIPE_SANDBOX_LIFECYCLE=false
if run monthly success; then echo 'Missing opt-in accepted'; exit 1; fi
[ ! -e "$MOCK_LOG" ]
export BILLWATCH_STRIPE_SANDBOX_LIFECYCLE=true
sed -i 's/sk_test_synthetic/sk_live_synthetic/' "$file"
if run monthly success; then echo 'Live key accepted'; exit 1; fi
[ ! -e "$MOCK_LOG" ]
printf '%s\n' 'PASS opt-in and live-key rejection without any remote request'
