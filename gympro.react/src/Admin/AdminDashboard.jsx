
/* eslint-disable no-unused-vars */
import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";

import { clearSession, getPayments } from "../Services/GymProService.jsx";
import AdminPlans from "../Admin/AdminPlans.jsx";
import AdminMembers from "../Admin/AdminMembers.jsx";
import AdminTablePage from "../Admin/AdminTablePage.jsx";
import { createHubConnection } from "../Services/SignalR";

const menu = [
    { key: "plans", label: "Plans" },
    { key: "members", label: "Members" },
];

function AdminDashboard() {
    const navigate = useNavigate();

    const [active, setActive] = useState("plans");
    const [membersRefreshKey, setMembersRefreshKey] = useState(0);



    function handleLogout() {
        clearSession();
        navigate("/login", { replace: true });
    }

    return (
        <div className="min-h-screen bg-slate-100 p-4 md:flex md:gap-6 md:p-6">

            {/* Left sidebar card */}
            <aside className="mb-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm md:sticky md:top-6 md:mb-0 md:flex md:h-[calc(100vh-3rem)] md:w-64 md:shrink-0 md:flex-col">

                <div>
                    <p className="text-2xl font-bold tracking-tight text-teal-800">
                        GymPro
                    </p>

                    <p className="mt-1 text-sm text-slate-500">
                        Admin panel
                    </p>
                </div>

                <nav
                    aria-label="Admin menu"
                    className="mt-6 flex gap-2 overflow-x-auto md:flex-col md:overflow-visible"
                >
                    {menu.map((item) => (
                        <button
                            key={item.key}
                            type="button"
                            onClick={() => setActive(item.key)}
                            aria-current={active === item.key ? "page" : undefined}
                            className={
                                active === item.key
                                    ? "whitespace-nowrap rounded-md bg-teal-800 px-4 py-3 text-left font-semibold text-white"
                                    : "whitespace-nowrap rounded-md px-4 py-3 text-left font-medium text-slate-700 transition hover:bg-slate-100"
                            }
                        >
                            {item.label}
                        </button>
                    ))}
                </nav>

                <button
                    type="button"
                    onClick={handleLogout}
                    className="mt-6 rounded-md border border-slate-300 px-4 py-3 font-medium text-slate-700 transition hover:bg-slate-100 md:mt-auto"
                >
                    Log out
                </button>

            </aside>

            {/* Content */}
            <main className="min-w-0 flex-1 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm md:p-8">

                {active === "plans" && <AdminPlans />}

                {active === "members" && (
                    <AdminMembers key={membersRefreshKey} />
                )}

                {/* Payments */}
                {/* {active === "payments" && (
                    <AdminTablePage
                        key="payments"
                        title="Payment detail"
                        fetcher={getPayments}
                        emptyText="No payments found yet."
                    />
                )} */}

            </main>
        </div>
    );
}

export default AdminDashboard;
