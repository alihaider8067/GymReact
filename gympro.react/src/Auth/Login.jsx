import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { login, getRole } from "../Services/GymProService"; 

function Login() {
    const navigate = useNavigate();

    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [showPassword, setShowPassword] = useState(false);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    async function handleSubmit(e) {
        e.preventDefault();
        setError("");

        if (!email.trim() || !password) {
            setError("Please enter your email and password.");
            return;
        }

        setLoading(true);
        try {
     
            await login({ email: email.trim(), password });
            await login({ email: email.trim(), password });
            navigate(getRole() === "Admin" ? "/admin" : "/", { replace: true });
        } catch (err) {
            setError(err.message || "Login failed. Please try again.");
        } finally {
            setLoading(false);
        }
    }

    return (
        <div className="grid min-h-screen bg-slate-50 md:grid-cols-2">
            {/* Left panel */}
            <div className="relative isolate hidden flex-col justify-between overflow-hidden bg-slate-900 p-12 text-white md:flex">
                {/* Background image: public/images/login-bg.jpg */}
                <img
                    src="/gym1.jpg"
                    alt=""
                    aria-hidden="true"
                    className="absolute inset-0 -z-20 h-full w-full object-cover"
                />
           
                <div className="absolute inset-0 -z-10 bg-slate-950/65" />

                <Link to="/" className="text-2xl font-bold tracking-tight">
                    GymPro
                </Link>

                <div>
                    <h1 className="max-w-md text-4xl font-bold leading-tight tracking-tight">
                        Welcome back. Your next session is waiting.
                    </h1>
                    <p className="mt-4 max-w-sm text-slate-200">
                        Log in to see your membership, payments and plans.
                    </p>
                </div>

                <p className="text-sm text-slate-300">
                    &copy; {new Date().getFullYear()} GymPro
                </p>
            </div>

            {/* Form panel */}
            <div className="flex items-center justify-center px-6 py-16">
                <div className="w-full max-w-md">
                    <Link
                        to="/"
                        className="mb-10 block text-2xl font-bold tracking-tight md:hidden"
                    >
                        GymPro
                    </Link>

                    <h2 className="text-3xl font-bold tracking-tight">Log in</h2>
                    <p className="mt-2 text-slate-600">
                        Don&rsquo;t have an account?{" "}
                        <Link
                            to="/register"
                            className="font-semibold text-teal-800 underline underline-offset-4 hover:text-teal-700"
                        >
                            Create one
                        </Link>
                    </p>

                    <form onSubmit={handleSubmit} noValidate className="mt-10 space-y-6">
                        {error && (
                            <div
                                role="alert"
                                className="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
                            >
                                {error}
                            </div>
                        )}

                        <div>
                            <label htmlFor="email" className="block text-sm font-medium">
                                Email
                            </label>
                            <input
                                id="email"
                                type="email"
                                autoComplete="email"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                placeholder="you@example.com"
                                className="mt-2 w-full rounded-md border border-slate-300 bg-white px-4 py-3 outline-none transition focus:border-teal-700 focus:ring-2 focus:ring-teal-700/30"
                            />
                        </div>

                        <div>
                            <label htmlFor="password" className="block text-sm font-medium">
                                Password
                            </label>
                            <div className="relative mt-2">
                                <input
                                    id="password"
                                    type={showPassword ? "text" : "password"}
                                    autoComplete="current-password"
                                    value={password}
                                    onChange={(e) => setPassword(e.target.value)}
                                    placeholder="Enter your password"
                                    className="w-full rounded-md border border-slate-300 bg-white px-4 py-3 pr-20 outline-none transition focus:border-teal-700 focus:ring-2 focus:ring-teal-700/30"
                                />
                                <button
                                    type="button"
                                    onClick={() => setShowPassword((v) => !v)}
                                    aria-label={showPassword ? "Hide password" : "Show password"}
                                    className="absolute inset-y-0 right-0 px-4 text-sm font-medium text-slate-600 hover:text-slate-900"
                                >
                                    {showPassword ? "Hide" : "Show"}
                                </button>
                            </div>
                        </div>

                        <button
                            type="submit"
                            disabled={loading}
                            className="w-full rounded-md bg-teal-800 px-5 py-3 font-semibold text-white transition hover:bg-teal-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-teal-800 disabled:cursor-not-allowed disabled:opacity-60"
                        >
                            {loading ? "Logging in..." : "Log in"}
                        </button>

                        <Link
                            to="/register"
                            className="block w-full rounded-md border border-teal-800 px-5 py-3 text-center font-semibold text-teal-800 transition hover:bg-teal-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-teal-800"
                        >
                            Register
                        </Link>
                    </form>
                </div>
            </div>
        </div>
    );
}

export default Login;