# EmployeePlayground

A minimal ASP.NET Core Web API that retrieves an employee and their full subordinate tree, returning nested JSON.

## Prerequisites

- [.NET 10 SDK](https://dot.net/download)
- [Docker](https://www.docker.com/) — any runtime that supports Linux containers (Docker Desktop, Rancher, Podman, etc.)

> Aspire automatically spins up a SQL Server 2022 container, so no manual database setup is needed.

## Getting Started

```bash
cd EmployeePlayground.AppHost
dotnet run
```

That's it. Aspire will:

1. Pull and start a **SQL Server 2022** Docker container
2. Launch the **API** project
3. Run **EF Core migrations** automatically
4. **Seed 1,000,000 employees** on first run
5. Open the **Aspire Dashboard** in your browser

From the Aspire Dashboard, click the API endpoint to find the base URL, then try:

```
GET /employee/1        → root employee with full subordinate tree
GET /employee/5        → employee 5 and their subtree
GET /employee/9999999  → 404 Not Found
```

API docs (Scalar) are available at `/scalar/v1`.