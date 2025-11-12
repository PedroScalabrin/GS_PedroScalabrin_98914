# 🚀 Prompt API - Global Solution

**Desenvolvedor:** Pedro Scalabrin  
**RM:** 98914  
**Curso:** Análise e Desenvolvimento de Sistemas - FIAP  
**Disciplina:** Global Solution  
**Data:** Novembro 2025

---

## 📋 Índice

1. [Sobre o Projeto](#sobre-o-projeto)
2. [Tecnologias Utilizadas](#tecnologias-utilizadas)
3. [Arquitetura](#arquitetura)
4. [Estrutura do Projeto](#estrutura-do-projeto)
5. [Etapas de Desenvolvimento](#etapas-de-desenvolvimento)
6. [Configuração e Execução](#configuração-e-execução)
7. [Endpoints da API](#endpoints-da-api)
8. [Tratamento de Exceções](#tratamento-de-exceções)
9. [Validações](#validações)
10. [Testes](#testes)

---

## 📖 Sobre o Projeto

API REST desenvolvida em ASP.NET Core para gerenciamento de prompts de IA. O sistema permite criar, listar, atualizar e deletar prompts, com categorização e validações robustas.

### Objetivo

Fornecer uma solução completa de backend para gerenciar prompts utilizados em aplicações de Inteligência Artificial, com foco em:
- Performance e escalabilidade
- Código limpo e manutenível
- Arquitetura em camadas
- Tratamento robusto de erros
- Documentação completa

---

## 🛠️ Tecnologias Utilizadas

### Backend
- **.NET 9.0** - Framework principal
- **ASP.NET Core Web API** - Criação da API REST
- **C# 12** - Linguagem de programação

### Banco de Dados
- **Oracle Database** - Banco de dados relacional
- **Dapper** - Micro ORM para acesso a dados
- **Oracle.ManagedDataAccess.Core** - Provider do Oracle

### Documentação e Testes
- **Swagger/OpenAPI** - Documentação interativa da API
- **REST Client** - Testes de endpoints (arquivo .http)

### Padrões e Práticas
- Repository Pattern
- Service Pattern
- Dependency Injection
- DTOs (Data Transfer Objects)
- Exception Handling Middleware
- Logging estruturado

---

## 🏗️ Arquitetura

### Arquitetura em Camadas

```
┌─────────────────────────────────────────────────────┐
│                  Client (HTTP)                       │
└───────────────────┬─────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────┐
│            Global Exception Middleware               │
│  • Captura exceções não tratadas                    │
│  • Padroniza respostas de erro                      │
└───────────────────┬─────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────┐
│              Controller Layer                        │
│  • PromptsController                                │
│  • Validação de entrada (ModelState)                │
│  • Roteamento de requisições                        │
│  • Padronização de respostas HTTP                   │
└───────────────────┬─────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────┐
│               Service Layer                          │
│  • IPromptService / PromptService                   │
│  • Lógica de negócio                               │
│  • Validações de domínio                           │
│  • Tratamento de exceções customizadas             │
│  • Logging de operações                            │
└───────────────────┬─────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────┐
│              Repository Layer                        │
│  • PromptRepository                                 │
│  • Acesso a dados com Dapper                       │
│  • Queries SQL otimizadas                          │
│  • Gestão de conexões                              │
└───────────────────┬─────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────┐
│              Oracle Database                         │
│  • Tabela Prompts                                   │
│  • Sequences e Triggers                             │
│  • Índices para performance                         │
└─────────────────────────────────────────────────────┘
```

---

## 📁 Estrutura do Projeto

```
GS_Pedro/
├── README.md                    # Documentação principal
├── IMPLEMENTACAO.md             # Detalhes de implementação
├── GUIA_RAPIDO.md              # Guia rápido de uso
└── PromptAPI/
    ├── Program.cs               # Configuração da aplicação
    ├── appsettings.json         # Configurações e connection string
    ├── database_script.sql      # Script de criação do banco
    ├── tests.http               # Testes de endpoints
    │
    ├── Models/                  # Modelos de domínio
    │   └── Prompt.cs
    │
    ├── DTOs/                    # Data Transfer Objects
    │   └── PromptDTOs.cs
    │
    ├── Controllers/             # Controladores REST
    │   └── PromptsController.cs
    │
    ├── Services/                # Lógica de negócio
    │   ├── IPromptService.cs
    │   └── PromptService.cs
    │
    ├── Data/                    # Acesso a dados
    │   ├── DatabaseConfig.cs
    │   └── PromptRepository.cs
    │
    ├── Exceptions/              # Exceções customizadas
    │   └── PromptExceptions.cs
    │
    └── Middleware/              # Middlewares
        └── GlobalExceptionMiddleware.cs
```

---

## 🔄 Etapas de Desenvolvimento

### Etapa 1: Modelagem do Domínio
**Branch:** `feature/modelagem-dominio`

#### Implementações:
✅ Classe `Prompt` com atributos completos  
✅ Configuração de conexão com Oracle Database  
✅ Implementação do `PromptRepository` com Dapper  
✅ Controller básico com endpoints iniciais  
✅ Script SQL para criação de tabelas  
✅ Teste de conexão com banco de dados  

#### Commits:
```
Implementa modelagem do dominio com classe Prompt, configuracao de conexao com Oracle usando Dapper e endpoints basicos da API
```

---

### Etapa 2: Implementação do Core
**Branch:** `feature/implementacao-core`

#### Implementações:
✅ Interface e implementação da camada de Service  
✅ Injeção de dependência completa  
✅ Refatoração da Controller com todos os endpoints REST  
✅ DTOs para Create, Update e Response  
✅ Data Annotations para validação  
✅ Logging estruturado em todas as operações  
✅ Documentação Swagger detalhada  
✅ Arquivo de testes HTTP  

#### Commits:
```
Implementa camada de servico com injecao de dependencia, refatora controller com endpoints REST completos, adiciona validacoes e DTOs
Adiciona arquivo de testes HTTP para validacao dos endpoints
Adiciona documentacao detalhada da implementacao do core
Adiciona guia rapido de uso da API
```

---

### Etapa 3: Validações e Melhorias
**Branch:** `feature/validacoes-melhorias`

#### Implementações:
✅ Exceções customizadas (PromptNotFoundException, PromptValidationException, etc.)  
✅ Middleware global de tratamento de exceções  
✅ Validações robustas na camada de serviço  
✅ Tratamento específico para cada tipo de erro  
✅ Mensagens de erro padronizadas  
✅ Logging detalhado de exceções  
✅ README completo e documentação final  

#### Commits:
```
Implementa tratamento robusto de excecoes com middleware global e validacoes avancadas
Atualiza README com documentacao completa do projeto
```

---

## ⚙️ Configuração e Execução

### Pré-requisitos

- .NET 9.0 SDK instalado
- Oracle Database (local ou remoto)
- Visual Studio Code ou Visual Studio 2022
- Git

### 1. Clonar o Repositório

```bash
git clone https://github.com/PedroScalabrin/GS_PedroScalabrin_98914.git
cd GS_PedroScalabrin_98914
```

### 2. Configurar o Banco de Dados

#### 2.1. Editar Connection String

Abra `PromptAPI/appsettings.json` e configure:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=SEU_HOST)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id=SEU_USUARIO;Password=SUA_SENHA;"
  }
}
```

#### 2.2. Executar Script SQL

Conecte no Oracle SQL Developer ou SQL*Plus e execute:

```bash
# Arquivo: PromptAPI/database_script.sql
```

O script irá:
- Criar a sequence `Prompts_Seq`
- Criar a tabela `Prompts`
- Criar trigger para auto-incremento
- Criar índices otimizados
- Inserir dados de exemplo

### 3. Restaurar Pacotes

```bash
cd PromptAPI
dotnet restore
```

### 4. Compilar o Projeto

```bash
dotnet build
```

### 5. Executar a Aplicação

```bash
dotnet run
```

A API estará disponível em: `https://localhost:5001` (ou porta informada no console)

### 6. Acessar Swagger

Abra o navegador em: `https://localhost:5001/`

A documentação interativa será exibida automaticamente.

---

## 🌐 Endpoints da API

### Base URL: `/api/prompts`

| Método | Endpoint | Descrição | Status Code |
|--------|----------|-----------|-------------|
| GET | `/api/prompts` | Lista todos os prompts | 200 OK |
| GET | `/api/prompts/{id}` | Busca prompt por ID | 200 OK / 404 Not Found |
| POST | `/api/prompts` | Cria novo prompt | 201 Created / 400 Bad Request |
| PUT | `/api/prompts/{id}` | Atualiza prompt existente | 200 OK / 404 Not Found |
| DELETE | `/api/prompts/{id}` | Remove prompt | 200 OK / 404 Not Found |
| GET | `/api/prompts/categoria/{categoria}` | Busca por categoria | 200 OK |
| GET | `/api/prompts/health/database` | Verifica conexão DB | 200 OK / 503 Service Unavailable |

### Exemplos de Requisições

#### Criar Prompt
```http
POST /api/prompts
Content-Type: application/json

{
  "titulo": "Assistente de Código Python",
  "descricao": "Especialista em Python e boas práticas",
  "conteudo": "Você é um desenvolvedor Python sênior. Forneça código limpo, eficiente e bem documentado.",
  "categoria": "Desenvolvimento"
}
```

**Resposta (201 Created):**
```json
{
  "sucesso": true,
  "mensagem": "Prompt criado com sucesso",
  "dados": {
    "id": 1,
    "titulo": "Assistente de Código Python",
    "descricao": "Especialista em Python e boas práticas",
    "conteudo": "Você é um desenvolvedor Python sênior...",
    "dataCriacao": "2025-11-12T14:30:00",
    "categoria": "Desenvolvimento",
    "ativo": true
  }
}
```

#### Listar Todos os Prompts
```http
GET /api/prompts
```

**Resposta (200 OK):**
```json
{
  "sucesso": true,
  "dados": [
    {
      "id": 1,
      "titulo": "Assistente de Código Python",
      "descricao": "Especialista em Python",
      "conteudo": "Você é um desenvolvedor...",
      "dataCriacao": "2025-11-12T14:30:00",
      "categoria": "Desenvolvimento",
      "ativo": true
    }
  ]
}
```

#### Atualizar Prompt
```http
PUT /api/prompts/1
Content-Type: application/json

{
  "titulo": "Assistente Python Avançado",
  "descricao": "Atualizado",
  "conteudo": "Novo conteúdo",
  "categoria": "Desenvolvimento",
  "ativo": true
}
```

#### Deletar Prompt
```http
DELETE /api/prompts/1
```

**Resposta (200 OK):**
```json
{
  "sucesso": true,
  "mensagem": "Prompt deletado com sucesso"
}
```

---

## 🛡️ Tratamento de Exceções

### Exceções Customizadas

#### 1. PromptNotFoundException
- **Quando:** Prompt não encontrado por ID
- **Status Code:** 404 Not Found
- **Exemplo:**
```json
{
  "sucesso": false,
  "mensagem": "Recurso não encontrado",
  "detalhes": "Prompt com ID 999 não foi encontrado no sistema.",
  "timestamp": "2025-11-12T14:35:00"
}
```

#### 2. PromptValidationException
- **Quando:** Validação de dados falha
- **Status Code:** 400 Bad Request
- **Exemplo:**
```json
{
  "sucesso": false,
  "mensagem": "Erro de validação",
  "detalhes": "Título é obrigatório",
  "timestamp": "2025-11-12T14:35:00"
}
```

#### 3. DatabaseConnectionException
- **Quando:** Falha na conexão ou operação no banco
- **Status Code:** 503 Service Unavailable
- **Exemplo:**
```json
{
  "sucesso": false,
  "mensagem": "Serviço temporariamente indisponível",
  "detalhes": "Erro ao conectar com o banco de dados",
  "timestamp": "2025-11-12T14:35:00"
}
```

#### 4. PromptDuplicateException
- **Quando:** Tentativa de criar prompt duplicado
- **Status Code:** 409 Conflict
- **Exemplo:**
```json
{
  "sucesso": false,
  "mensagem": "Conflito de dados",
  "detalhes": "Já existe um prompt com o título 'Assistente Python'",
  "timestamp": "2025-11-12T14:35:00"
}
```

### Middleware Global

O `GlobalExceptionMiddleware` captura todas as exceções não tratadas e retorna respostas padronizadas ao cliente, garantindo:
- Mensagens amigáveis ao usuário
- Logging detalhado para debugging
- Segurança (não expõe stack traces em produção)
- Códigos HTTP apropriados

---

## ✅ Validações

### Validações na Camada de Service

1. **ID válido:** Deve ser maior que zero
2. **Título obrigatório:** Não pode ser nulo ou vazio
3. **Título com limite:** Máximo 200 caracteres
4. **Conteúdo obrigatório:** Não pode ser nulo ou vazio
5. **Categoria obrigatória:** Não pode ser nula ou vazia
6. **Descrição opcional:** Máximo 500 caracteres

### Data Annotations no Model

```csharp
[Required(ErrorMessage = "O título é obrigatório")]
[StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
public string Titulo { get; set; }
```

### Validação de ModelState

A Controller verifica automaticamente o `ModelState` antes de processar requisições.

---

## 🧪 Testes

### Teste Manual com arquivo HTTP

Use o arquivo `tests.http` no VS Code com a extensão REST Client:

```http
### 1. Health Check
GET https://localhost:5001/api/prompts/health/database

### 2. Listar Todos
GET https://localhost:5001/api/prompts

### 3. Criar Prompt
POST https://localhost:5001/api/prompts
Content-Type: application/json

{
  "titulo": "Teste",
  "descricao": "Descrição teste",
  "conteudo": "Conteúdo teste",
  "categoria": "Teste"
}
```

### Teste via Swagger

1. Acesse `https://localhost:5001/`
2. Expanda o endpoint desejado
3. Clique em "Try it out"
4. Preencha os parâmetros
5. Clique em "Execute"

---

## 📊 Banco de Dados

### Modelo da Tabela Prompts

| Coluna | Tipo | Descrição |
|--------|------|-----------|
| Id | NUMBER(10) | Chave primária, auto-incremento |
| Titulo | VARCHAR2(200) | Título do prompt (obrigatório) |
| Descricao | VARCHAR2(500) | Descrição breve (opcional) |
| Conteudo | CLOB | Conteúdo completo (obrigatório) |
| DataCriacao | DATE | Data de criação (padrão: SYSDATE) |
| Categoria | VARCHAR2(100) | Categoria (obrigatório) |
| Ativo | NUMBER(1) | Status (0=inativo, 1=ativo) |

### Índices

- `IDX_Prompts_Categoria` - Otimiza buscas por categoria
- `IDX_Prompts_DataCriacao` - Otimiza ordenação por data
- `IDX_Prompts_Ativo` - Otimiza filtros por status

---

## 🚀 Próximas Melhorias

- [ ] Implementar autenticação JWT
- [ ] Adicionar paginação e filtros avançados
- [ ] Implementar cache com Redis
- [ ] Adicionar testes unitários e de integração
- [ ] Implementar versionamento da API
- [ ] Adicionar rate limiting
- [ ] Implementar CI/CD com GitHub Actions
- [ ] Adicionar monitoramento com Application Insights
- [ ] Implementar soft delete
- [ ] Adicionar suporte a múltiplos idiomas

---

## 📝 Branches do Projeto

| Branch | Descrição | Status |
|--------|-----------|--------|
| `main` | Branch principal | ✅ |
| `feature/modelagem-dominio` | Etapa 1 - Modelagem | ✅ Concluída |
| `feature/implementacao-core` | Etapa 2 - Core da API | ✅ Concluída |
| `feature/validacoes-melhorias` | Etapa 3 - Validações | ✅ Concluída |

---

## 👨‍💻 Autor

**Pedro Scalabrin**  
RM: 98914  
Email: rm98914@fiap.com.br  
GitHub: [@PedroScalabrin](https://github.com/PedroScalabrin)

---

## 📄 Licença

Este projeto foi desenvolvido para fins acadêmicos como parte da avaliação Global Solution da FIAP.

---

## 🙏 Agradecimentos

- FIAP - Faculdade de Informática e Administração Paulista
- Professores e orientadores da disciplina
- Comunidade .NET e Oracle

---

**Desenvolvido com ❤️ para Global Solution - FIAP 2025**

---

## Etapa 2 - Implementação do Core

### Branch: `feature/implementacao-core`

Nesta segunda etapa foi implementado:

#### 1. Camada de Serviço (Service Layer)
- Criada interface `IPromptService` com todos os contratos de serviço
- Implementada classe `PromptService` com lógica de negócio:
  - Validações de dados
  - Tratamento de exceções
  - Logging de operações
  - Métodos implementados:
    - ObterTodosPrompts()
    - ObterPromptPorId(int id)
    - CriarPrompt(Prompt prompt)
    - AtualizarPrompt(int id, Prompt prompt)
    - DeletarPrompt(int id)
    - BuscarPorCategoria(string categoria)
    - VerificarConexao()

#### 2. Camada de Controle (Controller)
- Refatorada `PromptsController` para utilizar o Service
- Endpoints REST completos:
  - `GET /api/prompts` - Lista todos os prompts
  - `GET /api/prompts/{id}` - Busca prompt por ID
  - `POST /api/prompts` - Cria novo prompt
  - `PUT /api/prompts/{id}` - Atualiza prompt existente
  - `DELETE /api/prompts/{id}` - Remove prompt
  - `GET /api/prompts/categoria/{categoria}` - Busca por categoria
  - `GET /api/prompts/health/database` - Verifica status da conexão
- Padronização de respostas JSON com:
  - Status de sucesso
  - Mensagens descritivas
  - Tratamento de erros

#### 3. Injeção de Dependência
- Configuração completa no `Program.cs`:
  - DatabaseConfig como Singleton
  - PromptRepository como Scoped
  - IPromptService e PromptService como Scoped
- Implementação do padrão Repository
- Implementação do padrão Service
- Inversão de dependência com interfaces

#### 4. Melhorias na Camada de Dados
- Adicionados métodos no Repository:
  - UpdatePrompt(Prompt prompt)
  - DeletePrompt(int id)
  - GetPromptsByCategoria(string categoria)
- Queries otimizadas com Dapper
- Tratamento adequado de conexões

#### 5. DTOs (Data Transfer Objects)
- PromptCreateDTO - para criação
- PromptUpdateDTO - para atualização
- PromptResponseDTO - para resposta

#### 6. Validações
- Data Annotations nos Models
- Validação de ModelState nos Controllers
- Mensagens de erro personalizadas

#### 7. Documentação Swagger
- Configuração detalhada do Swagger
- Informações do projeto
- Swagger disponível na raiz (/)

### Estrutura de Arquivos Atualizada
```
PromptAPI/
├── Models/
│   └── Prompt.cs
├── DTOs/
│   └── PromptDTOs.cs
├── Data/
│   ├── DatabaseConfig.cs
│   └── PromptRepository.cs
├── Services/
│   ├── IPromptService.cs
│   └── PromptService.cs
├── Controllers/
│   └── PromptsController.cs
├── appsettings.json
├── Program.cs
└── database_script.sql
```

### Arquitetura Implementada

```
┌─────────────────┐
│   Controller    │  ← Recebe requisições HTTP
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│    Service      │  ← Lógica de negócio
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│   Repository    │  ← Acesso a dados
└────────┬────────┘
         │
         ↓
┌─────────────────┐
│    Database     │  ← Oracle DB
└─────────────────┘
```

### Padrões de Projeto Utilizados
- **Repository Pattern**: Abstração da camada de dados
- **Service Pattern**: Separação da lógica de negócio
- **Dependency Injection**: Inversão de controle
- **DTO Pattern**: Transferência de dados entre camadas

### Exemplo de Uso da API

**Criar um Prompt:**
```json
POST /api/prompts
{
  "titulo": "Gerador de Código",
  "descricao": "Prompt para gerar código limpo",
  "conteudo": "Você é um especialista em programação...",
  "categoria": "Desenvolvimento"
}
```

**Resposta:**
```json
{
  "sucesso": true,
  "mensagem": "Prompt criado com sucesso",
  "dados": {
    "id": 1,
    "titulo": "Gerador de Código",
    "descricao": "Prompt para gerar código limpo",
    "conteudo": "Você é um especialista em programação...",
    "dataCriacao": "2025-11-12T10:30:00",
    "categoria": "Desenvolvimento",
    "ativo": true
  }
}
```

---
