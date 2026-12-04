
import { Link } from "react-router-dom";

function PaymentSuccess() {
    return (
        <div className="flex min-h-screen items-center justify-center bg-slate-100 px-4">
            <div className="w-full max-w-md rounded-2xl bg-white p-10 text-center shadow-xl">

                <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-green-100">
                    <span className="text-4xl text-green-600">✓</span>
                </div>

                <h1 className="mt-6 text-3xl font-bold text-slate-900">
                    Payment Successful!
                </h1>

                <p className="mt-4 text-slate-600">
                    Thank you for your purchase. Your payment has been submitted
                    successfully. Your membership will be activated after payment
                    confirmation.
                </p>

                <Link
                    to="/memberships"
                    className="mt-8 inline-block rounded-lg bg-teal-800 px-6 py-3 font-semibold text-white transition hover:bg-teal-700"
                >
                    View My Membership
                </Link>

                <div className="mt-4">
                    <Link
                        to="/"
                        className="text-sm text-slate-500 hover:text-teal-800"
                    >
                        Back to Home
                    </Link>
                </div>
            </div>
        </div>
    );
}

export default PaymentSuccess;
