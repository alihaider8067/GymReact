import { Navigate } from "react-router-dom";
import { getToken, getRole } from "../Services/GymProService";

function AdminRoute({ children }) {
    if (!getToken()) return <Navigate to="/login" replace />;
    if (getRole() !== "Admin") return <Navigate to="/" replace />;
    return children;
}

export default AdminRoute;