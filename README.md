# Play.Catalog.Service

Projeto de estudos baseado no curso de **Microsserviços com .NET** da **freeCodeCamp**.

Este serviço é responsável pelo catálogo de itens (`Play.Catalog.Service`), expondo uma API RESTful em **ASP.NET Core** com persistência no **MongoDB** e documentação interativa via **OpenAPI / Swagger UI**.

## Tecnologias utilizadas

- **.NET 10** (`net10.0`)
- **ASP.NET Core Web API**
- **MongoDB** (`MongoDB.Driver` 3.14.1)
- **Microsoft.AspNetCore.OpenApi** + **Swashbuckle.AspNetCore.SwaggerUI**

## Endpoints disponíveis

Base route: `/items`

- `GET /items` — Lista todos os itens cadastrados
- `GET /items/{id}` — Busca um item pelo `Id` (`Guid`)
- `POST /items` — Cria um novo item
- `PUT /items/{id}` — Atualiza um item existente
- `DELETE /items/{id}` — Remove um item pelo `Id`

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Uma instância do **MongoDB** rodando localmente em `mongodb://localhost:27017` (banco `catalog`, coleção `items`)

## Como executar

```bash
cd src/Play.Catalog.Service
dotnet run
```

Em ambiente de desenvolvimento, o Swagger UI fica disponível em `/swagger`.
