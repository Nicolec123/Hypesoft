import { Outlet } from 'react-router-dom'
import { Sidebar } from './Sidebar'

/**
 * Layout principal: Sidebar fixa à esquerda + área de conteúdo (Outlet) à direita.
 * Usado como wrapper das rotas protegidas. Outlet renderiza a página filha (Dashboard, Products, etc).
 */
export function Layout() {
  return (
    <div className="flex min-h-screen bg-background">
      <Sidebar />
      <main className="ml-64 flex-1 overflow-auto p-6 lg:p-8">
        <Outlet />
      </main>
    </div>
  )
}
