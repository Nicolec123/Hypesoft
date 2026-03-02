Hypesoft - Sistema de Gestão de Produtos

Sistema completo de gestão de produtos desenvolvido como desafio técnico, com foco em código organizado, bem estruturado e boas práticas — adequado para demonstração de habilidades em uma vaga júnior.

 Início

O projeto implementa um CRUD de produtos com categorias, controle de estoque e dashboard, seguindo uma arquitetura em camadas no backend e uma estrutura modular no frontend.

---

 Por que organizei dessa forma

 Backend - Clean Architecture simplificada

Optei por uma Clean Architecture enxuta, não ultra complexa:

- Domain: Entidades e interfaces de repositório — sem dependências externas. O domínio é o coração.
- Application: Commands, Queries, Handlers e Validators. Separação entre "o que altera" (comando) e "o que consulta" (query).
- Infrastructure: Implementação concreta dos repositórios com MongoDB.
- API: Controllers finos que apenas delegam para o MediatR.

Por quê? Manter o domínio isolado facilita testes e futuras trocas de banco ou framework. A aplicação não sabe se os dados vêm de MongoDB, SQL ou API externa.

 Frontend - Estrutura por feature/ tipo

- `components/` — UI reutilizável (Button, Card, Input) e layout (Sidebar)
- `pages/` — Uma página por rota, com lógica e UI da tela
- `services/` — Chamadas à API centralizadas
- `types/` — Tipos TypeScript compartilhados

Por quê? Facilita encontrar onde cada coisa está e evita pastas gigantes com arquivos misturados.

---

 O que priorizei

1. CRUD completo e funcional — Produtos e categorias com validação
2. Validação em duas camadas — FluentValidation no backend, Zod + React Hook Form no frontend
3. Separação Commands/Queries — Para organizar responsabilidades e facilitar manutenção
4. Dashboard útil — Total de produtos, valor do estoque, produtos com estoque baixo, gráfico por categoria (implementado de forma simples, priorizando clareza)
5. Docker funcionando — Subir tudo com `docker-compose up`
6. Swagger — Documentação da API pronta para uso

 Decisões Técnicas

Priorizei organização e clareza ao invés de complexidade desnecessária.

- Separação de camadas — Domain, Application, Infrastructure e API separados para facilitar manutenção futura. O domínio não sabe de onde vêm os dados.

- Commands e Queries — Separação simples entre escrita e leitura para melhorar organização.

- Validação — Um único `ValidationBehavior` no MediatR executa os validators antes dos Handlers. Tratamento simples de exceção com `ValidationExceptionFilter`. Nada de pipeline complexo.

- MongoDB — Escolhi o driver nativo pela simplicidade de setup com Docker. O desafio sugeria EF Core com MongoDB, mas o provider ainda é experimental. A camada de repositório mantém a abstração.

- Dashboard — Implementado de forma simples: consultas diretas, agregação básica no MongoDB. Priorizei clareza, não sofisticação.

- Autenticação — Não incluí Keycloak/JWT. Priorizei simplicidade; a API roda sem auth. Estrutura de rotas no frontend preparada para adicionar depois.

- Foco — Entregar um CRUD sólido e funcional. Código limpo, organização e decisões explicadas — não complexidade por complexidade.

---

 Como executar

 Pré-requisitos

- Docker Desktop 4.0+
- Node.js 18+ (para desenvolvimento local)
- .NET 9 SDK (para desenvolvimento local)

 Com Docker (recomendado)

```bash
# Na raiz do projeto (primeira vez: use --build para construir as imagens)
docker-compose up --build -d

# Aguardar ~30s para os serviços subirem
# Frontend: http://localhost:3000
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# MongoDB: localhost:27017
```

 Desenvolvimento local

Backend:

```bash
cd backend
dotnet restore
dotnet run --project Hypesoft.API
# API em http://localhost:5000
```

Frontend (em outro terminal):

```bash
cd frontend
npm install
npm run dev
# Frontend em http://localhost:3000 (com proxy para API em :5000)
```

MongoDB — precisa estar rodando (Docker ou local):

```bash
docker run -d -p 27017:27017 mongo:7
```

---

 URLs de acesso

| Serviço | URL |
|---------|-----|
| Frontend | http://localhost:3000 |
| API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
| Health | http://localhost:5000/api/health |

---

 Estrutura do projeto

```
├── backend/
│   ├── Hypesoft.Domain/           Entidades, interfaces
│   ├── Hypesoft.Application/      Commands, Queries, Handlers, Validators
│   ├── Hypesoft.Infrastructure/   Repositórios MongoDB
│   └── Hypesoft.API/              Controllers, Program.cs
├── frontend/
│   ├── src/
│   │   ├── components/            UI e layout
│   │   ├── pages/                 Páginas da aplicação
│   │   ├── services/              API client
│   │   └── types/                 Tipos TypeScript
│   └── ...
├── docker-compose.yml
└── README.md
```

---

 Funcionalidades implementadas

-  CRUD de produtos (nome, descrição, preço, categoria, estoque)
-  CRUD de categorias
-  Busca de produtos por nome
-  Filtro por categoria
-  Atualização manual de estoque
-  Dashboard: total de produtos, valor do estoque, produtos com estoque baixo
-  Gráfico de produtos por categoria
-  Validação com FluentValidation (backend) e Zod (frontend)
-  Paginação na listagem de produtos
-  Proteção básica de rotas (estrutura preparada para auth futura)
-  Docker Compose funcional
-  Swagger documentando a API

---

 Padrões de commit

Seguindo Conventional Commits:

```
feat(products): add bulk import
fix(api): resolve pagination
docs(readme): update setup
test(products): add unit tests
```

---

 Contato

Desenvolvido como desafio técnico para a vaga de desenvolvedor júnior na Hypesoft.
