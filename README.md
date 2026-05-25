# TaskFlow Invoicing

Multi-tenant SaaS for small-business invoicing. Built as the portfolio project for a .NET career switch (May–Oct 2026).

Full project plan: see [`../CDP 2026 - 27/.claude/PROJECTS/project.md`](../CDP%202026%20-%2027/.claude/PROJECTS/project.md)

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

## Roadmap

| Week | Deliverable |
|------|-------------|
| 1 | Domain entities sketch (this) |
| 2 | LINQ playground with sample data |
| 3 | SQL schema + sample queries |
| 4 | First Web API: Auth + Clients CRUD |

(Full 20-week roadmap in `project.md`.)
