
import { useEffect, useState } from "react";
import { getPlans, checkout } from "../Services/GymProService";

function Landing() {
    const [plans, setPlans] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [checkoutLoading, setCheckoutLoading] = useState(null);

    const handleSubscribe = async (planId) => {
        try {
            setCheckoutLoading(planId);

            const response = await checkout({
                planId: planId
            });

            if (response?.checkoutUrl) {
                window.location.href = response.checkoutUrl;
            } else {
                throw new Error("Checkout URL not received from server.");
            }
        } catch (error) {
            alert(error.message || "Checkout failed.");
            setCheckoutLoading(null);
        }
    };

    useEffect(() => {
        let cancelled = false;

        getPlans()
            .then((data) => {
                if (!cancelled) {
                    setPlans(Array.isArray(data) ? data : []);
                }
            })
            .catch((err) => {
                if (!cancelled) setError(err.message);
            })
            .finally(() => {
                if (!cancelled) setLoading(false);
            });

        return () => {
            cancelled = true;
        };
    }, []);

    function durationLabel(days) {
        if (days === 30) return "month";
        if (days === 90) return "3 months";
        if (days === 180) return "6 months";
        if (days === 365) return "year";
        return `${days} days`;
    }

    function formatPrice(price) {
        return new Intl.NumberFormat("en-US", {
            style: "currency",
            currency: "PKR",
            maximumFractionDigits: 0,
        }).format(price);
    }

    return (
        <div className="bg-slate-50 text-slate-900">
            {/* Hero */}
            <section className="relative isolate flex min-h-screen items-center overflow-hidden bg-slate-900">
                <video
                    className="absolute inset-0 -z-20 h-full w-full object-cover motion-reduce:hidden"
                    src="/video.mp4"
                    autoPlay
                    muted
                    loop
                    playsInline
                    aria-hidden="true"
                />

                <div className="absolute inset-0 -z-10 bg-slate-950/60" />

                <div className="mx-auto w-full max-w-6xl px-6 py-24">
                    <h1 className="max-w-3xl text-5xl font-bold leading-tight tracking-tight text-white sm:text-6xl lg:text-7xl">
                        Build something people want to come back to
                    </h1>

                    <p className="mt-6 max-w-xl text-lg leading-relaxed text-slate-200">
                        Launch your idea in days, not months. Simple tools, clear pricing,
                        and support when you need it.
                    </p>

                    <div className="mt-10 flex flex-wrap gap-4">
                        <a
                            href="#plans"
                            className="rounded-md bg-amber-400 px-7 py-3 font-semibold text-slate-900 transition hover:bg-amber-300"
                        >
                            See plans
                        </a>

                        <a
                            href="#about"
                            className="rounded-md border border-white/50 px-7 py-3 font-semibold text-white transition hover:bg-white/10"
                        >
                            About us
                        </a>
                    </div>
                </div>
            </section>

            {/* Plans */}
            <section id="plans" className="mx-auto max-w-6xl px-6 py-24">
                <h2 className="text-3xl font-bold tracking-tight sm:text-4xl">
                    Pick a plan that fits
                </h2>

                <p className="mt-3 max-w-xl text-slate-600">
                    Choose a membership and start training today.
                </p>

                {loading && (
                    <p className="mt-14 text-slate-500">Loading plans...</p>
                )}

                {error && (
                    <p role="alert" className="mt-14 text-red-600">
                        {error}
                    </p>
                )}

                {!loading && !error && plans.length === 0 && (
                    <p className="mt-14 text-slate-500">
                        No plans available right now.
                    </p>
                )}

                <div className="mt-14 grid items-stretch gap-6 md:grid-cols-3">
                    {plans.map((plan, index) => {
                        const featured = plans.length >= 3 && index === 1;
                        const isProcessing = checkoutLoading === plan.id;

                        return (
                            <div
                                key={plan.id}
                                className={
                                    featured
                                        ? "flex flex-col rounded-2xl bg-teal-800 p-8 text-white shadow-xl md:-my-4 md:py-12"
                                        : "flex flex-col rounded-2xl border border-slate-300 bg-white p-8"
                                }
                            >
                                <h3 className="text-xl font-semibold">
                                    {plan.name}
                                </h3>

                                <p className="mt-6 flex items-baseline gap-1">
                                    <span className="text-5xl font-bold">
                                        {formatPrice(plan.price)}
                                    </span>

                                    <span className={featured ? "text-teal-100" : "text-slate-500"}>
                                        /{durationLabel(plan.durationDays)}
                                    </span>
                                </p>

                                <p className={featured ? "mt-4 text-teal-100" : "mt-4 text-slate-500"}>
                                    {plan.durationDays} days access
                                </p>

                                <button
                                    type="button"
                                    disabled={checkoutLoading !== null}
                                    onClick={() => handleSubscribe(plan.id)}
                                    className={
                                        featured
                                            ? "mt-auto rounded-md bg-amber-400 px-5 py-3 font-semibold text-slate-900 transition hover:bg-amber-300 disabled:cursor-not-allowed disabled:opacity-50"
                                            : "mt-auto rounded-md border border-slate-900 px-5 py-3 font-semibold transition hover:bg-slate-900 hover:text-white disabled:cursor-not-allowed disabled:opacity-50"
                                    }
                                >
                                    {isProcessing
                                        ? "Redirecting to Stripe..."
                                        : `Choose ${plan.name}`}
                                </button>
                            </div>
                        );
                    })}
                </div>
            </section>

            {/* About */}
            <section id="about" className="bg-white">
                <div className="mx-auto grid max-w-6xl items-center gap-12 px-6 py-24 md:grid-cols-2">
                    <div>
                        <h2 className="text-3xl font-bold tracking-tight sm:text-4xl">
                            We are a small team that likes simple things
                        </h2>

                        <p className="mt-6 leading-relaxed text-slate-600">
                            We started in 2020 after getting tired of tools that were hard to
                            learn and harder to leave. So we built one that does the basics
                            well and stays out of your way.
                        </p>

                        <p className="mt-4 leading-relaxed text-slate-600">
                            Today, thousands of people use our product every week. We still
                            read every message that comes into support, and we still ship
                            improvements every two weeks.
                        </p>

                        <a
                            href="#plans"
                            className="mt-8 inline-block rounded-md bg-teal-800 px-6 py-3 font-semibold text-white transition hover:bg-teal-700"
                        >
                            Get started
                        </a>
                    </div>

                    <dl className="grid grid-cols-2 gap-6">
                        <div className="rounded-2xl bg-slate-100 p-6">
                            <dt className="text-slate-500">Active users</dt>
                            <dd className="mt-1 text-4xl font-bold">12,000+</dd>
                        </div>

                        <div className="rounded-2xl bg-slate-100 p-6">
                            <dt className="text-slate-500">Countries</dt>
                            <dd className="mt-1 text-4xl font-bold">40</dd>
                        </div>

                        <div className="rounded-2xl bg-slate-100 p-6">
                            <dt className="text-slate-500">Team members</dt>
                            <dd className="mt-1 text-4xl font-bold">14</dd>
                        </div>

                        <div className="rounded-2xl bg-slate-100 p-6">
                            <dt className="text-slate-500">Avg. reply time</dt>
                            <dd className="mt-1 text-4xl font-bold">2 hrs</dd>
                        </div>
                    </dl>
                </div>
            </section>
        </div>
    );
}

export default Landing;
