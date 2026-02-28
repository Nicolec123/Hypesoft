/**
 * API por domínio: products, categories, dashboard.
 * Re-exporta api e tipos de input para manter import único: import { api } from '@/services/api'
 */
import { products } from './products'
import { categories } from './categories'
import { dashboard } from './dashboard'

export const api = {
  products,
  categories,
  dashboard,
}

export type { CreateProductInput, UpdateProductInput } from './products'
export type { CreateCategoryInput, UpdateCategoryInput } from './categories'
