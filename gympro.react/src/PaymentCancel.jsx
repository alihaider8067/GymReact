import { Link } from "react-router-dom";

function PaymentCancel() {
    return (
        <div className="flex min-h-screen items-center justify-center bg-slate-100 px-4">
            <div className="w-full max-w-md rounded-2xl bg-white p-10 text-center shadow-xl">

                <div className="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-red-100">
                    <span className="text-4xl text-red-600">✕</span>
                </div>

                <h1 className="mt-6 text-3xl font-bold text-slate-900">
                    Payment Cancelled
                </h1>

                <p className="mt-4 text-slate-600">
                    Your payment was cancelled and no money was taken from your
                    account. You can choose a plan again whenever you are ready.
                </p>

                <Link
                    to="/"
                    className="mt-8 inline-block rounded-lg bg-teal-800 px-6 py-3 font-semibold text-white transition hover:bg-teal-700"
                >
                    Choose a Plan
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

export default PaymentCancel;