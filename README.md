# FinEdge Portal — Enterprise Banking & Loan Servicing Platform

A full-stack enterprise loan origination and servicing platform built with **C# / .NET 8 (ASP.NET Core Web API)**, **Entity Framework Core**, **Angular 17 (TypeScript)**, and **SQL Server**.

## Architecture

```mermaid
flowchart LR
    UI[Angular 17 + TypeScript UI] -->|REST + JWT Bearer| API[ASP.NET Core 8 Web API]
    API --> SVC[Application Services - SOLID / DI]
    SVC --> REPO[Repository & Unit of Work]
    REPO --> EF[Entity Framework Core]
    EF --> SQL[(SQL Server / In-Memory Dev)]
```

## Key Engineering Highlights
- **Clean Architecture & SOLID (`backend/FinEdge.Api/`):** Separates `Domain` entities, `Application` interfaces/DTOs/services, `Infrastructure` EF Core `DbContext` + Repository/Unit of Work, and RESTful `Controllers`.
- **SQL Server Design (`sql/init_schema.sql`):** Normalized schema with covering non-clustered indexes (`IX_LoanApplications_Status_CreatedAt`), scalar EMI function (`dbo.fn_CalculateMonthlyEmi`), and portfolio aggregation stored procedure (`dbo.usp_GetPortfolioSummary`).
- **Role-Based JWT Security (`Controllers/AuthController.cs`, `LoansController.cs`):** HMAC-SHA256 JWT token issuance with `[Authorize(Roles = "Underwriter,Admin")]` protection on loan approval endpoints.
- **Angular 17 Standalone UI (`frontend/`):** Reactive Forms loan origination workflow, typed REST services, functional `CanActivateFn` route guard, and portfolio summary cards.
- **xUnit Tests & Dual CI/CD:** Automated xUnit tests (`backend/FinEdge.Tests/`) wired into both GitHub Actions (`.github/workflows/ci.yml`) and Azure DevOps (`azure-pipelines.yml`).

## Quickstart

### Backend (.NET 8)
```bash
dotnet restore backend/FinEdge.sln
dotnet test backend/FinEdge.sln
dotnet run --project backend/FinEdge.Api --urls http://localhost:5000
```
- Swagger UI: `http://localhost:5000/swagger`
- Health check: `http://localhost:5000/health`

### Frontend (Angular 17)
```bash
cd frontend
npm install
npm start
```
- Web app: `http://localhost:4200`

### Full Stack with SQL Server (Docker Compose)
```bash
docker compose up --build
```
Then initialize SQL Server stored procedures and indexes using `sql/init_schema.sql`.
