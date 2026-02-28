import { NavLink } from 'react-router-dom'
import { LayoutDashboard, Package, Tags } from 'lucide-react'
import { cn } from '@/lib/utils'

/** Itens do menu de navegação: Dashboard, Produtos, Categorias */
const navItems = [
  { to: '/dashboard', icon: LayoutDashboard, label: 'Dashboard' },
  { to: '/products', icon: Package, label: 'Produtos' },
  { to: '/categories', icon: Tags, label: 'Categorias' },
]

/**
 * Barra lateral de navegação fixa.
 * NavLink destaca a rota ativa. Logo "H" + título "Product Manager" no topo.
 */
export function Sidebar() {
  return (
    <aside className="fixed left-0 top-0 z-40 h-screen w-64 border-r border-border bg-card">
      <div className="flex h-16 items-center gap-2 border-b border-border px-6">
        <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-primary text-primary-foreground font-bold">
          H
        </div>
        <span className="font-semibold text-foreground">Product Manager</span>
      </div>
      <nav className="space-y-1 p-4">
        {navItems.map(({ to, icon: Icon, label }) => (
          <NavLink
            key={to}
            to={to}
            className={({ isActive }) =>
              cn(
                'flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors',
                isActive
                  ? 'bg-primary text-primary-foreground'
                  : 'text-muted-foreground hover:bg-muted hover:text-foreground'
              )
            }
          >
            <Icon className="h-5 w-5" />
            {label}
          </NavLink>
        ))}
      </nav>
    </aside>
  )
}
