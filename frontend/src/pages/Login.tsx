import { useState } from "react";
import { useAuth } from "../services/AuthContext";
import { useNavigate } from "react-router-dom";

export default function Login() {
    const [jwt, setJwt] = useState("");
    const { setToken } = useAuth();
    const navigate = useNavigate();

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        setToken(jwt);
        navigate("/");
    };

    return (
        <form onSubmit={handleSubmit} style={{ maxWidth: 400, margin: "2rem auto" }}>
            <h2>Login (Paste JWT)</h2>
            <textarea
                value={jwt}
                onChange={e => setJwt(e.target.value)}
                rows={5}
                style={{ width: "100%" }}
                placeholder="Paste JWT token here"
            />
            <button type="submit" className="btn btn-primary mt-2">Login</button>
        </form>
    );
}