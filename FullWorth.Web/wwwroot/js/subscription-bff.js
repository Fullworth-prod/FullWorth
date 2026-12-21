let token = null;

async function requestToken() {
    if (token) return token;

    const response = await fetch("/bff/antiforgery", {
        credentials: "same-origin",
        redirect: "error",
        cache: "no-store"
    });

    const result = await handle(response, "Unable to establish a secure request.");
    if (typeof result?.requestToken !== "string" || !result.requestToken.trim()) {
        throw new Error("Unable to establish a secure request.");
    }

    token = result.requestToken;
    return token;
}

async function handle(response, fallbackMessage) {
    if (response.redirected) {
        throw new Error(fallbackMessage);
    }

    // A subsequent user attempt can obtain a fresh token; do not replay writes.
    if ([400, 401, 403].includes(response.status)) {
        token = null;
    }
    if (response.status === 401) {
        window.location.assign("/login");
        throw new Error("Session expired.");
    }

    if (!response.ok) {
        let message = fallbackMessage;

        try {
            const problem = await response.json();
            if (problem && typeof problem.title === "string" && problem.title.trim()) {
                message = problem.title.trim();
            }
        } catch {
        }

        throw new Error(message);
    }

    const contentType = response.headers.get("content-type") ?? "";
    if (contentType.split(";")[0].trim().toLowerCase() !== "application/json") {
        throw new Error(fallbackMessage);
    }

    try {
        return await response.json();
    } catch {
        throw new Error(fallbackMessage);
    }
}

async function postJson(path, body, fallbackMessage) {
    return await handle(await fetch(path, {
        method: "POST",
        credentials: "same-origin",
        redirect: "error",
        cache: "no-store",
        headers: {
            "Accept": "application/json",
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": await requestToken()
        },
        body: JSON.stringify(body)
    }), fallbackMessage);
}

async function postEmpty(path, fallbackMessage) {
    return await handle(await fetch(path, {
        method: "POST",
        credentials: "same-origin",
        redirect: "error",
        cache: "no-store",
        headers: {
            "Accept": "application/json",
            "X-CSRF-TOKEN": await requestToken()
        }
    }), fallbackMessage);
}

export async function getSubscription() {
    return await handle(await fetch("/bff/subscription", {
        credentials: "same-origin",
        redirect: "error",
        cache: "no-store",
        headers: { "Accept": "application/json" }
    }), "FullWorth could not load your subscription status.");
}

export async function getSubscriptionPlans() {
    return await handle(await fetch("/bff/subscription/plans", {
        credentials: "same-origin",
        redirect: "error",
        cache: "no-store",
        headers: { "Accept": "application/json" }
    }), "FullWorth could not load paid subscription plans.");
}

// FullWorth uses Stripe's standard hosted domains. Do not navigate to an
// arbitrary HTTPS URL (or the other billing flow) supplied in a response.
function stripeHostedDestination(value, expectedHost, message) {
    if (typeof value !== "string" || value !== value.trim() ||
        !value.startsWith("https://") || /[\\\s\u0000-\u001f\u007f]/.test(value)) {
        throw new Error(message);
    }

    let destination;
    try {
        destination = new URL(value);
    } catch {
        throw new Error(message);
    }

    if (destination.protocol !== "https:" || destination.hostname !== expectedHost ||
        destination.port || destination.username || destination.password) {
        throw new Error(message);
    }

    return destination.href;
}

export async function startCheckout(billingInterval, expectedTrialDays = null) {
    const result = await postJson(
        "/bff/subscription/checkout",
        { billingInterval, expectedTrialDays },
        "FullWorth could not start checkout.");

    window.location.assign(stripeHostedDestination(result?.url, "checkout.stripe.com",
        "FullWorth received an invalid checkout destination."));
}

export async function openBillingPortal() {
    const result = await postEmpty(
        "/bff/subscription/billing-portal",
        "FullWorth could not open subscription management.");

    window.location.assign(stripeHostedDestination(result?.url, "billing.stripe.com",
        "FullWorth received an invalid subscription management destination."));
}

export async function syncPaidSubscription() {
    return await postEmpty(
        "/bff/subscription/sync",
        "FullWorth could not refresh your paid subscription.");
}

export async function redeemAccessKey(accessKey) {
    return await postJson(
        "/bff/subscription/access-keys/redeem",
        { accessKey },
        "That access key could not be redeemed.");
}
