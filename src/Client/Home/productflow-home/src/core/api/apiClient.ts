const GATEWAY_URL = process.env.NEXT_PUBLIC_GATEWAY_URL;

export const apiFetch = async (endpoint: string, options: RequestInit = {}) => {
    const token = typeof window !== 'undefined' ? localStorage.getItem("token") : null;
    
    const headers = {
        "Content-Type": "application/json",
        ...options.headers,
        ...(token ? { "Authorization": `Bearer ${token}` } : {}),
    };

    const response = await fetch(`${GATEWAY_URL}${endpoint}`, { ...options, headers });
    return response;
};