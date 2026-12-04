import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { register, getToken } from "../Services/GymProService"; 
const inputClass =
    "mt-2 w-full rounded-md border bg-white px-4 py-3 outline-none transition focus:border-teal-700 focus:ring-2 focus:ring-teal-700/30";

function Field({ id, label, error, children }) {
    return (
        <div>
            <label htmlFor={id} className="block text-sm font-medium">
                {label}
            </label>
            {children}
            {error && (
                <p id={`${id}-error`} className="mt-1 text-sm text-red-600">
                    {error}
                </p>
            )}
        </div>
    );
}

function Register() {
    const navigate = useNavigate();

    const [form, setForm] = useState({
        name: "",
        username: "",
        email: "",
        phone: "",
        password: "",
        confirmPassword: "",
    });
    const [showPassword, setShowPassword] = useState(false);
    const [errors, setErrors] = useState({});
    const [serverError, setServerError] = useState("");
    const [loading, setLoading] = useState(false);

    function handleChange(e) {
        const { name, value } = e.target;
        setForm((prev) => ({ ...prev, [name]: value }));
        if (errors[name]) setErrors((prev) => ({ ...prev, [name]: "" }));
    }

    function validate() {
        const e = {};
        if (!form.name.trim()) e.name = "Please enter your full name.";
        if (!form.username.trim()) e.username = "Please choose a username.";
        else if (form.username.trim().length < 3)
            e.username = "Username must be at least 3 characters.";

        if (!form.email.trim()) e.email = "Please enter your email.";
        else if (!/^\S+@\S+\.\S+$/.test(form.email.trim()))
            e.email = "Please enter a valid email address.";

        if (!form.phone.trim()) e.phone = "Please enter your phone number.";
        else if (!/^[+\d][\d\s-]{6,}$/.test(form.phone.trim()))
            e.phone = "Please enter a valid phone number.";

        if (!form.password) e.password = "Please enter a password.";
        else if (form.password.length < 6)
            e.password = "Password must be at least 6 characters.";

        if (!form.confirmPassword) e.confirmPassword = "Please confirm your password.";
        else if (form.confirmPassword !== form.password)
            e.confirmPassword = "Passwords do not match.";

        return e;
    }

    async function handleSubmit(ev) {
        ev.preventDefault();
        setServerError("");

        const validationErrors = validate();
        setErrors(validationErrors);
        if (Object.keys(validationErrors).length > 0) return;

        setLoading(true);
        try {
   
            await register({
                name: form.name.trim(),
                username: form.username.trim(),
                email: form.email.trim(),
                password: form.password,
                phone: form.phone.trim(),
            });

            navigate(getToken() ? "/" : "/login");
        } catch (err) {
            setServerError(err.message || "Registration failed. Please try again.");
        } finally {
            setLoading(false);
        }
    }

    const borderFor = (name) =>
        errors[name] ? "border-red-400" : "border-slate-300";

    return (
        <div className="flex min-h-screen items-center justify-center bg-slate-100 px-4 py-12">
            <div className="w-full max-w-md rounded-2xl bg-white p-8 shadow-xl sm:p-10">
                <Link to="/" className="text-2xl font-bold tracking-tight text-teal-800">
                    GymPro
                </Link>

                <h1 className="mt-8 text-3xl font-bold tracking-tight">
                    Create your account
                </h1>
                <p className="mt-2 text-slate-600">
                    Already have an account?{" "}
                    <Link
                        to="/login"
                        className="font-semibold text-teal-800 underline underline-offset-4 hover:text-teal-700"
                    >
                        Log in
                    </Link>
                </p>

                <form onSubmit={handleSubmit} noValidate className="mt-8 space-y-5">
                    {serverError && (
                        <div
                            role="alert"
                            className="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
                        >
                            {serverError}
                        </div>
                    )}

                    <Field id="name" label="Full name" error={errors.name}>
                        <input
                            id="name"
                            name="name"
                            type="text"
                            autoComplete="name"
                            value={form.name}
                            onChange={handleChange}
                            aria-invalid={!!errors.name}
                            aria-describedby={errors.name ? "name-error" : undefined}
                            placeholder="Ali Khan"
                            className={`${inputClass} ${borderFor("name")}`}
                        />
                    </Field>

                    <Field id="username" label="Username" error={errors.username}>
                        <input
                            id="username"
                            name="username"
                            type="text"
                            autoComplete="username"
                            value={form.username}
                            onChange={handleChange}
                            aria-invalid={!!errors.username}
                            aria-describedby={errors.username ? "username-error" : undefined}
                            placeholder="alikhan"
                            className={`${inputClass} ${borderFor("username")}`}
                        />
                    </Field>

                    <Field id="email" label="Email" error={errors.email}>
                        <input
                            id="email"
                            name="email"
                            type="email"
                            autoComplete="email"
                            value={form.email}
                            onChange={handleChange}
                            aria-invalid={!!errors.email}
                            aria-describedby={errors.email ? "email-error" : undefined}
                            placeholder="you@example.com"
                            className={`${inputClass} ${borderFor("email")}`}
                        />
                    </Field>

                    <Field id="phone" label="Phone" error={errors.phone}>
                        <input
                            id="phone"
                            name="phone"
                            type="tel"
                            autoComplete="tel"
                            value={form.phone}
                            onChange={handleChange}
                            aria-invalid={!!errors.phone}
                            aria-describedby={errors.phone ? "phone-error" : undefined}
                            placeholder="0300 1234567"
                            className={`${inputClass} ${borderFor("phone")}`}
                        />
                    </Field>

                    <Field id="password" label="Password" error={errors.password}>
                        <div className="relative">
                            <input
                                id="password"
                                name="password"
                                type={showPassword ? "text" : "password"}
                                autoComplete="new-password"
                                value={form.password}
                                onChange={handleChange}
                                aria-invalid={!!errors.password}
                                aria-describedby={errors.password ? "password-error" : undefined}
                                placeholder="At least 6 characters"
                                className={`${inputClass} pr-20 ${borderFor("password")}`}
                            />
                            <button
                                type="button"
                                onClick={() => setShowPassword((v) => !v)}
                                aria-label={showPassword ? "Hide passwords" : "Show passwords"}
                                className="absolute inset-y-0 right-0 mt-2 px-4 text-sm font-medium text-slate-600 hover:text-slate-900"
                            >
                                {showPassword ? "Hide" : "Show"}
                            </button>
                        </div>
                    </Field>

                    <Field
                        id="confirmPassword"
                        label="Confirm password"
                        error={errors.confirmPassword}
                    >
                        <input
                            id="confirmPassword"
                            name="confirmPassword"
                            type={showPassword ? "text" : "password"}
                            autoComplete="new-password"
                            value={form.confirmPassword}
                            onChange={handleChange}
                            aria-invalid={!!errors.confirmPassword}
                            aria-describedby={
                                errors.confirmPassword ? "confirmPassword-error" : undefined
                            }
                            placeholder="Re-enter your password"
                            className={`${inputClass} ${borderFor("confirmPassword")}`}
                        />
                    </Field>

                    <button
                        type="submit"
                        disabled={loading}
                        className="w-full rounded-md bg-teal-800 px-5 py-3 font-semibold text-white transition hover:bg-teal-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-teal-800 disabled:cursor-not-allowed disabled:opacity-60"
                    >
                        {loading ? "Creating account..." : "Create account"}
                    </button>
                </form>
            </div>
        </div>
    );
}

export default Register;