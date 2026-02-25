# DeskFlow Frontend

Frontend React para o sistema de gerenciamento de tickets de suporte DeskFlow.

## Tech Stack

- **React 19.2** - Framework UI
- **TypeScript 5.9** - Type safety
- **Vite 7.3** - Build tool
- **Material UI 5** - Component library
- **Zustand** - State management
- **Axios** - HTTP client
- **React Router** - Navigation
- **date-fns** - Date formatting

## Pré-requisitos

- Node.js 18+
- npm ou yarn

## Instalação

1. Clone o repositório ou acesse o diretório do projeto
2. Instale as dependências:
```bash
npm install
```

## Configuração

1. Crie um arquivo `.env.local` (baseado em `.env.example`):
```bash
cp .env.example .env.local
```

2. Configure a URL da API:
```
VITE_API_URL=http://localhost:5000/api
```

## Desenvolvimento

Para iniciar o servidor de desenvolvimento:
```bash
npm run dev
```

O aplicativo estará disponível em `http://localhost:5173`

## Build para Produção

```bash
npm run build
```

Os arquivos compilados estarão em `dist/`.

## Visualizar Build

```bash
npm run preview
```

## Estrutura do Projeto

```
src/
├── components/          # Componentes reutilizáveis
│   ├── LoginForm.tsx
│   ├── Navbar.tsx
│   ├── TicketDetail.tsx
│   ├── TicketForm.tsx
│   └── TicketList.tsx
├── pages/              # Páginas principais
│   ├── LoginPage.tsx
│   └── TicketsPage.tsx
├── services/           # Chamadas à API
│   ├── apiClient.ts
│   ├── categoryService.ts
│   ├── ticketService.ts
│   └── userService.ts
├── store/              # Gerenciamento de estado (Zustand)
│   └── index.ts
├── types/              # Tipos TypeScript
│   └── index.ts
├── App.tsx             # Componente raiz
├── main.tsx            # Entry point
└── index.css           # Estilos globais
```

## Funcionalidades

### Autenticação
- Login de usuários (mock)
- Gerenciamento de token JWT
- Proteção de rotas

### Tickets
- Listar tickets com filtros
- Criar novos tickets
- Visualizar detalhes
- Atualizar status
- Visualizar histórico

### Categorias
- Listar categorias
- Filtrar tickets por categoria

## API Integration

O frontend consome a API DeskFlow nos seguintes endpoints:

- `GET /api/tickets` - Listar tickets
- `POST /api/tickets` - Criar ticket
- `GET /api/tickets/{id}` - Detalhes do ticket
- `PATCH /api/tickets/{id}` - Atualizar ticket
- `PUT /api/tickets/{id}/status` - Mudar status
- `GET /api/tickets/{id}/comments` - Comentários
- `POST /api/tickets/{id}/comments` - Adicionar comentário
- `GET /api/categories` - Listar categorias
- `GET /api/users` - Listar usuários
- `GET /api/users/me` - Usuário atual

## Variáveis de Ambiente

- `VITE_API_URL` - URL base da API (padrão: http://localhost:5000/api)
- `VITE_APP_NAME` - Nome da aplicação (padrão: DeskFlow)

## Linting

```bash
npm run lint
```

## Contribuindo

1. Siga as convenções de código em [.ia/standards.md](../.ia/standards.md)
2. Todos os componentes devem usar Material UI
3. Use TypeScript para type safety
4. Implemente testes quando possível

## Suporte

Para dúvidas sobre a arquitetura ou implementação, consulte:
- [Architecture Documentation](../.ia/architecture.md)
- [Business Rules](../.ia/business-rules.md)
- [Standards](../.ia/standards.md)
