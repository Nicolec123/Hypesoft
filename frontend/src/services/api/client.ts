/// <reference types="vite/client" />
/**
 * Cliente HTTP base. Usado pelos módulos de domínio (products, categories, dashboard).
 */
const API_BASE = import.meta.env.VITE_API_URL || '/api'

export function getApiBase(): string {
  return API_BASE
}

export async function fetchApi<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers,
    },
  })
  if (!res.ok) {
    const err = await res.json().catch(() => ({}))
    const error = new Error(err.message || err.errors || `Erro ${res.status}`) as Error & {
      code?: string
      existingId?: string
    }
    if (res.status === 409 && err.code === 'CategoryExists') {
      error.code = err.code
      error.existingId = err.existingId
    }
    throw error
  }
  return res.json()
}
