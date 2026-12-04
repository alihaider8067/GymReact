

import { API_BASE_URL } from "./config.js";

const TOKEN_KEY = "gympro_token";

let onUnauthorizedCallback = null;


export function setUnauthorizedHandler(fn) {
    onUnauthorizedCallback = fn;
}

export function getToken() {
    return localStorage.getItem(TOKEN_KEY) || "";
}
export function getRole() {
    const token = getToken();
    if (!token) return null;

    try {
        const base64 = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
        const payload = JSON.parse(atob(base64));
        const role =
            payload.role ||
            payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];

        if (Array.isArray(role)) return role.includes("Admin") ? "Admin" : role[0];
        return role || null;
    } catch {
        return null;
    }
}

export function setToken(token) {
    if (token) {
        localStorage.setItem(TOKEN_KEY, token);
    } else {
        localStorage.removeItem(TOKEN_KEY);
    }
}

export function clearSession() {
    setToken(null);
}

// Equivalent to BaseHttpService + ApiAuthorizationHandler + ApiSessionExceptionFilter
async function request(path, { method = "GET", body, auth = true } = {}) {
    const headers = { Accept: "application/json" };

    if (body !== undefined) {
        headers["Content-Type"] = "application/json";
    }

    const token = getToken();
    if (auth && token) {
        headers["Authorization"] = `Bearer ${token}`;
    }

    const response = await fetch(`${API_BASE_URL}${path}`, {
        method,
        headers,
        body: body !== undefined ? JSON.stringify(body) : undefined,
    });

    // 401 Unauthorized -> token clear + login redirect trigger
    if (response.status === 401) {
        clearSession();
        if (typeof onUnauthorizedCallback === "function") {
            onUnauthorizedCallback();
        }
        throw new Error("Session expired. Please log in again.");
    }

    const text = await response.text();
    let parsed = null;
    if (text) {
        try {
            parsed = JSON.parse(text);
        } catch {
            parsed = text;
        }
    }

    // 400 / 404 / 500 error handling
    if (!response.ok) {
        const message =
            (typeof parsed === "object" && parsed?.message) ||
            (typeof parsed === "string" && parsed) ||
            (response.status === 400
                ? "Validation errors have occurred."
                : response.status === 404
                    ? "The requested item could not be found."
                    : "Something went wrong, please try again.");

        const error = new Error(message);
        error.status = response.status;
        error.data = parsed;
        throw error;
    }

    return parsed;
}

// Account
export async function login({ email, password }) {
    const data = await request("/api/Account/login", {
        method: "POST",
        body: { email, password },
        auth: false,
    });
    if (data?.token) setToken(data.token);
    return data;
}

export async function register({ name, username, email, password, phone }) {
    const data = await request("/api/Account/register", {
        method: "POST",
        body: { name, username, email, password, phone },
        auth: false,
    });
    if (data?.token) setToken(data.token);
    return data;
}

// Checkout, Membership, Payment, Plan, Webhook
export const checkout = (body) =>
    request("/api/Checkout", { method: "POST", body });

export const getMemberships = () => request("/api/Membership");
export const getMembershipById = (id) =>
    request(`/api/Membership/${encodeURIComponent(id)}`);
export const updateMembership = (id, body) =>
    request(`/api/Membership/${encodeURIComponent(id)}`, { method: "PUT", body });
export const deleteMembership = (id) =>
    request(`/api/Membership/${encodeURIComponent(id)}`, { method: "DELETE" });

export const getPayments = () => request("/api/Payment");
export const getPaymentById = (id) =>
    request(`/api/Payment/${encodeURIComponent(id)}`);
export const getMyPayments = () => request("/api/Payment/my");
export const getPaymentsByUser = (userId) =>
    request(`/api/Payment/user/${encodeURIComponent(userId)}`);
export const getPaymentByTransaction = (transactionId) =>
    request(`/api/Payment/transaction/${encodeURIComponent(transactionId)}`);

export const getPlans = () => request("/api/Plan");
export const createPlan = (body) =>
    request("/api/Plan", { method: "POST", body });
export const getPlanById = (id) =>
    request(`/api/Plan/${encodeURIComponent(id)}`);
export const updatePlan = (id, body) =>
    request(`/api/Plan/${encodeURIComponent(id)}`, { method: "PUT", body });
export const deletePlan = (id) =>
    request(`/api/Plan/${encodeURIComponent(id)}`, { method: "DELETE" });

export const triggerStripeWebhook = () =>
    request("/api/webhooks/stripe", { method: "POST", auth: false });