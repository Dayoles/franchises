export interface Franchise { id: number; name: string }
export interface Branch { id: number; franchiseId: number; name: string }
export interface Product { id: number; branchId: number; name: string; stock: number }
interface Problem { title?: string; errors?: Record<string, string[]> }

const BASE = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080';

async function request<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  const res = await fetch(`${BASE}/api${path}`, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  }).catch(() => { throw new Error('Cannot reach the API.'); });
  if (!res.ok) {
    const problem: Problem = await res.json().catch(() => ({}));
    throw new Error(Object.values(problem.errors ?? {}).flat().join(' ') || problem.title || 'Request failed.');
  }
  return (res.status === 204 ? undefined : await res.json()) as T;
}

export const api = {
  franchises: () => request<Franchise[]>('/franchises'),
  createFranchise: (name: string) => request<Franchise>('/franchises', 'POST', { name }),
  deleteFranchise: (id: number) => request<void>(`/franchises/${id}`, 'DELETE'),
  branches: (id: number) => request<Branch[]>(`/franchises/${id}/branches`),
  createBranch: (id: number, name: string) => request<Branch>(`/franchises/${id}/branches`, 'POST', { name }),
  products: (id: number) => request<Product[]>(`/branches/${id}/products`),
  createProduct: (id: number, name: string, stock: number) => request<Product>(`/branches/${id}/products`, 'POST', { name, stock }),
  updateStock: (id: number, stock: number) => request<Product>(`/products/${id}/stock`, 'PATCH', { stock }),
};
