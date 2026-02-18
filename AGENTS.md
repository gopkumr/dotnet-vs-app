# Priority Guidelines

Code for this repository:

1. **Version Compatibility**: Strictly adhere to **.NET 10.0**. Do not suggest features compatible only with older versions or speculative future versions unless explicitly pinned in `global.json`.
2. **Architecture Consistency**: Follow the **Vertical Slice Architecture** pattern.
   - **Slice 1**: Onion Architecture + CQRS (Manual, no MediatR).
   - **Slice 2**: External Service Integration (Typed HttpClient).
   - **Slice 3**: Repository Pattern.
   - **Frontend**: Blazor WebAssembly.
3. **Cross-Slice Dependencies**: Slices must not reference each other directly. Shared logic goes into a shared kernel project.
4. **Shared Kernel**: Only common utilities, infrastructure (such as ICommands, IQuery, IHandlers), DTOs and interfaces for cross-slice communication and components that are truly cross-cutting should be placed here. Avoid putting slice-specific logic in the shared kernel. The shared kernel also contains anti-corruption layers for external services and shared infrastructure concerns.
5. **Code Quality**: Prioritize readability, strict typing, and separation of concerns.

## Technology Stack & Versions

- **Framework**: .NET 10.0 (Preview/Latest)
- **Language**: C# 13 / 14 (depending on preview availability)
- **Database**: SQL Server (EF Core)
- **Frontend**: Blazor WebAssembly
- **Infrastructure**: Azure Bicep
- **Testing**: xUnit

## Codebase Patterns & Standards

### Vertical Slices
- **Folder Structure**: `src/Backend/SliceX.Name/`
- **Module Registration**: Each slice has a static `SliceXModule` class with `AddSliceX` (DI) and `MapSliceXEndpoints`.
- **Endpoints**: Defined in `Endpoints/NameEndpoints.cs`. Use `MapGroup` (Minimal APIs).

### Shared Kernel
- **Location**: `src/Backend/SharedKernel/`
- **Purpose**: Contains common utilities, infrastructure interfaces (`ICommand`, `IQuery`, `ICommandHandler`, `IQueryHandler`), shared DTOs, and cross-cutting concerns.
- **Rules**:
  - **No Slice Logic**: Must not contain business logic specific to any slice.
  - **No Slice Dependencies**: Must not reference any Slice project.
  - **Usage**: Referenced by Backend Slices for infrastructure abstractions and shared contracts.

### Data Access
- **EF Core**: Each slice (if persisting data) has its own `DbContext`.
- **Migrations**: Managed per slice.

### CQRS (Slice 1 Specific)
- **Commands/Queries**: Record types in `Application/Features/FeatureName/Commands|Queries`.
- **Handlers**: Classes implementing `Handle` methods. Pure DI injection, no Mediator library.

### Frontend (Blazor)
- **State**: component-level state preferred for this simple app.
- **API Client**: Typed `HttpClient` or strictly typed JSON helpers.
- **Models**: Replicated from Backend DTOs (shared library pattern not currently used to demonstrate decoupling).

## Code Generation Rules

### C# / .NET
- Use `file-scoped namespaces`.
- Use `global usings` where established.
- Use `record` types for DTOs and immutable data.
- Use `minimal APIs` (`app.MapGet`, `app.MapPost`).
- **Async/Await**: Always use async IO.

### Bicep
- Modularize resources (one file per resource type in `infra/bicep/modules`).
- Use explicit dependencies where inference is weak.
- Use standard Azure naming conventions parameters.

### Tests
- **Framework**: xUnit.
- **Naming**: `MethodName_StateUnder_ExpectedBehavior`.

## Documentation
- **Swagger**: Ensure all endpoints have `.WithTags()` and `.WithName()`.
- **XML Docs**: Not strictly required for internal slice logic, but good for public APIs.

## Prohibited Patterns
- **Do NOT** use Controllers (unless explicitly asked).
- **Do NOT** add `MediatR` (use manual dispatch as implemented in Slice 1).
- **Do NOT** mix slice contexts (e.g., Slice 1 DbContext cannot query Slice 3 tables).


# Workspace agents and review instructions

##  When I ask for a code review, PR review, or feedback on a diff, prefer using the `code-reviewer` custom agent defined in `.github/agents/code-review.agent.md`.
- Focus reviews on:
  - Readability and maintainability.
  - Consistency with existing architecture and patterns.
  - Test coverage and quality.
  - Modernization of .NET and C# code where appropriate, without changing behavior.
- If I mention “modernize this code” or “improve the design”, prioritize refactoring suggestions and architectural improvements over tiny style changes.
- If I say “quick review” or “light review”, only highlight the top 3 issues or suggestions.

## When I am working inside a slice (for example `slices/<name>/`), prefer the `slice-developer` agent.

- Always read the local `plan.md` in the slice directory before implementing changes.
- Treat `.github/copilot-instructions.md` and `.github/instructions/*.instructions.md` as global rules.
- Keep changes tightly scoped to the current slice unless the plan explicitly instructs otherwise.