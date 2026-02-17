# DotnetVS

## Overview
This solution is a .NET 10.0 implementation following the Vertical Slice Architecture with a modular monolith approach.

## Structure
- `src/Backend/Host.Api`: The main composition root and API host.
- `src/Backend/Slice1.Onion`: Slice 1 implementation (Onion Architecture + CQRS + SQL + EF Core).
  - Domain: `Product` entity.
  - Application: CQRS Handlers (`CreateProductHandler`, `GetProductsHandler`...), Commands, and Queries.
  - Infrastructure: `Slice1DbContext` (EF Core).
  - Endpoints: `/api/slice1/products` (defined in `Endpoints/ProductEndpoints.cs`).
- `src/Backend/Slice2.Services`: Slice 2 implementation (External API Integration).
  - Models: `ExternalTodo`.
  - Services: `JsonPlaceholderClient` (Typed HttpClient).
  - Endpoints: `/api/slice2/todos` (defined in `Endpoints/TodoEndpoints.cs`).
- `src/Backend/Slice3.Repository`: Slice 3 implementation (Repository Pattern + EF Core).
  - Domain: `Customer` entity.
  - Data: `Slice3DbContext`.
  - Repositories: `ICustomerRepository` and `CustomerRepository`.
  - Endpoints: `/api/slice3/customers` (defined in `Endpoints/CustomerEndpoints.cs`).
- `src/Frontend/BlazorWasm.Ui`: Blazor WebAssembly frontend.
- `tests/Backend`: Unit and integration tests for backend slices.
- `infra/bicep`: Infrastructure as Code (Bicep) for Azure deployment.
  - `main.bicep`: Entry point.
  - `modules/`: Contains `containerApp`, `containerRegistry`, `containerAppEnv`, `staticWebApp`, `sql`, and `logAnalytics` modules.
- `pipelines`: CI/CD pipeline templates.
  - `ado/`: Azure DevOps pipelines (`azure-pipelines.yml`, `templates/`).
  - `github/workflows/`: GitHub Actions workflows (`main.yml`, `build-backend.yml`, etc.).
- `pipelines`: CI/CD pipeline templates.

## Operational Guides
See [RUNBOOK.md](RUNBOOK.md) for detailed guides on:
- Adding new slices
- Managing database migrations
- Running with Docker
- Deployment instructions

## Build and Run

### Prerequisites
- .NET 10.0 SDK (version 10.0.101 or later).
- Check `global.json` for the exact SDK version pinned.
- Docker (optional, for containerized execution).

### Build Solution
```bash
dotnet build
```

### Run API
```bash
cd src/Backend/Host.Api
dotnet run
```
The API will be available at http://localhost:5000 (or similar port).
Health check endpoint: `/health`
OpenAPI document: `/openapi/v1.json` (in Development environment)

### Run Tests
```bash
dotnet test
```

