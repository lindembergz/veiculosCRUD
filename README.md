# Veículo API

API REST para cadastro e consulta de veículos construída com .NET 8, ASP.NET Core Web API, MediatR (CQRS), Entity Framework Core (InMemory) e FluentValidation.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Como Executar

```bash
# Restaurar dependências
dotnet restore

# Compilar a solução
dotnet build

# Executar a API
dotnet run --project src/VeiculoApi.WebApi
```

A API estará disponível em:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

## Swagger / OpenAPI

Acesse a documentação interativa da API:

- **Swagger UI**: `https://localhost:5001/swagger` ou `http://localhost:5000/swagger`
- **OpenAPI JSON**: `https://localhost:5001/swagger/v1/swagger.json`

## Endpoints da API

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/veiculos` | Criar um novo veículo |
| GET | `/api/veiculos` | Listar todos os veículos |
| GET | `/api/veiculos/{id}` | Obter veículo por ID |
| PUT | `/api/veiculos/{id}` | Atualizar veículo existente |
| DELETE | `/api/veiculos/{id}` | Excluir veículo |

## Marcas Disponíveis

| Valor | Nome |
|-------|------|
| 1 | Toyota |
| 2 | Ford |
| 3 | Honda |
| 4 | Chevrolet |
| 5 | Volkswagen |
| 6 | Fiat |
| 7 | Hyundai |
| 8 | Nissan |
| 9 | BMW |
| 10 | Mercedes |

## Exemplos de Requests/Responses

### Criar Veículo (POST /api/veiculos)

**Request:**
```json
{
  "descricao": "Sedan executivo com baixa quilometragem",
  "marca": 4,
  "modelo": "Cruze LTZ",
  "opcionais": "Ar condicionado, Direção elétrica, Bancos de couro",
  "valor": 89900.00
}
```

**Response (201 Created):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "descricao": "Sedan executivo com baixa quilometragem",
  "marca": 4,
  "modelo": "Cruze LTZ",
  "opcionais": "Ar condicionado, Direção elétrica, Bancos de couro",
  "valor": 89900.00
}
```

### Listar Veículos (GET /api/veiculos)

**Response (200 OK):**
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "descricao": "Sedan executivo com baixa quilometragem",
    "marca": 4,
    "modelo": "Cruze LTZ",
    "opcionais": "Ar condicionado, Direção elétrica, Bancos de couro",
    "valor": 89900.00
  },
  {
    "id": "7ca85f64-5717-4562-b3fc-2c963f66afa7",
    "descricao": "SUV compacto 2023",
    "marca": 1,
    "modelo": "Corolla Cross",
    "opcionais": "Teto solar, Câmera de ré",
    "valor": 175000.00
  }
]
```

### Obter Veículo por ID (GET /api/veiculos/{id})

**Response (200 OK):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "descricao": "Sedan executivo com baixa quilometragem",
  "marca": 4,
  "modelo": "Cruze LTZ",
  "opcionais": "Ar condicionado, Direção elétrica, Bancos de couro",
  "valor": 89900.00
}
```

**Response (404 Not Found):**
```json
{
  "codigo": "Veiculo.NaoEncontrado",
  "mensagem": "Veículo com ID 3fa85f64-5717-4562-b3fc-2c963f66afa6 não foi encontrado."
}
```

### Atualizar Veículo (PUT /api/veiculos/{id})

**Request:**
```json
{
  "descricao": "Sedan executivo - PROMOÇÃO",
  "marca": 4,
  "modelo": "Cruze LTZ",
  "opcionais": "Ar condicionado, Direção elétrica, Bancos de couro, Multimídia",
  "valor": 84900.00
}
```

**Response (200 OK):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "descricao": "Sedan executivo - PROMOÇÃO",
  "marca": 4,
  "modelo": "Cruze LTZ",
  "opcionais": "Ar condicionado, Direção elétrica, Bancos de couro, Multimídia",
  "valor": 84900.00
}
```

### Excluir Veículo (DELETE /api/veiculos/{id})

**Response (204 No Content):** Sem corpo de resposta

### Erros de Validação (400 Bad Request)

**Response:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Um ou mais erros de validação ocorreram.",
  "status": 400,
  "errors": {
    "Descricao": ["Descrição é obrigatória."],
    "Modelo": ["Modelo é obrigatório."]
  }
}
```

## Arquitetura

O projeto segue uma arquitetura em camadas:

```
VeiculoApi.sln
├── src/
│   ├── VeiculoApi.WebApi        # Controllers, Middleware, Configuração
│   ├── VeiculoApi.Application   # Commands, Queries, Handlers, DTOs, Validators
│   ├── VeiculoApi.Domain        # Entidades, Enums, Interfaces
│   └── VeiculoApi.Infra         # DbContext, Repository
```

## Configuração

A aplicação utiliza `IAppSettings` para centralizar configurações tipadas. As configurações estão em `appsettings.json`:

```json
{
  "AppSettings": {
    "ApplicationName": "VeiculoApi",
    "Environment": "Development",
    "Database": {
      "DatabaseName": "VeiculoDb",
      "UseInMemory": true
    },
    "Logging": {
      "MinimumLevel": "Information",
      "FilePath": "logs/veiculo-api-.log",
      "EnableConsole": true,
      "EnableFile": true
    },
    "Swagger": {
      "Enabled": true,
      "Title": "Veículo API",
      "Version": "v1"
    }
  }
}
```

## Logging

A aplicação utiliza Serilog para logging estruturado:

- Logs no console com formato legível
- Logs em arquivo com rotação diária em `logs/veiculo-api-{data}.log`
- Logging automático de requisições HTTP
- `ILogger<T>` injetado em handlers, repositories e behaviors

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core (InMemory)
- MediatR (CQRS)
- FluentValidation
- Serilog (Logging estruturado)
- Swagger/OpenAPI
