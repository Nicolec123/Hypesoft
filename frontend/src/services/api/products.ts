import { fetchApi, getApiBase } from './client'
import type { PagedResult } from '@/types/common'
import type { Product } from '@/types/products'

export interface CreateProductInput {
  name: string
  description: string
  price: number
  categoryId: string
  stockQuantity: number
}

export interface UpdateProductInput extends CreateProductInput {}

export const products = {
  list: (params?: { page?: number; pageSize?: number; search?: string; categoryId?: string }) => {
    const searchParams = new URLSearchParams()
    if (params?.page) searchParams.set('page', String(params.page))
    if (params?.pageSize) searchParams.set('pageSize', String(params.pageSize))
    if (params?.search) searchParams.set('search', params.search)
    if (params?.categoryId) searchParams.set('categoryId', params.categoryId)
    const qs = searchParams.toString()
    return fetchApi<PagedResult<Product>>(`/products${qs ? `?${qs}` : ''}`)
  },
  get: (id: string) => fetchApi<Product>(`/products/${id}`),
  create: (data: CreateProductInput) =>
    fetchApi<Product>('/products', { method: 'POST', body: JSON.stringify(data) }),
  update: (id: string, data: UpdateProductInput) =>
    fetchApi<Product>(`/products/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  updateStock: (id: string, quantity: number) =>
    fetchApi<Product>(`/products/${id}/stock`, {
      method: 'PATCH',
      body: JSON.stringify({ quantity }),
    }),
  delete: (id: string) =>
    fetch(`${getApiBase()}/products/${id}`, { method: 'DELETE' }).then((r) => {
      if (!r.ok) throw new Error('Erro ao excluir')
    }),
}
