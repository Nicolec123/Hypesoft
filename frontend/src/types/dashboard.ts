import type { Product } from './products'

export interface Dashboard {
  totalProducts: number
  totalStockValue: number
  lowStockProducts: Product[]
  productsByCategory: { categoryId: string; categoryName: string; count: number }[]
}
