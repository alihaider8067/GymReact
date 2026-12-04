
export default function Footer() {
    return (
        <footer className="bg-white border-t border-gray-200 py-4 text-center text-sm text-gray-500">
            <div className="max-w-6xl mx-auto px-4">
                © {new Date().getFullYear()} GymPro. All rights reserved.
            </div>
        </footer>
    );
}
