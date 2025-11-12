# GS - Pedro Scalabrin - RM 98914

Projeto desenvolvido para a avaliação Global Solution.

## Estrutura do Projeto

O projeto consiste em uma API REST desenvolvida em ASP.NET Core para gerenciamento de prompts.

## Etapa 1 - Modelagem do Domínio

### Branch: `feature/modelagem-dominio`

Nesta primeira etapa foi implementado:

#### 1. Modelagem da Classe Prompt
- Criada a classe `Prompt` com os seguintes atributos:
  - Id (identificador único)
  - Titulo (título do prompt)
  - Descricao (descrição breve)
  - Conteudo (conteúdo completo do prompt)
  - DataCriacao (data de criação)
  - Categoria (categoria do prompt)
  - Ativo (status do prompt)

#### 2. Configuração do Banco de Dados
- Implementada conexão com Oracle Database usando **Dapper**
- Criada classe `DatabaseConfig` para gerenciar conexões
- Desenvolvido `PromptRepository` com métodos para:
  - Listar todos os prompts
  - Buscar prompt por ID
  - Criar novo prompt
  - Testar conexão com o banco

#### 3. API REST
- Endpoints implementados:
  - `GET /api/prompts` - Lista todos os prompts
  - `GET /api/prompts/{id}` - Busca prompt específico
  - `POST /api/prompts` - Cria novo prompt
  - `GET /api/prompts/test-connection` - Testa conexão com banco

#### 4. Estrutura de Arquivos
```
PromptAPI/
├── Models/
│   └── Prompt.cs
├── Data/
│   ├── DatabaseConfig.cs
│   └── PromptRepository.cs
├── Controllers/
│   └── PromptsController.cs
├── appsettings.json
├── Program.cs
└── database_script.sql
```

### Tecnologias Utilizadas
- .NET 8.0
- ASP.NET Core Web API
- Dapper (ORM)
- Oracle.ManagedDataAccess.Core
- Swagger/OpenAPI

### Como Executar

1. Configure a string de conexão no arquivo `appsettings.json`
2. Execute o script SQL (`database_script.sql`) no banco Oracle
3. Rode o comando:
```bash
dotnet run
```
4. Acesse a documentação Swagger em: `https://localhost:PORTA/swagger`

### Teste de Conexão

Para verificar se a conexão com o banco está funcionando, acesse:
```
GET /api/prompts/test-connection
```

---

**Observação**: Lembre-se de atualizar as credenciais do banco de dados no arquivo `appsettings.json` antes de executar o projeto.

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
