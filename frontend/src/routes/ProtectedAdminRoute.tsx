import { useAuth } from "../services/AuthContext";
import { Navigate } from "react-router-dom";
import { isAdmin } from "../services/jwtUtils";

export default function ProtectedAdminRoute({ children }: { children: JSX.Element }) {
    const { token } = useAuth();
    if (!token || !isAdmin(token)) {
        return <Navigate to="/" replace />;
    }
    return children;
}