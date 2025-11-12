# 🚀 Guia Rápido - API de Prompts

## Executar o Projeto

```bash
cd PromptAPI
dotnet run
```

Acesse: `https://localhost:PORT/` (Swagger abrirá automaticamente)

---

## Configuração do Banco de Dados

1. Editar `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "OracleConnection": "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=SEU_HOST)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id=SEU_USUARIO;Password=SUA_SENHA;"
  }
}
```

2. Executar script SQL:
```bash
# Conectar no Oracle SQL Developer ou SQL*Plus
# Executar: PromptAPI/database_script.sql
```

---

## Testar Conexão

```bash
GET /api/prompts/health/database
```

Resposta esperada:
```json
{
  "sucesso": true,
  "mensagem": "Conexão com banco de dados OK",
  "status": "online"
}
```

---

## Exemplos de Uso

### Criar Prompt
```http
POST /api/prompts
Content-Type: application/json

{
  "titulo": "Meu Prompt",
  "descricao": "Descrição",
  "conteudo": "Conteúdo completo aqui",
  "categoria": "Desenvolvimento"
}
```

### Listar Todos
```http
GET /api/prompts
```

### Buscar por Categoria
```http
GET /api/prompts/categoria/Desenvolvimento
```

### Atualizar
```http
PUT /api/prompts/1
Content-Type: application/json

{
  "titulo": "Título Atualizado",
  "descricao": "Nova descrição",
  "conteudo": "Novo conteúdo",
  "categoria": "Desenvolvimento",
  "ativo": true
}
```

### Deletar
```http
DELETE /api/prompts/1
```

---

## Estrutura de Resposta Padrão

### Sucesso
```json
{
  "sucesso": true,
  "dados": { ... },
  "mensagem": "Operação realizada com sucesso"
}
```

### Erro
```json
{
  "sucesso": false,
  "mensagem": "Descrição do erro",
  "erro": "Detalhes técnicos"
}
```

---

## Branches do Projeto

- `feature/modelagem-dominio` - Etapa 1: Modelagem
- `feature/implementacao-core` - Etapa 2: Core completo

---

## Tecnologias

- .NET 8.0
- ASP.NET Core Web API
- Dapper (ORM)
- Oracle Database
- Swagger/OpenAPI

---

## Contato

**Pedro Scalabrin**  
**RM 98914**  
FIAP - Global Solution
