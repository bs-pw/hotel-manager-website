import { useState } from "react";
import { useAuth } from "../../services/AuthContext";
import { useNavigate, Link } from "react-router-dom";
import { login } from "../../services/api";

export default function LoginPage() {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState<string | null>(null);
    const { setToken } = useAuth();
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        try {
            const data = await login(username, password);
            setToken(data.token);
            navigate("/");
        } catch (err) {
            setError("Invalid username or password");
        }
    };

    return (
        <form onSubmit={handleSubmit} style={{ maxWidth: 400, margin: "2rem auto" }}>
            <h2>Login</h2>
            <input
                type="text"
                value={username}
                onChange={e => setUsername(e.target.value)}
                placeholder="Username"
                className="form-control mb-2"
                required
            />
            <input
                type="password"
                value={password}
                onChange={e => setPassword(e.target.value)}
                placeholder="Password"
                className="form-control mb-2"
                required
            />
            <button type="button" className="btn btn-link mb-2">
                <Link to="/register">Don't have an account? Register</Link>
            </button>
            <button type="submit" className="btn btn-primary mt-2">Login</button>
            {error && <div className="text-danger mt-2">{error}</div>}
        </form>
    );
}