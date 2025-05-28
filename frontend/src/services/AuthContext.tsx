import React, { createContext, useContext, useState, ReactNode } from "react";

interface AuthContextType {
    token: string | null;
    setToken: (token: string | null) => void;
    logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [token, setToken] = useState<string | null>(() => localStorage.getItem("token") || null);

    const handleSetToken = (newToken: string | null) => {
        setToken(newToken);
        if (newToken) localStorage.setItem("token", newToken);
        else localStorage.removeItem("token");
    };

    const logout = () => handleSetToken(null);

    return (
        <AuthContext.Provider value={{ token, setToken: handleSetToken, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error("useAuth must be used within AuthProvider");
    return ctx;
}