
const API_BASE = (import.meta as any)?.env?.VITE_API_BASE ?? '';

function buildUrl(u: string) {
  return u.startsWith('http') ? u : `${API_BASE}${u}`;
}

function authHeader(): Record<string, string> {
  const t = localStorage.getItem('sr_token');
  return t ? { Authorization: `Bearer ${t}` } : {};
}

async function http(url: string, init: RequestInit = {}) {

  const headers = new Headers({
    Accept: 'application/json',
    'Content-Type': 'application/json',
    ...authHeader(),
  });

  if (init.headers) {
    const extra = new Headers(init.headers as HeadersInit);
    extra.forEach((v, k) => headers.set(k, v));
  }

  const res = await fetch(buildUrl(url), {
    credentials: 'include',
    ...init,
    headers, 
  });

  if (res.status === 204) return null;

  const text = await res.text();
  const data = text ? (() => { try { return JSON.parse(text); } catch { return text; } })() : null;

  if (!res.ok) {

    const msg = typeof data === 'string' ? data : (data?.message || data?.title || text || 'Request failed');
    throw new Error(msg);
  }
  return data;
}

export const get  = (u: string) => http(u);
export const post = (u: string, body?: any) => http(u, { method: 'POST', body: body ? JSON.stringify(body) : undefined });
export const del  = (u: string) => http(u, { method: 'DELETE' });
