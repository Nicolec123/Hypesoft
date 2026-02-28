import { ReactNode } from 'react'

/**
 * Proteção básica de rotas.
 * Estrutura preparada para adicionar verificação de autenticação no futuro.
 */
export function ProtectedRoute({ children }: { children: ReactNode }) {
  return <>{children}</>
}
