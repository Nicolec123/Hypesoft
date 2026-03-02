import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { api } from '@/services/api'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { Card, CardContent, CardHeader } from '@/components/ui/Card'
import { Button } from '@/components/ui/Button'
import { FilterDropdown } from '@/components/FilterDropdown'
import { formatCurrency } from '@/lib/utils'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { Dialog, DialogTrigger, DialogContent } from '@/components/ui/Dialog'
import { ConfirmDialog } from '@/components/ConfirmDialog'

/**
 * Página de listagem de produtos.
 * Fluxo: useQuery(products, page, search, categoryId) → api.products.list() → tabela com paginação.
 * Busca por nome e filtro por categoria. Excluir abre ConfirmDialog e invalida cache após sucesso.
 */
export function Products() {
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [categoryId, setCategoryId] = useState('')
  const [searchInput, setSearchInput] = useState('')

  const queryClient = useQueryClient()

  const { data: categories } = useQuery({
    queryKey: ['categories'],
    queryFn: () => api.categories.list(),
  })

  const { data, isLoading } = useQuery({
    queryKey: ['products', page, search, categoryId],
    queryFn: () =>
      api.products.list({ page, pageSize: 10, search: search || undefined, categoryId: categoryId || undefined }),
  })

  const deleteMutation = useMutation({
    mutationFn: (id: string) => api.products.delete(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['products'] }),
  })

  const handleSearch = () => setSearch(searchInput)

  const handleCategoryChange = (id: string) => {
    setCategoryId(id)
    setPage(1)
    setSearch('')
    setSearchInput('')
  }

  const hasProducts = data && data.items.length > 0

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold tracking-tight">Produtos</h1>
          <p className="text-muted-foreground">Gerencie seu catálogo de produtos</p>
        </div>
        {hasProducts && (
          <Link to="/products/new">
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Novo Produto
            </Button>
          </Link>
        )}
      </div>

      <Card>
        <CardHeader>
          <div className="flex flex-wrap items-center gap-3">
            <FilterDropdown
              searchInput={searchInput}
              onSearchInputChange={setSearchInput}
              onSearch={handleSearch}
              categoryId={categoryId}
              onCategoryChange={handleCategoryChange}
              categories={categories}
            />
          </div>
        </CardHeader>
        <CardContent>
          {isLoading ? (
            <p className="text-muted-foreground">Carregando...</p>
          ) : (
            <>
              <div className="overflow-x-auto">
                <table className="w-full">
                  <thead>
                    <tr className="border-b border-border">
                      <th className="pb-3 text-left text-sm font-medium">Nome</th>
                      <th className="pb-3 text-left text-sm font-medium">Categoria</th>
                      <th className="pb-3 text-left text-sm font-medium">Preço</th>
                      <th className="pb-3 text-left text-sm font-medium">Estoque</th>
                      <th className="pb-3 text-right text-sm font-medium">Ações</th>
                    </tr>
                  </thead>
                  <tbody>
                    {hasProducts ? data?.items.map((p) => (
                      <tr key={p.id} className="border-b border-border last:border-0">
                        <td className="py-3 font-medium">{p.name}</td>
                        <td className="py-3 text-muted-foreground">{p.categoryName}</td>
                        <td className="py-3">{formatCurrency(p.price)}</td>
                        <td className="py-3">
                          <span
                            className={
                              p.stockQuantity < 10
                                ? 'font-medium text-destructive'
                                : ''
                            }
                          >
                            {p.stockQuantity}
                          </span>
                        </td>
                        <td className="py-3 text-right">
                          <div className="flex justify-end gap-2">
                            <Link to={`/products/${p.id}/edit`}>
                              <Button variant="ghost" size="sm">
                                <Pencil className="h-4 w-4" />
                              </Button>
                            </Link>
                            <Dialog>
                              <DialogTrigger asChild>
                                <Button variant="ghost" size="sm">
                                  <Trash2 className="h-4 w-4 text-destructive" />
                                </Button>
                              </DialogTrigger>
                              <DialogContent title="Excluir produto">
                                <ConfirmDialog
                                  title="Excluir produto"
                                  message={`Tem certeza que deseja excluir "${p.name}"?`}
                                  confirmLabel="Excluir"
                                  onConfirm={() => deleteMutation.mutate(p.id)}
                                />
                              </DialogContent>
                            </Dialog>
                          </div>
                        </td>
                      </tr>
                    )) : null}
                  </tbody>
                </table>
              </div>
              {hasProducts && data && data.totalPages > 1 && (
                <div className="mt-4 flex items-center justify-between">
                  <p className="text-sm text-muted-foreground">
                    Página {data.page} de {data.totalPages} ({data.totalCount} produtos)
                  </p>
                  <div className="flex gap-2">
                    <Button
                      variant="outline"
                      size="sm"
                      disabled={page <= 1}
                      onClick={() => setPage((p) => p - 1)}
                    >
                      Anterior
                    </Button>
                    <Button
                      variant="outline"
                      size="sm"
                      disabled={page >= data.totalPages}
                      onClick={() => setPage((p) => p + 1)}
                    >
                      Próxima
                    </Button>
                  </div>
                </div>
              )}
            </>
          )}
        </CardContent>
      </Card>

      {!isLoading && !hasProducts && (
        <div className="flex flex-col items-center gap-4">
          <p className="text-muted-foreground">Nenhum produto cadastrado ainda.</p>
          <Link to="/products/new">
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Adicionar Produtos
            </Button>
          </Link>
        </div>
      )}
    </div>
  )
}
