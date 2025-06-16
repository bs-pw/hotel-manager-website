export function parseJwt(token: string): any | null {
    try {
        const base64Url = token.split('.')[1];
        const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(
            atob(base64)
                .split('')
                .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
                .join('')
        );
        return JSON.parse(jsonPayload);
    } catch {
        return null;
    }
}

export function isAdmin(token: string | null): boolean {
    if (!token) return false;
    const payload = parseJwt(token);
    return payload?.["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] === "admin";
}

export function isClient(token: string | null): boolean {
    if (!token) return false;
    const payload = parseJwt(token);
    return payload?.["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] === "client";
}

export function isEmployee(token: string | null): boolean {
    if (!token) return false;
    const payload = parseJwt(token);
    return payload?.["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] === "employee" || payload?.["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] === "admin";
}

export function getAppUserId(token: string | null): string | null {
    if (!token) return null;
    const payload = parseJwt(token);
    return payload?.["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || null;
}

export function isTokenExpired(token: string | null): boolean {
    if (!token) return true;
    const payload = parseJwt(token);
    if (!payload?.exp) return true;
    const now = Math.floor(Date.now() / 1000);
    return payload.exp < now;
}