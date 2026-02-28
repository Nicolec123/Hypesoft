# Documentação do Sistema - Fluxo e Implementação

Este documento descreve o fluxo da aplicação, decisões técnicas e principais implementações.

---

## Abordagem do Projeto

**Prioridade: organização e clareza, não complexidade.**

- Separação simples entre escrita e leitura para melhorar organização.
- Dashboard implementado de forma simples, priorizando clareza.
- Um único ValidationBehavior + tratamento simples de exceção — nada de pipeline complexo.
- O que **não** foi incluído (de propósito): autenticação (Keycloak/JWT), logs estruturados complexos, observabilidade customizada, configuração enterprise.

---

## Índice

1. [Visão Geral do Sistema](#1-visão-geral-do-sistema)
2. [Fluxo de Dados](#2-fluxo-de-dados)
3. [Backend - O que foi feito](#3-backend---o-que-foi-feito)
4. [Frontend - O que foi feito](#4-frontend---o-que-foi-feito)
5. [Fluxo por Funcionalidade](#5-fluxo-por-funcionalidade)
6. [Estrutura de Arquivos](#6-estrutura-de-arquivos)

---

## 1. Visão Geral do Sistema

O sistema é uma aplicação de **gestão de produtos** com:

- **Frontend**: React rodando no navegador (porta 3000)
- **Backend**: API .NET rodando no servidor (porta 5000)
- **Banco de dados**: MongoDB (porta 27017)

```
[Usuário] → [Frontend React] → [API .NET] → [MongoDB]
                ↑                    ↓
                ←── JSON (HTTP) ────←
```

---

## 2. Fluxo de Dados

### 2.1 Fluxo de uma requisição (ex: listar produtos)

```
1. Usuário acessa a página de Produtos
2. Frontend chama api.products.list()
3. Fetch HTTP GET → http://localhost:5000/api/products?page=1&pageSize=10
4. API recebe a requisição no ProductsController
5. Controller envia GetProductsQuery para o MediatR
6. MediatR encontra o GetProductsHandler
7. Handler chama ProductRepository.GetAllAsync()
8. Repository consulta o MongoDB
9. MongoDB retorna os documentos
10. Handler monta o PagedResultDto e retorna
11. Controller devolve JSON para o Frontend
12. React Query armazena em cache e renderiza a tabela
```

### 2.2 Fluxo de uma criação (ex: novo produto)

```
1. Usuário preenche o formulário e clica em "Criar"
2. React Hook Form valida com Zod (frontend)
3. Frontend chama api.products.create(dados)
4. Fetch HTTP POST → http://localhost:5000/api/products
5. API recebe no ProductsController.Create()
6. Controller envia CreateProductCommand para o MediatR
7. ValidationBehavior executa CreateProductValidator (FluentValidation)
8. Se válido, CreateProductHandler é executado
9. Handler verifica se a categoria existe
10. Handler chama ProductRepository.CreateAsync()
11. Repository insere no MongoDB
12. Handler retorna ProductDto
13. Controller devolve 201 Created com o produto
14. Frontend invalida cache e redireciona para lista
```

---

## 3. Backend - O que foi feito

### 3.1 Camadas (Clean Architecture)

| Camada | Pasta | Responsabilidade |
|--------|-------|------------------|
| **Domain** | `Hypesoft.Domain` | Entidades (Product, Category) e interfaces dos repositórios. Não depende de nada externo. |
| **Application** | `Hypesoft.Application` | Regras de negócio: Commands, Queries, Handlers, DTOs e Validators. Depende só do Domain. |
| **Infrastructure** | `Hypesoft.Infrastructure` | Implementação concreta: repositórios MongoDB. Depende de Domain e Application. |
| **API** | `Hypesoft.API` | Controllers, Program.cs. Ponto de entrada HTTP. |

### 3.2 Entidades

**Product**
- `Id` (string)
- `Name`, `Description`, `Price`
- `CategoryId` (referência à categoria)
- `StockQuantity` (quantidade em estoque)
- `CreatedAt`, `UpdatedAt`

**Category**
- `Id` (string)
- `Name`, `Description`
- `CreatedAt`

### 3.3 Commands (ações que alteram dados)

Separação simples: Commands para "o que altera", Queries para "o que consulta". Facilita manutenção.

| Command | Handler | O que faz |
|---------|---------|-----------|
| `CreateProductCommand` | CreateProductHandler | Cria produto no banco |
| `UpdateProductCommand` | UpdateProductHandler | Atualiza produto existente |
| `DeleteProductCommand` | DeleteProductHandler | Remove produto |
| `UpdateStockCommand` | UpdateStockHandler | Altera só a quantidade em estoque |
| `CreateCategoryCommand` | CreateCategoryHandler | Cria categoria. Se nome já existir, lança `CategoryExistsException` (409) com `existingId` para o frontend exibir diálogo "Deseja substituir?" |
| `UpdateCategoryCommand` | UpdateCategoryHandler | Atualiza categoria |
| `DeleteCategoryCommand` | DeleteCategoryHandler | Remove categoria |

### 3.4 Queries (ações que só leem dados)

| Query | Handler | O que faz |
|-------|---------|-----------|
| `GetProductQuery` | GetProductHandler | Busca produto por ID |
| `GetProductsQuery` | GetProductsHandler | Lista produtos com paginação, busca e filtro por categoria |
| `GetCategoryQuery` | GetCategoryHandler | Busca categoria por ID |
| `GetCategoriesQuery` | GetCategoriesHandler | Lista todas as categorias |
| `GetDashboardQuery` | GetDashboardHandler | Retorna dados do dashboard (totais, estoque baixo, gráfico). Implementado de forma simples. |

### 3.5 Validators (FluentValidation)

Um único `ValidationBehavior` no MediatR + `ValidationExceptionFilter` para tratamento simples de exceção. `CategoryExistsExceptionFilter` captura `CategoryExistsException` (409 Conflict) quando se tenta criar categoria com nome duplicado. Nada de pipeline complexo.

| Validator | Valida |
|-----------|--------|
| CreateProductValidator | Nome obrigatório, descrição, preço ≥ 0, categoria, estoque ≥ 0 |
| UpdateProductValidator | Mesmo que Create + ID obrigatório |
| UpdateStockValidator | ProductId e Quantity ≥ 0 |
| CreateCategoryValidator | Nome obrigatório, descrição opcional |
| UpdateCategoryValidator | Mesmo que Create + ID obrigatório |

### 3.6 Repositórios (MongoDB)

**ProductRepository**
- `GetByIdAsync` — busca por ID
- `GetAllAsync` — lista com paginação, busca por nome e filtro por categoria
- `CountAsync` — total de registros
- `CreateAsync` — insere
- `UpdateAsync` — atualiza
- `DeleteAsync` — remove
- `GetLowStockAsync` — produtos com estoque baixo (menor que 10)
- `GetProductsByCategoryAsync` — agregação simples por categoria
- `GetDashboardTotalsAsync` — totais (count + valor do estoque) em uma única agregação no banco (não carrega todos os produtos)
- `EnsureIndexesAsync` — cria índices (CategoryId, StockQuantity, Name) para performance

**CategoryRepository**
- `GetByIdAsync`, `GetByNameAsync`, `GetAllAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- `GetByNameAsync` — busca por nome (usado para verificar duplicatas ao criar)
- `EnsureUniqueNameIndexAsync` — índice único case-insensitive no nome

### 3.7 Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/products` | Lista produtos (paginação, busca, filtro) |
| GET | `/api/products/{id}` | Busca produto por ID |
| POST | `/api/products` | Cria produto |
| PUT | `/api/products/{id}` | Atualiza produto |
| PATCH | `/api/products/{id}/stock` | Atualiza estoque |
| DELETE | `/api/products/{id}` | Exclui produto |
| GET | `/api/categories` | Lista categorias |
| GET | `/api/categories/{id}` | Busca categoria por ID |
| POST | `/api/categories` | Cria categoria |
| PUT | `/api/categories/{id}` | Atualiza categoria |
| DELETE | `/api/categories/{id}` | Exclui categoria |
| GET | `/api/dashboard` | Dados do dashboard |
| GET | `/api/health` | Health check |

### 3.8 Inicialização (Program.cs)

- **Seed**: Se não houver categorias, cria 3 padrão (Eletrônicos, Vestuário, Alimentos)
- **Índices**: `EnsureCategoryUniqueIndex` (índice único case-insensitive no nome) e `EnsureProductIndexes` (CategoryId, StockQuantity, Name)

---

## 4. Frontend - O que foi feito

### 4.1 Organização de pastas

```
src/
├── components/     # Componentes reutilizáveis
│   ├── ui/         # Button, Input, Card, Select, Label, Dialog
│   ├── layout/     # Layout, Sidebar
│   ├── ConfirmDialog.tsx
│   └── FilterDropdown.tsx
├── pages/          # Páginas (uma por rota)
├── services/api/   # API por domínio
│   ├── client.ts   # fetchApi, getApiBase, tratamento de 409 CategoryExists
│   ├── products.ts
│   ├── categories.ts
│   ├── dashboard.ts
│   └── index.ts    # Re-exporta api e tipos
├── types/          # common.ts, products.ts, categories.ts, dashboard.ts, index.ts
├── lib/            # Utils (cn, formatCurrency)
└── App.tsx         # Rotas
```

### 4.2 Páginas

| Página | Rota | O que faz |
|--------|------|-----------|
| Dashboard | `/dashboard` | Cards de métricas, gráfico por categoria, lista de produtos com estoque baixo |
| Products | `/products` | Tabela de produtos, busca, filtro por categoria, paginação, botões editar/excluir |
| ProductForm | `/products/new` e `/products/:id/edit` | Formulário para criar ou editar produto |
| Categories | `/categories` | Tabela de categorias, editar/excluir |
| CategoryForm | `/categories/new` e `/categories/:id/edit` | Formulário para criar ou editar categoria |

### 4.3 Serviço de API (`services/api/`)

API modularizada por domínio. O `client.ts` trata 409 CategoryExists (code, existingId) para o frontend exibir diálogo "Deseja substituir?".

- `api.products.list(params?)` — GET /api/products (page, pageSize, search, categoryId)
- `api.products.get(id)` — GET /api/products/{id}
- `api.products.create(data)` — POST /api/products
- `api.products.update(id, data)` — PUT /api/products/{id}
- `api.products.updateStock(id, quantity)` — PATCH /api/products/{id}/stock
- `api.products.delete(id)` — DELETE /api/products/{id}
- `api.categories.list()` — GET /api/categories
- `api.categories.get(id)` — GET /api/categories/{id}
- `api.categories.create(data)` — POST /api/categories
- `api.categories.update(id, data)` — PUT /api/categories/{id}
- `api.categories.delete(id)` — DELETE /api/categories/{id}
- `api.dashboard()` — GET /api/dashboard

### 4.4 Validação (Zod + React Hook Form)

- Formulário de produto: nome, descrição, preço, categoria, estoque
- Formulário de categoria: nome, descrição opcional
- Validação em tempo real e mensagens de erro

### 4.5 Proteção de rotas

- `ProtectedRoute` envolve o layout principal
- Hoje: sempre permite acesso (para desenvolvimento)
- Preparado para integração com Keycloak para checar autenticação

### 4.6 Categoria com nome duplicado (409)

- Ao criar categoria com nome já existente, API retorna 409 Conflict com `code: "CategoryExists"` e `existingId`
- `CategoryForm` exibe diálogo "Deseja substituir?" e, se confirmado, chama PUT para atualizar a categoria existente

---

## 5. Fluxo por Funcionalidade

### 5.1 Cadastrar produto

```
1. Usuário clica em "Novo Produto"
2. Navega para /products/new
3. ProductForm carrega categorias (select)
4. Usuário preenche nome, descrição, preço, categoria, estoque
5. Ao enviar, Zod valida
6. Se válido → api.products.create()
7. POST /api/products
8. Backend valida com FluentValidation
9. CreateProductHandler cria no MongoDB
10. Retorna 201 Created
11. Frontend invalida cache e redireciona para /products
```

### 5.2 Listar produtos com busca e filtro

```
1. Usuário acessa /products
2. Products carrega categorias (select de filtro)
3. products.list() com page, search, categoryId
4. GET /api/products?page=1&pageSize=10&search=...
5. GetProductsHandler busca no MongoDB
6. Retorna { items, totalCount, page, pageSize, totalPages }
7. Tabela renderiza com paginação
```

### 5.3 Dashboard

Usa agregação no banco para totais (não carrega todos os produtos). Carrega categorias uma vez para evitar N+1.

```
1. Usuário acessa /dashboard
2. api.dashboard()
3. GET /api/dashboard
4. GetDashboardHandler:
   - GetDashboardTotalsAsync() — agregação única para totalProducts e totalStockValue
   - GetLowStockAsync(10) — produtos com estoque < 10
   - GetProductsByCategoryAsync() — agregação por categoria
   - Carrega categorias para enriquecer DTOs com nomes (evita N+1)
5. Retorna { totalProducts, totalStockValue, lowStockProducts, productsByCategory }
6. Frontend exibe cards e gráfico (Recharts)
```

### 5.4 Excluir produto

```
1. Usuário clica no ícone de lixeira
2. Abre modal de confirmação (ConfirmDialog)
3. Usuário confirma
4. api.products.delete(id)
5. DELETE /api/products/{id}
6. DeleteProductHandler remove do MongoDB
7. Frontend invalida cache e a tabela atualiza
```

### 5.5 Cadastrar categoria com nome duplicado

```
1. Usuário preenche formulário e clica em "Criar"
2. POST /api/categories
3. CreateCategoryHandler verifica GetByNameAsync(name)
4. Se nome existir → lança CategoryExistsException
5. CategoryExistsExceptionFilter retorna 409 { code, message, existingId }
6. Frontend (client.ts) captura 409 e propaga code, existingId
7. CategoryForm exibe diálogo "Deseja substituir?"
8. Se confirmado → PUT /api/categories/{existingId} com os dados
```

---

## 6. Estrutura de Arquivos

### Backend

```
backend/
├── Hypesoft.Domain/
│   ├── Entities/Product.cs, Category.cs
│   └── Repositories/IProductRepository.cs, ICategoryRepository.cs
├── Hypesoft.Application/
│   ├── Commands/Products/, Categories/
│   ├── Queries/Products/, Categories/, Dashboard/
│   ├── Handlers/Products/, Categories/, Dashboard/
│   ├── DTOs/
│   ├── Exceptions/CategoryExistsException.cs
│   ├── Validators/
│   └── Behaviors/ValidationBehavior.cs
├── Hypesoft.Infrastructure/
│   ├── Data/MongoDbContext.cs, MongoDbSettings.cs
│   ├── Extensions/ServiceCollectionExtensions.cs
│   └── Repositories/ProductRepository.cs, CategoryRepository.cs
├── Hypesoft.API/
│   ├── Controllers/ProductsController, CategoriesController, DashboardController, HealthController
│   ├── Filters/ValidationExceptionFilter.cs, CategoryExistsExceptionFilter.cs
│   └── Program.cs (seed, índices na inicialização)
└── Hypesoft.ProductManagement.sln
```

### Frontend

```
frontend/
├── src/
│   ├── components/ui/          # Button, Input, Card, Select, Label, Dialog
│   ├── components/layout/     # Layout, Sidebar
│   ├── components/ConfirmDialog.tsx, FilterDropdown.tsx
│   ├── components/ProtectedRoute.tsx
│   ├── pages/                 # Dashboard, Products, ProductForm, Categories, CategoryForm
│   ├── services/api/          # client, products, categories, dashboard, index
│   ├── types/                 # common, products, categories, dashboard, index
│   ├── lib/utils.ts
│   ├── App.tsx
│   ├── main.tsx
│   └── index.css
├── package.json
├── vite.config.ts
├── tailwind.config.js
└── Dockerfile
```

### Raiz

```
├── docker-compose.yml    # MongoDB + API + Frontend
├── .env.example
├── .gitignore
├── README.md
└── DOCUMENTACAO.md       # Este arquivo
```

---

## Resumo

| Área | Implementado |
|------|--------------|
| **Backend** | 4 camadas, CRUD completo, FluentValidation, Commands/Queries com MediatR, MongoDB, Swagger, CategoryExists (409), seed, índices |

| **Frontend** | 5 páginas, CRUD, Dashboard com gráfico, validação Zod, React Query, proteção de rotas, API modular, tratamento 409 (categoria duplicada) |

| **Infra** | Docker Compose, MongoDB, API, Frontend |

| **Dados** | 2 coleções: `products` e `categories` |

---
