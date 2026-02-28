import { fetchApi } from './client'
import type { Dashboard } from '@/types/dashboard'

export const dashboard = () => fetchApi<Dashboard>('/dashboard')
