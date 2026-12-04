
import { Link, useNavigate } from "react-router-dom";
import { getToken, clearSession } from "../services/GymProService.jsx";

export default function Navbar() {
    const navigate = useNavigate();
    const isLoggedIn = Boolean(getToken());

    function handleLogout() {
        clearSession();
        navigate("/login", { replace: true });
    }

    return (
        <header className="bg-white border-b border-gray-200 sticky top-0 z-10">
            <div className="max-w-6xl mx-auto px-4 h-16 flex items-center justify-between">

                <Link to="/" className="text-xl font-bold tracking-tight">
                    GymPro
                </Link>

                <nav className="flex items-center gap-6 text-sm font-medium">
                    <Link to="/plans" className="hover:text-blue-600">
                        Plans
                    </Link>

                    <Link to="/memberships" className="hover:text-blue-600">
                        Memberships
                    </Link>

                    <Link to="/payments" className="hover:text-blue-600">
                        Payments
                    </Link>

                    {isLoggedIn ? (
                        <button
                            onClick={handleLogout}
                            className="px-3 py-1.5 rounded bg-red-600 text-white hover:bg-red-700"
                        >
                            Logout
                        </button>
                    ) : (
                        <Link
                            to="/login"
                            className="px-3 py-1.5 rounded bg-blue-600 text-white hover:bg-blue-700"
                        >
                            Login
                        </Link>
                    )}
                </nav>
            </div>
        </header>
    );
}
