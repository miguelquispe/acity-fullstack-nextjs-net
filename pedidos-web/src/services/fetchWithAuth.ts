// Servicio para fetch autenticado usando el token de localStorage
export async function fetchWithAuth(input: RequestInfo | URL, init: RequestInit = {}) {
  if (typeof window === 'undefined') throw new Error('fetchWithAuth solo puede usarse en el cliente');
  const token = localStorage.getItem('token');
  const headers = new Headers(init.headers || {});
  if (token) {
    headers.set('x-access-token', token);
  }
  return fetch(input, { ...init, headers });
}
