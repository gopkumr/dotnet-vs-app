# Copilot build instructions (MUST FOLLOW)

## Goal
Generate a solution containing:
1) Slice 1: Onion Architecture + CQRS + SQL DB + EF Core
2) Slice 2: Simple endpoints + models + service that calls external APIs
3) Slice 3: Simple endpoints + models + repository + EF Core
4) UI: Blazor WASM that calls the backend API

Also:
- Infrastructure: Bicep to deploy backend to Azure Container Apps and frontend to Azure Static Web Apps, including all required resources.
- Pipelines: Azure DevOps YAML + GitHub Actions YAML, each with two templates: build and deploy.

## Global rules
- Use .NET target framework: net10.0 (if not available, use latest preview + global.json) but DO NOT silently downgrade without writing a note in README.
- Prefer Minimal APIs for endpoints unless Onion slice requires controllers.
- Endpoints must be defined in separate classes in `Endpoints` folder for each slice.
- Slice 1 must use CQRS pattern (Handlers, Commands, Queries) without Mediator.
- Use OpenAPI/Swagger in Host.Api.
- Add health endpoints in Host.Api.
- Every slice must be independently testable (unit tests where reasonable).
- Do not invent functional behavior; take it from docs/requirements.md. If missing, scaffold with TODO markers.

## Repo structure
- /src/Backend contains slice projects and Host.Api
- /src/Frontend contains BlazorWasm.Ui
- /infra/bicep contains deployment IaC
- /pipelines contains templates for ADO and GitHub Actions

## Stepwise generation rule
STOP after each step and wait for user confirmation.

Steps:
1) Create solution + projects + references + baseline build
2) Implement Slice 1 (Onion + CQRS + EF + migrations skeleton)
3) Implement Slice 2 (External API service + typed HttpClient + endpoints)
4) Implement Slice 3 (EF repo + endpoints)
5) Wire Host.Api composition root for all slices
6) Implement Blazor WASM UI with API client
7) Add Bicep infra (Container Apps + Static Web Apps + supporting resources)
8) Add pipelines (ADO + GH Actions) with build/deploy templates
9) Polish: docs, runbooks, local dev (docker compose optional)

At the end of each step:
- Summarize files created/changed
- Provide commands to build/test
- WAIT for explicit user message: "confirmed"
