import { useEffect, useRef, useState } from "react";
import {
    getPlans,
    createPlan,
    updatePlan,
    deletePlan,
} from "../Services/GymProService.jsx";

const emptyForm = { name: "", price: "", durationDays: "" };

const inputClass =
    "mt-2 w-full rounded-md border bg-white px-4 py-3 outline-none transition focus:border-teal-700 focus:ring-2 focus:ring-teal-700/30";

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
        currency: "USD", 
        maximumFractionDigits: 0,
    }).format(price);
}

function AdminPlans() {
    const [plans, setPlans] = useState([]);
    const [loading, setLoading] = useState(true);
    const [loadError, setLoadError] = useState("");

    const [showForm, setShowForm] = useState(false);
    const [editingId, setEditingId] = useState(null); // null = create mode
    const [form, setForm] = useState(emptyForm);
    const [errors, setErrors] = useState({});
    const [serverError, setServerError] = useState("");
    const [notice, setNotice] = useState("");
    const [saving, setSaving] = useState(false);

    const [confirmDeleteId, setConfirmDeleteId] = useState(null);
    const [deletingId, setDeletingId] = useState(null);
    const [deleteError, setDeleteError] = useState({ id: null, message: "" });

    const formRef = useRef(null);

    async function loadPlans() {
        try {
            const data = await getPlans();
            setPlans(Array.isArray(data) ? data : []);
            setLoadError("");
        } catch (err) {
            setLoadError(err.message);
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        let isMounted = true;

        const fetchPlans = async () => {
            try {
                const response = await getPlans();

                if (isMounted) {
                    setPlans(Array.isArray(response) ? response : []);
                    setLoadError("");
                }
            } catch (error) {
                if (isMounted) {
                    setLoadError(error.message || "Failed to load plans");
                }
            } finally {
                if (isMounted) {
                    setLoading(false);
                }
            }
        };

        fetchPlans();

        return () => {
            isMounted = false;
        };
    }, []);


    useEffect(() => {
        if (showForm) {
            formRef.current?.scrollIntoView({ behavior: "smooth", block: "start" });
        }
    }, [showForm, editingId]);

    function resetMessages() {
        setServerError("");
        setErrors({});
        setNotice("");
        setDeleteError({ id: null, message: "" });
    }

    function openCreate() {
        resetMessages();
        setEditingId(null);
        setForm(emptyForm);
        setConfirmDeleteId(null);
        setShowForm(true);
    }

    function openEdit(plan) {
        resetMessages();
        setEditingId(plan.id);
        setForm({
            name: plan.name ?? "",
            price: String(plan.price ?? ""),
            durationDays: String(plan.durationDays ?? ""),
        });
        setConfirmDeleteId(null);
        setShowForm(true);
    }

    function closeForm() {
        resetMessages();
        setShowForm(false);
        setEditingId(null);
        setForm(emptyForm);
    }

    function handleChange(e) {
        const { name, value } = e.target;
        setForm((prev) => ({ ...prev, [name]: value }));
        if (errors[name]) setErrors((prev) => ({ ...prev, [name]: "" }));
    }

    function validate() {
        const e = {};
        if (!form.name.trim()) e.name = "Please enter a plan name.";

        const price = Number(form.price);
        if (form.price === "") e.price = "Please enter a price.";
        else if (Number.isNaN(price) || price <= 0)
            e.price = "Price must be greater than 0.";

        const days = Number(form.durationDays);
        if (form.durationDays === "") e.durationDays = "Please enter the duration.";
        else if (!Number.isInteger(days) || days <= 0)
            e.durationDays = "Duration must be a whole number of days.";

        return e;
    }

    async function handleSubmit(ev) {
        ev.preventDefault();
        setServerError("");
        setNotice("");

        const validationErrors = validate();
        setErrors(validationErrors);
        if (Object.keys(validationErrors).length > 0) return;

        const body = {
            name: form.name.trim(),
            price: Number(form.price),
            durationDays: Number(form.durationDays),
        };

        setSaving(true);
        try {
            if (editingId) {
                await updatePlan(editingId, { id: editingId, ...body });
            } else {
                await createPlan(body);
            }

            await loadPlans();
            setNotice(editingId ? "Plan updated." : "Plan created.");
            setShowForm(false);
            setEditingId(null);
            setForm(emptyForm);
        } catch (err) {
            setServerError(
                err.message ||
                (editingId ? "Could not update the plan." : "Could not create the plan.")
            );
        } finally {
            setSaving(false);
        }
    }

    async function handleDelete(id) {
        setDeleteError({ id: null, message: "" });
        setNotice("");
        setDeletingId(id);

        try {
            await deletePlan(id);
            setPlans((prev) => prev.filter((p) => p.id !== id));
            setConfirmDeleteId(null);
            if (editingId === id) closeForm();
            setNotice("Plan deleted.");
        } catch (err) {
            setDeleteError({
                id,
                message:
                    err.message ||
                    "Could not delete this plan. It may still have memberships.",
            });
        } finally {
            setDeletingId(null);
        }
    }

    const borderFor = (name) =>
        errors[name] ? "border-red-400" : "border-slate-300";

    return (
        <div>
            {/* Header */}
            <div className="flex flex-wrap items-center justify-between gap-4">
                <div>
                    <h1 className="text-3xl font-bold tracking-tight">Plans</h1>
                    <p className="mt-1 text-slate-600">
                        Create, edit and delete your membership plans.
                    </p>
                </div>

                <button
                    type="button"
                    onClick={showForm ? closeForm : openCreate}
                    className="rounded-md bg-teal-800 px-5 py-3 font-semibold text-white transition hover:bg-teal-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-teal-800"
                >
                    {showForm ? "Cancel" : "Create plan"}
                </button>
            </div>

            {notice && (
                <p
                    role="status"
                    className="mt-6 rounded-md border border-teal-200 bg-teal-50 px-4 py-3 text-sm text-teal-800"
                >
                    {notice}
                </p>
            )}

            {/* Create / Edit form */}
            {showForm && (
                <form
                    ref={formRef}
                    onSubmit={handleSubmit}
                    noValidate
                    className="mt-6 scroll-mt-6 rounded-2xl border border-slate-200 bg-slate-50 p-6"
                >
                    <h2 className="text-xl font-semibold">
                        {editingId ? "Edit plan" : "New plan"}
                    </h2>

                    {serverError && (
                        <div
                            role="alert"
                            className="mt-4 rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
                        >
                            {serverError}
                        </div>
                    )}

                    <div className="mt-4 grid gap-5 md:grid-cols-3">
                        <div>
                            <label htmlFor="name" className="block text-sm font-medium">
                                Plan name
                            </label>
                            <input
                                id="name"
                                name="name"
                                type="text"
                                value={form.name}
                                onChange={handleChange}
                                placeholder="Monthly"
                                aria-invalid={!!errors.name}
                                aria-describedby={errors.name ? "name-error" : undefined}
                                className={`${inputClass} ${borderFor("name")}`}
                            />
                            {errors.name && (
                                <p id="name-error" className="mt-1 text-sm text-red-600">
                                    {errors.name}
                                </p>
                            )}
                        </div>

                        <div>
                            <label htmlFor="price" className="block text-sm font-medium">
                                Price
                            </label>
                            <input
                                id="price"
                                name="price"
                                type="number"
                                min="0"
                                step="0.01"
                                value={form.price}
                                onChange={handleChange}
                                placeholder="19"
                                aria-invalid={!!errors.price}
                                aria-describedby={errors.price ? "price-error" : undefined}
                                className={`${inputClass} ${borderFor("price")}`}
                            />
                            {errors.price && (
                                <p id="price-error" className="mt-1 text-sm text-red-600">
                                    {errors.price}
                                </p>
                            )}
                        </div>

                        <div>
                            <label
                                htmlFor="durationDays"
                                className="block text-sm font-medium"
                            >
                                Duration (days)
                            </label>
                            <input
                                id="durationDays"
                                name="durationDays"
                                type="number"
                                min="1"
                                step="1"
                                value={form.durationDays}
                                onChange={handleChange}
                                placeholder="30"
                                aria-invalid={!!errors.durationDays}
                                aria-describedby={
                                    errors.durationDays ? "durationDays-error" : undefined
                                }
                                className={`${inputClass} ${borderFor("durationDays")}`}
                            />
                            {errors.durationDays && (
                                <p
                                    id="durationDays-error"
                                    className="mt-1 text-sm text-red-600"
                                >
                                    {errors.durationDays}
                                </p>
                            )}
                        </div>
                    </div>

                    <div className="mt-6 flex flex-wrap gap-3">
                        <button
                            type="submit"
                            disabled={saving}
                            className="rounded-md bg-teal-800 px-6 py-3 font-semibold text-white transition hover:bg-teal-700 disabled:cursor-not-allowed disabled:opacity-60"
                        >
                            {saving
                                ? "Saving..."
                                : editingId
                                    ? "Save changes"
                                    : "Save plan"}
                        </button>
                        <button
                            type="button"
                            onClick={closeForm}
                            className="rounded-md border border-slate-300 px-6 py-3 font-semibold text-slate-700 transition hover:bg-white"
                        >
                            Cancel
                        </button>
                    </div>
                </form>
            )}

            {/* Plan cards */}
            {loading && <p className="mt-10 text-slate-500">Loading plans...</p>}

            {loadError && (
                <p role="alert" className="mt-10 text-red-600">
                    {loadError}
                </p>
            )}

            {!loading && !loadError && plans.length === 0 && (
                <p className="mt-10 text-slate-500">
                    No plans yet. Create your first plan.
                </p>
            )}

            <div className="mt-10 grid gap-6 sm:grid-cols-2 xl:grid-cols-3">
                {plans.map((plan) => {
                    const isEditing = editingId === plan.id;
                    const isConfirming = confirmDeleteId === plan.id;
                    const isDeleting = deletingId === plan.id;

                    return (
                        <div
                            key={plan.id}
                            className={
                                isEditing
                                    ? "flex flex-col rounded-2xl border border-teal-700 bg-white p-6 ring-2 ring-teal-700/30"
                                    : "flex flex-col rounded-2xl border border-slate-300 bg-white p-6"
                            }
                        >
                            <h3 className="text-xl font-semibold">{plan.name}</h3>

                            <p className="mt-5 flex items-baseline gap-1">
                                <span className="text-4xl font-bold">
                                    {formatPrice(plan.price)}
                                </span>
                                <span className="text-slate-500">
                                    /{durationLabel(plan.durationDays)}
                                </span>
                            </p>

                            <p className="mt-4 flex-1 text-slate-500">
                                {plan.durationDays} days access
                            </p>

                            {deleteError.id === plan.id && (
                                <p role="alert" className="mt-4 text-sm text-red-600">
                                    {deleteError.message}
                                </p>
                            )}

                            {isConfirming ? (
                                <div className="mt-6 rounded-md bg-red-50 p-4">
                                    <p className="text-sm font-medium text-red-800">
                                        Delete &ldquo;{plan.name}&rdquo;? This cannot be undone.
                                    </p>
                                    <div className="mt-3 flex gap-3">
                                        <button
                                            type="button"
                                            onClick={() => handleDelete(plan.id)}
                                            disabled={isDeleting}
                                            className="rounded-md bg-red-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-red-700 disabled:cursor-not-allowed disabled:opacity-60"
                                        >
                                            {isDeleting ? "Deleting..." : "Yes, delete"}
                                        </button>
                                        <button
                                            type="button"
                                            onClick={() => setConfirmDeleteId(null)}
                                            disabled={isDeleting}
                                            className="rounded-md border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 transition hover:bg-slate-50"
                                        >
                                            Keep plan
                                        </button>
                                    </div>
                                </div>
                            ) : (
                                <div className="mt-6 flex gap-3">
                                    <button
                                        type="button"
                                        onClick={() => openEdit(plan)}
                                        className="flex-1 rounded-md border border-slate-900 px-4 py-2 font-semibold transition hover:bg-slate-900 hover:text-white"
                                    >
                                        Edit
                                    </button>
                                    <button
                                        type="button"
                                        onClick={() => {
                                            setDeleteError({ id: null, message: "" });
                                            setConfirmDeleteId(plan.id);
                                        }}
                                        className="flex-1 rounded-md border border-red-300 px-5 py-2 font-semibold text-red-700 transition hover:bg-red-50"
                                    >
                                        Delete
                                    </button>
                                </div>
                            )}
                        </div>
                    );
                })}
            </div>
        </div>
    );
}

export default AdminPlans;