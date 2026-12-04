import { useEffect } from "react";
import {
    BrowserRouter,
    Routes,
    Route,
    useNavigate
} from "react-router-dom";

import Layout from "./Components/Layout.jsx";
import AdminRoute from "./Auth/AdminRoute.jsx";
import { setUnauthorizedHandler } from "./Services/GymProService.jsx";
import Landing from "./LandingPage/Landing.jsx";
import Login from "./Auth/Login.jsx";
import Register from "./Auth/Register.jsx";
import AdminDashboard from "./Admin/AdminDashboard.jsx";
import PaymentSuccess from "./PaymentSuccess";
import PaymentCancel from "./PaymentCancel";


function AppRoutes() {
    const navigate = useNavigate();

    useEffect(() => {
        setUnauthorizedHandler(() => {
            navigate("/login", { replace: true });
        });
    }, [navigate]);

    return (
        <Routes>

            <Route element={<Layout />}>
                <Route path="/" element={<Landing />} />
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
          
                <Route path="/payment/success" element={<PaymentSuccess />} />
                <Route path="/payment/cancel" element={<PaymentCancel />} />
               
            </Route>

         
            <Route
                path="/admin"
                element={
                    <AdminRoute>
                        <AdminDashboard />
                    </AdminRoute>
                }
            />
        </Routes>
    );
}

export default function App() {
    return (
        <BrowserRouter>
            <AppRoutes />
        </BrowserRouter>
    );
}