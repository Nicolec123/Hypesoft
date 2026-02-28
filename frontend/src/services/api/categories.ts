import { fetchApi, getApiBase } from './client'
import type { Category } from '@/types/categories'

export interface CreateCategoryInput {
  name: string
  description?: string
}

export interface UpdateCategoryInput extends CreateCategoryInput {}

export const categories = {
  list: () => fetchApi<Category[]>('/categories'),
  get: (id: string) => fetchApi<Category>(`/categories/${id}`),
  create: (data: CreateCategoryInput) =>
    fetchApi<Category>('/categories', { method: 'POST', body: JSON.stringify(data) }),
  update: (id: string, data: UpdateCategoryInput) =>
    fetchApi<Category>(`/categories/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  delete: (id: string) =>
    fetch(`${getApiBase()}/categories/${id}`, { method: 'DELETE' }).then((r) => {
      if (!r.ok) throw new Error('Erro ao excluir')
    }),
}
