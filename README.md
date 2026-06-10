# Hisaab

> **हिसाब** — *settle accounts, faster.*

A multi-tenant SaaS for freelancers and small businesses to manage clients, invoices, payments, and recurring billing. Built end-to-end on .NET 10 as a portfolio project for a Tier S/A backend job switch (target: Jan 2027).

## Status

**Week 1, Day 1 (Jun 10, 2026)** — Project bootstrap + Web API scaffold.

```
GET / -> { name: "Hisaab API", version: "0.1.0", status: "alive" }
```

This week's feature: **Sign up / Login (JWT)** — by Tue Jun 16.

## Run

```bash
cd src/Hisaab.Api
dotnet run
# then open http://localhost:5026/
```

## Structure

```
Hisaab.sln
└── src/
    └── Hisaab.Api/
        ├── Domain/
        │   ├── Entities/      ← Tenant, User, Client, Invoice
        │   └── Enums/         ← Plan, Role, InvoiceStatus
        └── Program.cs
```

Solution starts as a single Web API project. Clean Architecture refactor (split Domain / Application / Infrastructure into separate projects) lands in Week 9 — once we have a working monolith to extract from.

## Planned stack

| Layer | Tools |
|-------|-------|
| API | ASP.NET Core 10, JWT bearer auth, FluentValidation, AutoMapper |
| Persistence | EF Core 10, SQL Server / Azure SQL, RowVersion concurrency |
| Patterns | Clean Architecture, CQRS (MediatR), Repository / Unit of Work |
| Background | Hangfire — recurring invoices, payment reminders |
| Caching | Redis (Azure Cache for Redis) |
| Messaging | RabbitMQ — email + webhook delivery via queue |
| Output | QuestPDF (invoice PDFs), SendGrid (email), Razorpay (payments) |
| Infra | Azure App Service + Blob + Key Vault + Application Insights, GitHub Actions CI/CD, Docker |
| Tests | xUnit + Moq + FluentAssertions + Testcontainers, 80%+ coverage target |

## Roadmap (7 months · feature-driven)

See [`PLAN-2026-2027.md`](../../CDP%202026%20-%2027/.claude/PLAN-2026-2027.md) in the planning folder for the full week-by-week breakdown. Phase summary:

| Phase | Weeks | What ships |
|-------|-------|------------|
| 1 — Foundation | Jun 10 – Jul 7 | Auth + Tenant + Client + Catalog CRUD |
| 2 — Core invoicing | Jul 8 – Aug 4 | Invoice CRUD + per-tenant numbering + lifecycle + RBAC |
| 3 — Senior signal | Aug 5 – Sep 1 | Clean Arch refactor + CQRS + tests (60%) |
| ⚡ Sep Leave Sprint | Sep 1 – 15 | PDF + Email + **LIVE on Azure** |
| 4 — Production | Sep 16 – Oct 13 | Razorpay + Recurring + Redis + RabbitMQ |
| 5 — Polish | Oct 14 – Nov 10 | Multi-currency + audit logs + final docs |

**Sep 15 goal:** `hisaab.kuldipdevgit.com` LIVE with public demo account.

## Key design choices (so far)

- **Multi-tenancy:** shared DB + `TenantId` discriminator (EF Core global query filter, planned W2)
- **Domain entities:** required-field constructors, computed totals, state-machine-controlled invoice lifecycle
- **PII safety:** `ToString()` exposes identifiers only; explicit `ToDebugString()` for diagnostics
- **Single project to start:** monolith first, extract to Clean Arch layers in Week 9 — refactor with a working app teaches the *why*, not just the *what*

## Hard problems (interview ammo)

These are deliberately built into the roadmap so each one gives you a concrete story:

1. **Per-tenant invoice numbering** without global locks (W6) → atomic counter table
2. **Multi-tenant isolation** — what if EF filter is forgotten? (W2)
3. **Idempotent webhook handler** — Razorpay can fire the same event twice (W16)
4. **Cache invalidation** when an invoice updates (W18)
5. **Recurring billing scheduler** — timezone + month-end edge cases (W17)
6. **Webhook retry strategy** — exponential backoff + dead letter queue (W19)

## License

Private portfolio project — not licensed for reuse.
