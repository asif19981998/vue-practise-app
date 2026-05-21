const BASE_URL = import.meta.env.VITE_API_BASE_URL as string

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  })
  if (!res.ok) throw new Error(`API error ${res.status}: ${await res.text()}`)
  if (res.status === 204) return undefined as T
  return res.json()
}

export interface Category {
  id: number
  name: string
  createdAt: string
}

export interface Product {
  id: number
  name: string
  categoryId: number
  categoryName: string
  price: number
  quantity: number
  createdAt: string
}

export const categoryApi = {
  getAll: () =>
    request<Category[]>('/category'),
  create: (name: string) =>
    request<Category>('/category', { method: 'POST', body: JSON.stringify({ name }) }),
  update: (id: number, name: string) =>
    request<void>(`/category/${id}`, { method: 'PUT', body: JSON.stringify({ id, name }) }),
  remove: (id: number) =>
    request<void>(`/category/${id}`, { method: 'DELETE' }),
}

export const productApi = {
  getAll: () =>
    request<Product[]>('/product'),
  create: (data: { name: string; categoryId: number; price: number; quantity: number }) =>
    request<Product>('/product', { method: 'POST', body: JSON.stringify(data) }),
  update: (id: number, data: { name: string; categoryId: number; price: number }) =>
    request<void>(`/product/${id}`, { method: 'PUT', body: JSON.stringify({ id, ...data }) }),
  remove: (id: number) =>
    request<void>(`/product/${id}`, { method: 'DELETE' }),
}
