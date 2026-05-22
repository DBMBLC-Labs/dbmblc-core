# SaaS Business Platform API

Production-style ASP.NET Core API scaffold for a reusable SaaS/business platform template.

## Stack

- ASP.NET Core
- Clean Architecture
- Modular monolith structure
- Entity Framework Core
- PostgreSQL
- JWT authentication package installed
- FluentValidation
- MediatR
- Hangfire
- Swagger/OpenAPI

## Projects

- `SaasBusinessPlatform.Api` - HTTP API host and controllers
- `SaasBusinessPlatform.Application` - use cases, validation, interfaces, module boundaries
- `SaasBusinessPlatform.Domain` - entities and business rules
- `SaasBusinessPlatform.Infrastructure` - EF Core, persistence, background jobs, external services

## Run

```powershell
dotnet restore
dotnet build
dotnet run --project src\SaasBusinessPlatform.Api\SaasBusinessPlatform.Api.csproj
```

Health check:

```text
GET /api/health
```

## Notes

This machine currently has the .NET 10 SDK installed, so the scaffold targets `net10.0`. The architecture remains compatible with the ASP.NET Core 8 style described in `project-context.md`.
