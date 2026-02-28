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
import { Select } from '@/components/ui/Select'

/** Schema Zod para validação do formulário de produto (espelha regras do backend) */
const schema = z.object({
  name: z.string().min(1, 'Nome é obrigatório').max(200),
  description: z.string().min(1, 'Descrição é obrigatória').max(2000),
  price: z.coerce.number().min(0, 'Preço deve ser >= 0'),
  categoryId: z.string().min(1, 'Categoria é obrigatória'),
  stockQuantity: z.coerce.number().min(0, 'Estoque deve ser >= 0'),
})

type FormData = z.infer<typeof schema>

/**
 * Formulário de criar/editar produto.
 * Fluxo: /products/new → criar | /products/:id/edit → carrega produto e edita.
 * React Hook Form + Zod valida no frontend. Submit chama create ou update mutation e redireciona para /products.
 */
export function ProductForm() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const isNew = !id || id === 'new'

  const { data: product, isLoading } = useQuery({
    queryKey: ['product', id],
    queryFn: () => api.products.get(id!),
    enabled: !isNew,
  })

  const { data: categories } = useQuery({
    queryKey: ['categories'],
    queryFn: () => api.categories.list(),
  })

  const form = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: {
      name: '',
      description: '',
      price: 0,
      categoryId: '',
      stockQuantity: 0,
    },
    values: product
      ? {
          name: product.name,
          description: product.description,
          price: product.price,
          categoryId: product.categoryId,
          stockQuantity: product.stockQuantity,
        }
      : undefined,
  })

  const createMutation = useMutation({
    mutationFn: (data: FormData) => api.products.create(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] })
      queryClient.invalidateQueries({ queryKey: ['dashboard'] })
      navigate('/products')
    },
  })

  const updateMutation = useMutation({
    mutationFn: (data: FormData) => api.products.update(id!, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] })
      queryClient.invalidateQueries({ queryKey: ['product', id] })
      queryClient.invalidateQueries({ queryKey: ['dashboard'] })
      navigate('/products')
    },
  })

  const onSubmit = (data: FormData) => {
    if (isNew) createMutation.mutate(data)
    else updateMutation.mutate(data)
  }

  if (!isNew && isLoading) return <div className="text-muted-foreground">Carregando...</div>

  return (
    <div className="mx-auto max-w-2xl space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight">
          {isNew ? 'Novo Produto' : 'Editar Produto'}
        </h1>
        <p className="text-muted-foreground">
          {isNew ? 'Preencha os dados do novo produto' : 'Atualize as informações do produto'}
        </p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Dados do Produto</CardTitle>
        </CardHeader>
        <CardContent>
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4">
            <div>
              <Label htmlFor="name">Nome</Label>
              <Input
                id="name"
                {...form.register('name')}
                className="mt-1"
                placeholder="Ex: Notebook Dell"
              />
              {form.formState.errors.name && (
                <p className="mt-1 text-sm text-destructive">{form.formState.errors.name.message}</p>
              )}
            </div>
            <div>
              <Label htmlFor="description">Descrição</Label>
              <textarea
                id="description"
                {...form.register('description')}
                rows={3}
                className="mt-1 flex w-full rounded-md border border-input bg-transparent px-3 py-2 text-sm placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                placeholder="Descreva o produto..."
              />
              {form.formState.errors.description && (
                <p className="mt-1 text-sm text-destructive">
                  {form.formState.errors.description.message}
                </p>
              )}
            </div>
            <div className="grid gap-4 sm:grid-cols-2">
              <div>
                <Label htmlFor="price">Preço (R$)</Label>
                <Input
                  id="price"
                  type="number"
                  step="0.01"
                  {...form.register('price')}
                  className="mt-1"
                />
                {form.formState.errors.price && (
                  <p className="mt-1 text-sm text-destructive">
                    {form.formState.errors.price.message}
                  </p>
                )}
              </div>
              <div>
                <Label htmlFor="stockQuantity">Quantidade em Estoque</Label>
                <Input
                  id="stockQuantity"
                  type="number"
                  {...form.register('stockQuantity')}
                  className="mt-1"
                />
                {form.formState.errors.stockQuantity && (
                  <p className="mt-1 text-sm text-destructive">
                    {form.formState.errors.stockQuantity.message}
                  </p>
                )}
              </div>
            </div>
            <div>
              <Label htmlFor="categoryId">Categoria</Label>
              <Select id="categoryId" {...form.register('categoryId')} className="mt-1">
                <option value="">Selecione uma categoria</option>
                {categories?.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.name}
                  </option>
                ))}
              </Select>
              {form.formState.errors.categoryId && (
                <p className="mt-1 text-sm text-destructive">
                  {form.formState.errors.categoryId.message}
                </p>
              )}
            </div>
            <div className="flex gap-2 pt-4">
              <Button type="submit" disabled={createMutation.isPending || updateMutation.isPending}>
                {isNew ? 'Criar' : 'Salvar'}
              </Button>
              <Button type="button" variant="outline" onClick={() => navigate('/products')}>
                Cancelar
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
