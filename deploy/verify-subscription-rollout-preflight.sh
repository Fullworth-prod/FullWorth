#!/bin/sh

set -eu

deployment_directory="${1:-}"

fail()
{
    printf '%s\n' "$1" >&2
    exit "${2:-1}"
}

read_env_value()
{
    key="$1"
    sed -n "s/^${key}=//p" "$environment_file" | tail -n 1
}

is_placeholder()
{
    case "$1" in
        ""|*replace*|*example.com*) return 0 ;;
        *) return 1 ;;
    esac
}

[ "${BILLWATCH_SUBSCRIPTION_ROLLOUT_PREFLIGHT:-}" = "true" ] ||
    fail "Set BILLWATCH_SUBSCRIPTION_ROLLOUT_PREFLIGHT=true to run the subscription rollout preflight." 77

[ -n "$deployment_directory" ] || fail "A FullWorth production deployment directory is required." 64
[ -d "$deployment_directory" ] || fail "The FullWorth production deployment directory does not exist." 64

environment_file="$deployment_directory/.env.production"
[ -f "$environment_file" ] || fail "The production environment file is missing." 64
[ ! -L "$environment_file" ] || fail "The production environment file must not be a symbolic link." 77

mode="$(stat -c '%a' "$environment_file" 2>/dev/null || true)"
[ "$mode" = "600" ] || fail "The production environment file must have mode 600." 77

# Do not let conflicting or repeated protected settings be interpreted
# differently by the rollout harness, Compose, and the application.
for key in BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED BILLWATCH_SUBSCRIPTION_ENFORCEMENT_COHORT BILLWATCH_STRIPE_ENABLED BILLWATCH_STRIPE_FREE_TRIAL_ENABLED STRIPE_SECRET_KEY STRIPE_WEBHOOK_SECRET STRIPE_MONTHLY_PRICE_ID STRIPE_YEARLY_PRICE_ID STRIPE_FREE_TRIAL_PAYMENT_METHOD_CONFIGURATION_ID
do
    count="$(awk -F= -v key="$key" '$1 == key { count++ } END { print count + 0 }' "$environment_file")"
    [ "$count" -le 1 ] || fail "$key must not appear more than once." 77
done

expected_stripe_mode="${BILLWATCH_SUBSCRIPTION_ROLLOUT_EXPECTED_STRIPE_MODE:-test}"
case "$expected_stripe_mode" in
    test|live) ;;
    *) fail "BILLWATCH_SUBSCRIPTION_ROLLOUT_EXPECTED_STRIPE_MODE must be test or live." 64 ;;
esac

enforcement="$(read_env_value BILLWATCH_SUBSCRIPTION_ENFORCEMENT_ENABLED | tr '[:upper:]' '[:lower:]')"
[ "$enforcement" = "false" ] || fail "Subscription enforcement must remain disabled during preflight." 77

stripe_enabled="$(read_env_value BILLWATCH_STRIPE_ENABLED | tr '[:upper:]' '[:lower:]')"
[ "$stripe_enabled" = "true" ] || fail "Stripe must be enabled and verified before subscription enforcement rollout." 77

cohort="$(read_env_value BILLWATCH_SUBSCRIPTION_ENFORCEMENT_COHORT)"
expected_cohort="${BILLWATCH_SUBSCRIPTION_ROLLOUT_EXPECTED_COHORT:-InternalTester}"
[ -n "$cohort" ] || fail "A non-empty subscription enforcement cohort is required." 77
[ "$cohort" = "$expected_cohort" ] || fail "The configured subscription enforcement cohort does not match the approved rollout cohort." 77

for key in STRIPE_SECRET_KEY STRIPE_WEBHOOK_SECRET STRIPE_MONTHLY_PRICE_ID STRIPE_YEARLY_PRICE_ID
do
    value="$(read_env_value "$key")"
    if is_placeholder "$value"; then
        fail "$key is missing or still contains a placeholder value." 77
    fi

done

case "$(read_env_value STRIPE_SECRET_KEY)" in
    sk_test_*|rk_test_*) configured_stripe_mode=test ;;
    sk_live_*|rk_live_*) configured_stripe_mode=live ;;
    *) fail "STRIPE_SECRET_KEY does not have a recognized Stripe API-key prefix." 77 ;;
esac
[ "$configured_stripe_mode" = "$expected_stripe_mode" ] ||
    fail "Stripe API-key mode does not match the expected rollout mode." 77

case "$(read_env_value STRIPE_WEBHOOK_SECRET)" in
    whsec_*) ;;
    *) fail "STRIPE_WEBHOOK_SECRET does not have a recognized Stripe webhook-secret prefix." 77 ;;
esac

case "$(read_env_value STRIPE_MONTHLY_PRICE_ID)" in
    price_*) ;;
    *) fail "STRIPE_MONTHLY_PRICE_ID does not have a recognized Stripe price identifier prefix." 77 ;;
esac

case "$(read_env_value STRIPE_YEARLY_PRICE_ID)" in
    price_*) ;;
    *) fail "STRIPE_YEARLY_PRICE_ID does not have a recognized Stripe price identifier prefix." 77 ;;
esac

[ "$(read_env_value STRIPE_MONTHLY_PRICE_ID)" != "$(read_env_value STRIPE_YEARLY_PRICE_ID)" ] ||
    fail "Monthly and yearly Stripe price IDs must be distinct." 77

trial_enabled="$(read_env_value BILLWATCH_STRIPE_FREE_TRIAL_ENABLED)"
case "$trial_enabled" in
    ""|false) ;;
    true)
        trial_configuration="$(read_env_value STRIPE_FREE_TRIAL_PAYMENT_METHOD_CONFIGURATION_ID)"
        if is_placeholder "$trial_configuration" ||
           ! printf '%s' "$trial_configuration" | grep -Eq '^pmc_[A-Za-z0-9]+$'; then
            fail "A dedicated Stripe payment method configuration ID is required for free trials." 77
        fi
        ;;
    *) fail "BILLWATCH_STRIPE_FREE_TRIAL_ENABLED must be true or false." 77 ;;
esac

printf '%s\n' "Subscription rollout preflight passed with enforcement still disabled for cohort: $cohort (configured Stripe key mode: $configured_stripe_mode)"
