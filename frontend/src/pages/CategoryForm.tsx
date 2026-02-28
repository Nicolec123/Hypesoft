import { useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '@/services/api'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import { Button } from '@/components/ui/Button'
import { Input } from '@/components/ui/Input'
import { Label } from '@/components/ui/Label'
import { Dialog, DialogContent } from '@/components/ui/Dialog'
import { ConfirmDialog } from '@/components/ConfirmDialog'

/** Schema Zod para validação do formulário de categoria */
const schema = z.object({
  name: z.string().min(1, 'Nome é obrigatório').max(100),
  description: z.string().max(500).optional().or(z.literal('')),
})

type FormData = z.infer<typeof schema>

type CategoryExistsError = Error & { code?: string; existingId?: string }

/**
 * Formulário de criar/editar categoria.
 * Fluxo: /categories/new → criar | /categories/:id/edit → carrega categoria e edita.
 * Se criar categoria com nome existente, API retorna 409 e exibe diálogo "Deseja substituir?".
 */
export function CategoryForm() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const isNew = !id || id === 'new'
  const [replaceDialog, setReplaceDialog] = useState<{ existingId: string; data: FormData } | null>(null)

  const { data: category, isLoading } = useQuery({
    queryKey: ['category', id],
    queryFn: () => api.categories.get(id!),
    enabled: !isNew,
  })

  const form = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: { name: '', description: '' },
    values: category ? { name: category.name, description: category.description || '' } : undefined,
  })

  const createMutation = useMutation({
    mutationFn: (data: FormData) =>
      api.categories.create({ name: data.name, description: data.description || undefined }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['categories'] })
      navigate('/categories')
    },
    onError: (err: CategoryExistsError) => {
      if (err?.existingId && form.getValues()) {
        setReplaceDialog({ existingId: err.existingId, data: form.getValues() })
      }
    },
  })

  const updateMutation = useMutation({
    mutationFn: ({ targetId, data }: { targetId: string; data: FormData }) =>
      api.categories.update(targetId, { name: data.name, description: data.description || undefined }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['categories'] })
      queryClient.invalidateQueries({ queryKey: ['category', id] })
      queryClient.invalidateQueries({ queryKey: ['products'] })
      queryClient.invalidateQueries({ queryKey: ['dashboard'] })
      setReplaceDialog(null)
      navigate('/categories')
    },
  })

  const onSubmit = (data: FormData) => {
    if (isNew) createMutation.mutate(data)
    else updateMutation.mutate({ targetId: id!, data })
  }

  const handleReplaceConfirm = () => {
    if (replaceDialog) {
      updateMutation.mutate({ targetId: replaceDialog.existingId, data: replaceDialog.data })
    }
  }

  if (!isNew && isLoading) return <div className="text-muted-foreground">Carregando...</div>

  return (
    <div className="mx-auto max-w-2xl space-y-6">
      {replaceDialog && (
        <Dialog open={!!replaceDialog} onOpenChange={(open) => !open && setReplaceDialog(null)}>
          <DialogContent title="Categoria já existe">
            <ConfirmDialog
              title="Substituir categoria?"
              message={`Já existe uma categoria com o nome "${replaceDialog.data.name}". Deseja substituir os dados da categoria existente?`}
              confirmLabel="Sim, substituir"
              onConfirm={handleReplaceConfirm}
            />
          </DialogContent>
        </Dialog>
      )}
      <div>
        <h1 className="text-2xl font-bold tracking-tight">
          {isNew ? 'Nova Categoria' : 'Editar Categoria'}
        </h1>
        <p className="text-muted-foreground">
          {isNew ? 'Preencha os dados da nova categoria' : 'Atualize as informações da categoria'}
        </p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Dados da Categoria</CardTitle>
        </CardHeader>
        <CardContent>
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4">
            <div>
              <Label htmlFor="name">Nome</Label>
              <Input
                id="name"
                {...form.register('name')}
                className="mt-1"
                placeholder="Ex: Eletrônicos"
              />
              {form.formState.errors.name && (
                <p className="mt-1 text-sm text-destructive">{form.formState.errors.name.message}</p>
              )}
            </div>
            <div>
              <Label htmlFor="description">Descrição (opcional)</Label>
              <textarea
                id="description"
                {...form.register('description')}
                rows={2}
                className="mt-1 flex w-full rounded-md border border-input bg-transparent px-3 py-2 text-sm placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                placeholder="Descreva a categoria..."
              />
              {form.formState.errors.description && (
                <p className="mt-1 text-sm text-destructive">
                  {form.formState.errors.description.message}
                </p>
              )}
            </div>
            <div className="flex gap-2 pt-4">
              <Button type="submit" disabled={createMutation.isPending || updateMutation.isPending}>
                {isNew ? 'Criar' : 'Salvar'}
              </Button>
              <Button type="button" variant="outline" onClick={() => navigate('/categories')}>
                Cancelar
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
