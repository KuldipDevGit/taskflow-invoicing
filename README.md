# TaskFlow Invoicing

Multi-tenant SaaS for small-business invoicing — clients, invoices, payments, recurring billing — built on .NET 10.

## Status

**Week 1, Day 1** — Domain entities sketch in a console app.

## Run

```bash
cd src/TaskFlow.ConsoleSketch
dotnet run
```

## Structure

```
TaskFlow.sln
└── src/
    └── TaskFlow.ConsoleSketch/   ← Day-1 sketch of core entities
        ├── Entities/
        │   ├── Tenant.cs
        │   ├── User.cs
        │   ├── Client.cs
        │   └── Invoice.cs
        └── Program.cs
```

## Planned stack

- **.NET 10** Web API, C# 13
- **EF Core** + SQL Server / Azure SQL
- **MediatR** (CQRS), **FluentValidation**, **AutoMapper**, **Serilog**
- **JWT** auth + refresh tokens
- **Hangfire** (background jobs), **Redis** (caching), **RabbitMQ** (async messaging)
- **QuestPDF** (invoice PDFs), **SendGrid** (email), **Razorpay** (payments)
- **Azure App Service**, **Key Vault**, **Application Insights**
- **GitHub Actions** CI/CD, **Docker**
- **xUnit + Moq + Testcontainers**, 80%+ coverage target

## Roadmap

| Phase | Focus |
|-------|-------|
| Phase 1 | Core: tenant + user + clients + invoices CRUD, JWT auth |
| Phase 2 | Clean Architecture refactor, CQRS, 80% test coverage |
| Phase 3 | PDF generation, email, background jobs, Redis cache, payments |
| Phase 4 | Deploy to Azure, CI/CD, frontend dashboard, docs polish |

## Key design choices (so far)

- **Multi-tenancy:** shared DB + `TenantId` discriminator (EF Core global query filter)
- **Domain entities:** required-field constructors, computed totals, state-machine-controlled invoice lifecycle
- **PII safety:** `ToString()` exposes identifiers only; explicit `ToDebugString()` for diagnostics

## License

Private portfolio project — not yet licensed for reuse.
