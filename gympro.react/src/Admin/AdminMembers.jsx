
import { useEffect, useRef, useState, useCallback } from "react";
import {
    getMemberships,
    getMembershipById,
    getPlans,
    getPayments,
    getPaymentById,
} from "../Services/GymProService.jsx";

import { createHubConnection } from "../Services/SignalR.jsx";

function formatDate(value) {
    if (!value) return "-";
    const d = new Date(value);
    return Number.isNaN(d.getTime()) ? String(value) : d.toLocaleDateString();
}

function formatMoney(amount, digits = 0) {
    if (amount === undefined || amount === null || amount === "") return "-";
    const n = Number(amount);
    if (Number.isNaN(n)) return String(amount);

    return new Intl.NumberFormat("en-US", {
        style: "currency",
        currency: "USD",
        maximumFractionDigits: digits,
    }).format(n);
}

function membershipTone(status) {
    const s = String(status ?? "").toLowerCase();

    if (s.includes("inactive") || s.includes("expire") || s.includes("cancel"))
        return "bg-red-50 text-red-700";

    if (s.includes("active")) return "bg-teal-50 text-teal-800";

    return "bg-slate-100 text-slate-700";
}

function paymentTone(status) {
    const s = String(status ?? "").toLowerCase();

    if (s.includes("fail") || s.includes("cancel") || s.includes("refund"))
        return "bg-red-50 text-red-700";

    if (s.includes("pend") || s.includes("process"))
        return "bg-amber-50 text-amber-800";

    if (s.includes("succe") || s.includes("paid") || s.includes("complete"))
        return "bg-teal-50 text-teal-800";

    return "bg-slate-100 text-slate-700";
}

function Badge({ status, tone }) {
    const empty = status === null || status === undefined || status === "";

    return (
        <span className={`inline-block rounded-full px-3 py-1 text-xs font-semibold ${tone(status)}`}>
            {empty ? "-" : String(status)}
        </span>
    );
}

const payAmount = (p) => p.amount ?? p.totalAmount ?? p.price ?? null;

const payDate = (p) =>
    p.paymentDate ?? p.createdAt ?? p.date ?? p.paidAt ?? p.createdOn ?? null;

const payTransaction = (p) =>
    p.transactionId ?? p.paymentIntentId ?? p.stripeSessionId ?? null;

const same = (a, b) =>
    a !== undefined &&
    a !== null &&
    b !== undefined &&
    b !== null &&
    String(a).toLowerCase() === String(b).toLowerCase();

function AdminMembers() {
    const [rows, setRows] = useState([]);
    const [plans, setPlans] = useState([]);
    const [payments, setPayments] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    const [selectedId, setSelectedId] = useState(null);
    const [detail, setDetail] = useState(null);
    const [detailPayment, setDetailPayment] = useState(null);
    const [detailLoading, setDetailLoading] = useState(false);
    const [detailError, setDetailError] = useState("");

    const requestRef = useRef(0);

    // Load memberships, plans and payments
    const loadData = useCallback(async () => {
        try {
            const [memberships, planList, paymentList] = await Promise.all([
                getMemberships(),
                getPlans().catch(() => []),
                getPayments().catch(() => []),
            ]);

            setRows(Array.isArray(memberships) ? memberships : []);
            setPlans(Array.isArray(planList) ? planList : []);
            setPayments(Array.isArray(paymentList) ? paymentList : []);

            setError("");
        } catch (err) {
            setError(err.message || "Failed to load data.");
        } finally {
            setLoading(false);
        }
    }, []);

    // Initial API Load
    useEffect(() => {
        let cancelled = false;

        async function fetchInitialData() {
            try {
                const [memberships, planList, paymentList] =
                    await Promise.all([
                        getMemberships(),
                        getPlans().catch(() => []),
                        getPayments().catch(() => []),
                    ]);

                if (cancelled) return;

                setRows(Array.isArray(memberships) ? memberships : []);
                setPlans(Array.isArray(planList) ? planList : []);
                setPayments(Array.isArray(paymentList) ? paymentList : []);
                setError("");
            } catch (err) {
                if (!cancelled) {
                    setError(err.message || "Failed to load data.");
                }
            } finally {
                if (!cancelled) {
                    setLoading(false);
                }
            }
        }

        fetchInitialData();

        return () => {
            cancelled = true;
        };
    }, []);

    // SignalR Connection

    useEffect(() => {
        const connection = createHubConnection();

        let isActive = true;

        connection.on("PaymentUpdated", async () => {
            console.log("SignalR: PaymentUpdated received!");

            await loadData();
        });

        connection.on("MembershipChanged", async () => {
            console.log("SignalR: MembershipChanged received!");

            await loadData();
        });

        const startPromise = connection.start();

        startPromise
            .then(() => {
                if (isActive) {
                    console.log("SignalR Connected Successfully!");
                    console.log("Connection State:", connection.state);
                } else {
                    return connection.stop();
                }
            })
            .catch((error) => {
                if (isActive) {
                    console.error("SignalR Connection Error:", error);
                }
            });

        return () => {
            isActive = false;

            connection.off("PaymentUpdated");
            connection.off("MembershipChanged");

            startPromise
                .then(() => connection.stop())
                .catch(() => { });
        };
    }, [loadData]);

    const planById = Object.fromEntries(
        plans.map((p) => [String(p.id).toLowerCase(), p])
    );

    function userLabel(m) {
        const name =
            m.userName ??
            m.userFullName ??
            m.user?.name ??
            m.user?.userName ??
            null;

        if (name) return { text: name, known: true };

        return {
            text: `User ${String(m.userId ?? "").slice(0, 8)}`,
            known: false,
        };
    }

    function planLabel(m) {
        return (
            m.planName ??
            m.plan?.name ??
            planById[String(m.planId).toLowerCase()]?.name ??
            "Unknown plan"
        );
    }

    function findPayment(m) {
        const byMembership = payments.filter((p) => same(p.membershipId, m.id));

        const pool = byMembership.length
            ? byMembership
            : payments.filter((p) => same(p.userId, m.userId));

        return (
            [...pool].sort(
                (a, b) =>
                    new Date(payDate(b) ?? 0).getTime() -
                    new Date(payDate(a) ?? 0).getTime()
            )[0] ?? null
        );
    }

    // Load selected member details
    const openDetail = useCallback(async (row) => {
        const id = ++requestRef.current;
        const payment = findPayment(row);

        setSelectedId(row.id);
        setDetail(null);
        setDetailPayment(null);
        setDetailError("");
        setDetailLoading(true);

        try {
            const [membership, fullPayment] = await Promise.all([
                getMembershipById(row.id),
                payment?.id
                    ? getPaymentById(payment.id).catch(() => null)
                    : Promise.resolve(null),
            ]);

            if (requestRef.current !== id) return;

            setDetail(membership);
            setDetailPayment(fullPayment);
        } catch (err) {
            if (requestRef.current === id) {
                setDetailError(err.message);
            }
        } finally {
            if (requestRef.current === id) {
                setDetailLoading(false);
            }
        }
    }, [payments]);

    function closeDetail() {
        requestRef.current++;

        setSelectedId(null);
        setDetail(null);
        setDetailPayment(null);
        setDetailError("");
        setDetailLoading(false);
    }

    // Refresh open member detail after SignalR event
    useEffect(() => {
        if (!selectedId) return;

        const updatedRow = rows.find((r) => same(r.id, selectedId));

        if (updatedRow) {
            openDetail(updatedRow);
        }
    }, [rows, selectedId, openDetail]);

    // Escape key closes modal
    useEffect(() => {
        if (!selectedId) return;

        function onKey(e) {
            if (e.key === "Escape") closeDetail();
        }

        window.addEventListener("keydown", onKey);

        return () => window.removeEventListener("keydown", onKey);
    }, [selectedId]);

    const selectedRow = rows.find((r) => same(r.id, selectedId));

    const d = selectedRow
        ? { ...selectedRow, ...(detail || {}) }
        : null;

    const dPlan = d
        ? planById[String(d.planId).toLowerCase()]
        : null;

    const listPayment = selectedRow ? findPayment(selectedRow) : null;

    const dPayment =
        listPayment || detailPayment
            ? { ...(listPayment || {}), ...(detailPayment || {}) }
            : null;

    return (
        <div>
            <h1 className="text-3xl font-bold tracking-tight">Members</h1>

            <p className="mt-1 text-slate-600">
                Click a member to see their membership and payment details.
            </p>

            {loading && (
                <p className="mt-8 text-slate-500">Loading...</p>
            )}

            {error && (
                <p role="alert" className="mt-8 text-red-600">
                    {error}
                </p>
            )}

            {!loading && !error && rows.length === 0 && (
                <p className="mt-8 text-slate-500">
                    No memberships found yet.
                </p>
            )}

            {rows.length > 0 && (
                <div className="mt-8 overflow-x-auto rounded-xl border border-slate-200">
                    <table className="w-full text-left text-sm">
                        <thead className="bg-slate-50 text-slate-600">
                            <tr>
                                {[
                                    "Member",
                                    "Plan",
                                    "Start date",
                                    "End date",
                                    "Status",
                                    "Payment",
                                ].map((h) => (
                                    <th
                                        key={h}
                                        className="whitespace-nowrap px-4 py-3 font-semibold"
                                    >
                                        {h}
                                    </th>
                                ))}
                            </tr>
                        </thead>

                        <tbody>
                            {rows.map((m) => {
                                const user = userLabel(m);
                                const payment = findPayment(m);

                                return (
                                    <tr
                                        key={m.id}
                                        onClick={() => openDetail(m)}
                                        className="cursor-pointer border-t border-slate-200 transition hover:bg-slate-50"
                                    >
                                        <td className="px-4 py-3">
                                            <button
                                                type="button"
                                                onClick={(e) => {
                                                    e.stopPropagation();
                                                    openDetail(m);
                                                }}
                                                className={
                                                    user.known
                                                        ? "text-left font-semibold text-teal-800 underline-offset-4 hover:underline"
                                                        : "text-left italic text-slate-500 underline-offset-4 hover:underline"
                                                }
                                            >
                                                {user.text}
                                            </button>
                                        </td>

                                        <td className="px-4 py-3">
                                            {planLabel(m)}
                                        </td>

                                        <td className="whitespace-nowrap px-4 py-3">
                                            {formatDate(m.startDate)}
                                        </td>

                                        <td className="whitespace-nowrap px-4 py-3">
                                            {formatDate(m.endDate)}
                                        </td>

                                        <td className="px-4 py-3">
                                            <Badge
                                                status={m.status}
                                                tone={membershipTone}
                                            />
                                        </td>

                                        <td className="px-4 py-3">
                                            {payment ? (
                                                <div className="flex flex-wrap items-center gap-2">
                                                    <span className="font-medium">
                                                        {formatMoney(payAmount(payment))}
                                                    </span>

                                                    <Badge
                                                        status={payment.status}
                                                        tone={paymentTone}
                                                    />
                                                </div>
                                            ) : (
                                                <span className="text-slate-400">
                                                    No payment
                                                </span>
                                            )}
                                        </td>
                                    </tr>
                                );
                            })}
                        </tbody>
                    </table>
                </div>
            )}

            {/* Detail dialog */}
            {selectedId && d && (
                <div
                    className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4"
                    onClick={closeDetail}
                >
                    <div
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="member-detail-title"
                        onClick={(e) => e.stopPropagation()}
                        className="max-h-[90vh] w-full max-w-xl overflow-y-auto rounded-2xl bg-white p-6 shadow-xl sm:p-8"
                    >
                        <div className="flex items-start justify-between gap-4">
                            <h2
                                id="member-detail-title"
                                className="text-2xl font-bold tracking-tight"
                            >
                                {userLabel(d).text}
                            </h2>

                            <button
                                type="button"
                                onClick={closeDetail}
                                autoFocus
                                aria-label="Close"
                                className="rounded-md px-3 py-1 text-slate-600 transition hover:bg-slate-100"
                            >
                                Close
                            </button>
                        </div>

                        {detailLoading && (
                            <p className="mt-6 text-slate-500">
                                Loading details...
                            </p>
                        )}

                        {detailError && (
                            <p role="alert" className="mt-6 text-red-600">
                                {detailError}
                            </p>
                        )}

                        {!detailLoading && !detailError && (
                            <>
                                <h3 className="mt-8 text-lg font-semibold">
                                    Membership
                                </h3>

                                <dl className="mt-4 grid grid-cols-1 gap-x-6 gap-y-5 sm:grid-cols-2">
                                    <div>
                                        <dt className="text-sm text-slate-500">Plan</dt>
                                        <dd className="mt-1 font-semibold">
                                            {planLabel(d)}
                                        </dd>
                                    </div>

                                    <div>
                                        <dt className="text-sm text-slate-500">Status</dt>
                                        <dd className="mt-1">
                                            <Badge status={d.status} tone={membershipTone} />
                                        </dd>
                                    </div>

                                    <div>
                                        <dt className="text-sm text-slate-500">Plan price</dt>
                                        <dd className="mt-1">
                                            {formatMoney(dPlan?.price)}
                                        </dd>
                                    </div>

                                    <div>
                                        <dt className="text-sm text-slate-500">Plan duration</dt>
                                        <dd className="mt-1">
                                            {dPlan?.durationDays
                                                ? `${dPlan.durationDays} days`
                                                : "-"}
                                        </dd>
                                    </div>

                                    <div>
                                        <dt className="text-sm text-slate-500">Start date</dt>
                                        <dd className="mt-1">
                                            {formatDate(d.startDate)}
                                        </dd>
                                    </div>

                                    <div>
                                        <dt className="text-sm text-slate-500">End date</dt>
                                        <dd className="mt-1">
                                            {formatDate(d.endDate)}
                                        </dd>
                                    </div>

                                    <div className="sm:col-span-2">
                                        <dt className="text-sm text-slate-500">Membership ID</dt>
                                        <dd className="mt-1 break-all text-sm text-slate-600">
                                            {d.id}
                                        </dd>
                                    </div>
                                </dl>

                                <h3 className="mt-8 border-t border-slate-200 pt-8 text-lg font-semibold">
                                    Payment
                                </h3>

                                {dPayment ? (
                                    <dl className="mt-4 grid grid-cols-1 gap-x-6 gap-y-5 sm:grid-cols-2">
                                        <div>
                                            <dt className="text-sm text-slate-500">Amount</dt>
                                            <dd className="mt-1 font-semibold">
                                                {formatMoney(payAmount(dPayment), 2)}
                                            </dd>
                                        </div>

                                        <div>
                                            <dt className="text-sm text-slate-500">Status</dt>
                                            <dd className="mt-1">
                                                <Badge status={dPayment.status} tone={paymentTone} />
                                            </dd>
                                        </div>

                                        <div>
                                            <dt className="text-sm text-slate-500">Date</dt>
                                            <dd className="mt-1">
                                                {formatDate(payDate(dPayment))}
                                            </dd>
                                        </div>

                                        {payTransaction(dPayment) && (
                                            <div className="sm:col-span-2">
                                                <dt className="text-sm text-slate-500">
                                                    Transaction ID
                                                </dt>

                                                <dd className="mt-1 break-all text-sm text-slate-600">
                                                    {payTransaction(dPayment)}
                                                </dd>
                                            </div>
                                        )}
                                    </dl>
                                ) : (
                                    <p className="mt-4 text-slate-500">
                                        No payment found for this membership.
                                    </p>
                                )}
                            </>
                        )}
                    </div>
                </div>
            )}
        </div>
    );
}

export default AdminMembers;
