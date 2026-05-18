# Fisgada Certa

Plataforma web voltada para pescadores amadores e esportivos, focada no Lago de Furnas (MG). Oferece dicas de pesca personalizadas por IA, previsão de condições climáticas, catálogo de peixes nativos e painel do pescador.

---

## Sumário

1. [Arquitetura do Projeto](#arquitetura-do-projeto)
2. [Tecnologias e Dependências](#tecnologias-e-dependências)
3. [Configuração e Execução Local](#configuração-e-execução-local)
4. [Variáveis de Ambiente e Chaves de API](#variáveis-de-ambiente-e-chaves-de-api)
5. [Endpoints da API](#endpoints-da-api)
6. [Uso da Aplicação](#uso-da-aplicação)
7. [Decisões Técnicas](#decisões-técnicas)

---

## Arquitetura do Projeto

```
_FisgadaCerta/
├── backend/    → API REST em .NET 8 (C#)
└── frontend/   → SPA em React 18
```

### Backend — Arquitetura em Camadas (Clean Architecture)

O backend segue uma separação em 4 projetos distintos:

```
backend/
├── FisgadaCerta.Api          → Camada de apresentação (Controllers, Middlewares, Program.cs)
├── FisgadaCerta.Aplicacao    → Camada de aplicação (casos de uso, interfaces de serviço)
├── FisgadaCerta.Dominio      → Camada de domínio (entidades, enumeradores, interfaces de repositório)
└── FisgadaCerta.Repositorio  → Camada de infraestrutura (EF Core, SQL Server, Migrations, SQL Objects)
```

**Fluxo de uma requisição:**

```
Cliente HTTP
    ↓
Controller (Api)
    ↓
Interface de Aplicação (Aplicacao)
    ↓
Interface de Repositório (Dominio)
    ↓
Implementação do Repositório (Repositorio)
    ↓
SQL Server (via Entity Framework Core)
```

**Entidades principais:**

| Entidade | Descrição |
|---|---|
| `Usuario` | Pescador cadastrado, com nível (Iniciante/Amador/Intermediario/Avancado/Profissional) |
| `Dica` | Dica de pesca criada por administradores, associada a um nível |
| `PeixeNativo` | Peixes do Lago de Furnas com descrição e imagem |
| `CondicaoClimatica` | Registro diário de condições climáticas |

### Frontend — React SPA

```
frontend/src/
├── assets/           → Imagens e logotipo
├── componentes/      → Componentes reutilizáveis (Navbar, Sidebar, Topbar)
├── context/          → AuthContext (gerenciamento de autenticação e JWT)
├── paginas/          → Páginas da aplicação
│   ├── Login/
│   ├── Cadastro/
│   ├── Usuarios/     → Gestão de usuários (admin)
│   ├── Dicas/        → Gestão de dicas (admin)
│   ├── PeixesNativos/
│   ├── Clima/
│   └── painel/       → Área do usuário logado
│       ├── DashboardUsuario/
│       ├── DicasUsuario/   → Dicas + IA
│       ├── ClimaUsuario/
│       └── PeixesUsuario/
└── services/         → Camada de comunicação com a API (Axios)
```

**Comunicação Frontend ↔ Backend:**

- Todas as requisições passam por um cliente Axios centralizado em `services/client.js`
- Base URL: `https://localhost:7100`
- O token JWT é enviado automaticamente no header `Authorization: Bearer <token>` via interceptor do Axios
- O token é armazenado no `localStorage` e decodificado no frontend para extrair nome, role e ID do usuário

---

## Tecnologias e Dependências

### Backend

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 8 | Runtime da API |
| ASP.NET Core | 8 | Framework Web |
| Entity Framework Core | 8 | ORM e Migrations |
| SQL Server | — | Banco de dados relacional |
| JWT Bearer | — | Autenticação stateless |
| Groq API | — | Geração de dicas por IA (modelo `llama-3.3-70b-versatile`) |
| Swagger / Swashbuckle | — | Documentação interativa da API |

### Frontend

| Tecnologia | Versão | Uso |
|---|---|---|
| React | 18 | Framework SPA |
| React Router DOM | 6 | Roteamento entre páginas |
| Axios | — | Requisições HTTP |
| React Icons | — | Ícones da interface |
| YouTube Data API v3 | — | Busca de vídeos relacionados às dicas de IA |
| Open-Meteo API | — | Previsão do tempo (gratuita, sem chave) |

---

## Configuração e Execução Local

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server) (local ou Express)
- [Git](https://git-scm.com/)

### 1. Clonar o repositório

```bash
git clone https://github.com/MedsonAgmenon/ProjetoFisgadaCerta.git
cd ProjetoFisgadaCerta
```

### 2. Configurar o Backend

**2.1 — Configurar a string de conexão**

Edite `backend/FisgadaCerta.Api/appsettings.json` e ajuste a connection string para o seu SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=FisgadaCerta;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

**2.2 — Configurar as chaves de API (ambiente local)**

Crie o arquivo `backend/FisgadaCerta.Api/appsettings.Development.json` (este arquivo não vai para o Git):

```json
{
  "GroqApiKey": "sua_chave_groq_aqui"
}
```

Obtenha sua chave gratuita em: [console.groq.com](https://console.groq.com)

**2.3 — Aplicar as Migrations e criar o banco**

```bash
cd backend/FisgadaCerta.Api
dotnet ef database update
```

**2.4 — Executar a API**

```bash
dotnet run
```

A API estará disponível em `https://localhost:7100`.  
Documentação Swagger: `https://localhost:7100/swagger`

### 3. Configurar o Frontend

**3.1 — Instalar dependências**

```bash
cd frontend
npm install
```

**3.2 — Configurar a chave do YouTube**

Crie o arquivo `frontend/.env` na raiz do frontend (não vai para o Git):

```
REACT_APP_YOUTUBE_API_KEY=sua_chave_youtube_aqui
```

Obtenha sua chave em: [console.cloud.google.com](https://console.cloud.google.com) → APIs & Services → YouTube Data API v3 → Credentials

**3.3 — Executar o frontend**

```bash
npm start
```

A aplicação estará disponível em `http://localhost:3000`.

---

## Variáveis de Ambiente e Chaves de API

| Variável | Onde configurar | Descrição |
|---|---|---|
| `GroqApiKey` | `appsettings.Development.json` | Chave da API Groq para geração de dicas por IA |
| `REACT_APP_YOUTUBE_API_KEY` | `frontend/.env` | Chave da YouTube Data API v3 para buscar vídeos |

> Nenhuma chave real deve ser commitada no repositório. Ambos os arquivos estão no `.gitignore`.

---

## Endpoints da API

> Todos os endpoints (exceto `/Auth/Login` e `/Auth/Registrar`) requerem o header:
> `Authorization: Bearer <token>`

### Autenticação

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/Auth/Login` | Login — retorna token JWT |
| `POST` | `/Auth/Registrar` | Cadastro de novo usuário |

**Exemplo de login:**
```json
POST /Auth/Login
{
  "email": "joao@email.com",
  "senha": "MinhaSenh@123"
}
```
**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

---

### Usuários

| Método | Rota | Descrição | Role |
|---|---|---|---|
| `GET` | `/Usuario` | Lista todos os usuários | Admin |
| `GET` | `/Usuario/{id}` | Busca usuário por ID | Admin/Próprio |
| `PUT` | `/Usuario/{id}` | Atualiza dados do usuário | Admin/Próprio |
| `DELETE` | `/Usuario/{id}` | Desativa usuário | Admin |
| `PATCH` | `/Usuario/{id}/restaurar` | Restaura usuário desativado | Admin |

---

### Dicas de Pesca

| Método | Rota | Descrição | Role |
|---|---|---|---|
| `GET` | `/Dica` | Lista todas as dicas | Autenticado |
| `GET` | `/Dica/{id}` | Busca dica por ID | Autenticado |
| `POST` | `/Dica` | Cria nova dica | Admin |
| `PUT` | `/Dica/{id}` | Atualiza dica | Admin |
| `DELETE` | `/Dica/{id}` | Remove dica | Admin |

---

### IA — Dicas Personalizadas

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/IA/DicasPesca` | Gera 3 dicas personalizadas via Groq (Llama 3.3) |

**Exemplo:**
```json
POST /IA/DicasPesca
{
  "nome": "João Lucas",
  "nivel": "Amador"
}
```
**Resposta:**
```json
{
  "dicas": [
    {
      "titulo": "Escolha da Isca Certa",
      "descricao": "Para pescadores amadores no Lago de Furnas...",
      "buscaYoutube": "iscas para pesca em represa minas gerais"
    }
  ]
}
```

---

### Peixes Nativos

| Método | Rota | Descrição | Role |
|---|---|---|---|
| `GET` | `/PeixeNativo` | Lista peixes nativos | Autenticado |
| `GET` | `/PeixeNativo/{id}` | Busca peixe por ID | Autenticado |
| `POST` | `/PeixeNativo` | Cadastra novo peixe | Admin |
| `PUT` | `/PeixeNativo/{id}` | Atualiza peixe | Admin |
| `DELETE` | `/PeixeNativo/{id}` | Remove peixe | Admin |

---

### Clima

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/Clima/hoje` | Condição climática do dia |
| `GET` | `/Clima/semana` | Previsão da semana |

---

## Uso da Aplicação

### Perfis de acesso

| Role | Acesso |
|---|---|
| **Administrador** | Painel admin completo: gerenciar usuários, dicas, peixes nativos e condições climáticas |
| **Usuário** | Painel pessoal: dashboard, dicas por nível, dicas de IA, clima, peixes nativos |

### Fluxo principal do usuário

1. Acesse `http://localhost:3000`
2. Faça login ou cadastre-se
3. No **Dashboard**, visualize seu nível de pescador e acesso rápido às seções
4. Em **Dicas**, veja dicas filtradas para seu nível
5. Em **Dicas de IA**, clique em **Gerar dicas** para receber 3 dicas personalizadas com vídeos do YouTube
6. Em **Clima**, acompanhe as condições da semana para planejar a pescaria
7. Em **Peixes Nativos**, conheça as espécies do Lago de Furnas

---

## Decisões Técnicas

### Por que Clean Architecture no backend?

O backend foi dividido em 4 camadas (Domínio, Aplicação, Repositório, API) para garantir baixo acoplamento entre regras de negócio e infraestrutura. Isso permite, por exemplo, trocar o banco de dados ou o ORM sem impactar as regras da aplicação.

### Por que Groq em vez do Gemini?

O projeto inicialmente previa integração com o Google Gemini, mas a Groq oferece inferência muito mais rápida (hardware especializado LPU) e um plano gratuito generoso. O modelo `llama-3.3-70b-versatile` foi escolhido por seu equilíbrio entre qualidade de resposta e velocidade.

### Variação nas dicas de IA

Para evitar que o modelo retorne as mesmas dicas a cada requisição, o backend sorteia um **tema** de uma lista de 10 categorias de pesca e aumenta a `temperature` para `1.0`, forçando respostas mais criativas e variadas a cada chamada.

### Decodificação de JWT com caracteres especiais

O `atob()` nativo do JavaScript não lida corretamente com UTF-8 — ele trata os bytes como Latin-1, corrompendo acentos (`ã`, `ç`, etc.) nos nomes dos usuários. A solução foi converter cada byte do resultado do `atob()` para percent-encoding e usar `decodeURIComponent()` para decodificar corretamente.

### Segurança das chaves de API

Nenhuma chave de API real está no repositório. A chave do Groq fica em `appsettings.Development.json` (ignorado pelo Git) e a chave do YouTube fica em `frontend/.env` (também ignorado). O `appsettings.json` commitado mantém os campos vazios como referência de estrutura.

### SQL Objects (Stored Procedures, Views, Functions)

O projeto utiliza Stored Procedures, Views e Functions diretamente no SQL Server para operações que exigem maior controle ou performance, aplicadas via migration customizada do EF Core.
