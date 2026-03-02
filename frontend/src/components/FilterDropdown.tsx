import { useState, useRef, useEffect } from 'react'
import {
  Root as DropdownMenuRoot,
  Trigger as DropdownMenuTrigger,
  Portal as DropdownMenuPortal,
  Content as DropdownMenuContent,
  Separator as DropdownMenuSeparator,
  Item as DropdownMenuItem,
} from '@radix-ui/react-dropdown-menu'
import { Input } from '@/components/ui/Input'
import { Button } from '@/components/ui/Button'
import { Search, ChevronDown } from 'lucide-react'
import { cn } from '@/lib/utils'

export interface CategoryOption {
  id: string
  name: string
}

interface FilterDropdownProps {
  searchInput: string
  onSearchInputChange: (value: string) => void
  onSearch: () => void
  categoryId: string
  onCategoryChange: (categoryId: string) => void
  categories: CategoryOption[] | undefined
}

/**
 * Dropdown que ao abrir mostra: input de busca + botão de pesquisa, depois lista de categorias.
 */
export function FilterDropdown({
  searchInput,
  onSearchInputChange,
  onSearch,
  categoryId,
  onCategoryChange,
  categories = [],
}: FilterDropdownProps) {
  const [open, setOpen] = useState(false)
  const inputRef = useRef<HTMLInputElement>(null)
  const closedByCategoryRef = useRef(false)

  useEffect(() => {
    if (open) {
      setTimeout(() => inputRef.current?.focus(), 0)
    }
  }, [open])

  const handleSearchClick = () => {
    onSearch()
    setOpen(false)
  }

  const handleCategorySelect = (id: string) => {
    onCategoryChange(id)
    closedByCategoryRef.current = true
    setOpen(false)
  }

  const label =
    categoryId && categories?.length
      ? categories.find((c) => c.id === categoryId)?.name ?? 'Todas as categorias'
      : 'Todas as categorias'

  return (
    <DropdownMenuRoot
      open={open}
      onOpenChange={(nextOpen) => {
        if (!nextOpen) {
          if (!closedByCategoryRef.current) onSearch()
          closedByCategoryRef.current = false
        }
        setOpen(nextOpen)
      }}
    >
      <DropdownMenuTrigger asChild>
        <button
          type="button"
          className={cn(
            'flex h-9 min-w-[180px] items-center justify-between gap-2 rounded-md border border-input bg-transparent px-3 py-1 text-left text-sm shadow-sm transition-colors',
            'hover:bg-accent focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring'
          )}
        >
          <span className="truncate text-muted-foreground">Filtros: {label}</span>
          <ChevronDown className="h-4 w-4 shrink-0 opacity-50" />
        </button>
      </DropdownMenuTrigger>
      <DropdownMenuPortal>
        <DropdownMenuContent
          className="min-w-[280px] rounded-md border border-border bg-card p-2 shadow-lg"
          sideOffset={4}
          onCloseAutoFocus={(e) => e.preventDefault()}
        >
          <div
            className="flex gap-2 pb-2"
            onPointerDown={(e) => e.stopPropagation()}
          >
            <Input
              ref={inputRef}
              placeholder="Buscar por nome..."
              value={searchInput}
              onChange={(e) => onSearchInputChange(e.target.value)}
              onKeyDown={(e) => {
                if (e.key === 'Enter') {
                  e.preventDefault()
                  handleSearchClick()
                }
              }}
              className="min-w-0 flex-1"
            />
            <Button type="button" variant="outline" onClick={handleSearchClick} className="shrink-0">
              <Search className="h-4 w-4" />
            </Button>
          </div>
          <DropdownMenuSeparator className="my-2 bg-border" />
          <DropdownMenuItem
            className="cursor-pointer rounded-sm px-2 py-1.5 text-sm outline-none hover:bg-accent focus:bg-accent"
            onSelect={() => handleCategorySelect('')}
          >
            Todas as categorias
          </DropdownMenuItem>
          {categories?.map((c) => (
            <DropdownMenuItem
              key={c.id}
              className="cursor-pointer rounded-sm px-2 py-1.5 text-sm outline-none hover:bg-accent focus:bg-accent"
              onSelect={() => handleCategorySelect(c.id)}
            >
              {c.name}
            </DropdownMenuItem>
          ))}
        </DropdownMenuContent>
      </DropdownMenuPortal>
    </DropdownMenuRoot>
  )
}

