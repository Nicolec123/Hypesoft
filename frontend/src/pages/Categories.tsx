import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { api } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import { Button } from '@/components/ui/Button'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { Dialog, DialogTrigger, DialogContent } from '@/components/ui/Dialog'
import { ConfirmDialog } from '@/components/ConfirmDialog'

/**
 * Página de listagem de categorias.
 * Fluxo: useQuery chama api.categories.list() → exibe tabela com nome, descrição e ações (editar/excluir).
 * Excluir abre ConfirmDialog e invalida cache de categories, products e dashboard.
 */
export function Categories() {
  const queryClient = useQueryClient()

  const { data, isLoading } = useQuery({
    queryKey: ['categories'],
    queryFn: () => api.categories.list(),
  })

  const deleteMutation = useMutation({
    mutationFn: (id: string) => api.categories.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['categories'] })
      queryClient.invalidateQueries({ queryKey: ['products'] })
      queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
  })

  const hasCategories = data && data.length > 0

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold tracking-tight">Categorias</h1>
          <p className="text-muted-foreground">Gerencie as categorias de produtos</p>
        </div>
        {hasCategories && (
          <Link to="/categories/new">
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Nova Categoria
            </Button>
          </Link>
        )}
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Lista de Categorias</CardTitle>
        </CardHeader>
        <CardContent>
          {isLoading ? (
            <p className="text-muted-foreground">Carregando...</p>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead>
                  <tr className="border-b border-border">
                    <th className="pb-3 text-left text-sm font-medium">Nome</th>
                    <th className="pb-3 text-left text-sm font-medium">Descrição</th>
                    <th className="pb-3 text-right text-sm font-medium">Ações</th>
                  </tr>
                </thead>
                <tbody>
                  {hasCategories ? data?.map((c) => (
                    <tr key={c.id} className="border-b border-border last:border-0">
                      <td className="py-3 font-medium">{c.name}</td>
                      <td className="py-3 text-muted-foreground">{c.description || '-'}</td>
                      <td className="py-3 text-right">
                        <div className="flex justify-end gap-2">
                          <Link to={`/categories/${c.id}/edit`}>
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
                            <DialogContent title="Excluir categoria">
                              <ConfirmDialog
                                title="Excluir categoria"
                                message={`Tem certeza que deseja excluir "${c.name}"? Produtos vinculados podem ficar sem categoria.`}
                                confirmLabel="Excluir"
                                onConfirm={() => deleteMutation.mutate(c.id)}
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
          )}
        </CardContent>
      </Card>

      {!isLoading && !hasCategories && (
        <div className="flex flex-col items-center gap-4">
          <p className="text-muted-foreground">Nenhuma categoria cadastrada ainda.</p>
          <Link to="/categories/new">
            <Button>
              <Plus className="mr-2 h-4 w-4" />
              Adicionar Categorias
            </Button>
          </Link>
        </div>
      )}
    </div>
  )
}
