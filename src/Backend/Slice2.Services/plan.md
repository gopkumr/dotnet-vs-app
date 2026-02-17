# Implementation Plan - Slice 2 (External Service Integration)

## Goal
Integration with external Todo service using simple Service pattern.

## Current Implementation
- [x] **Models**
    - [x] `ExternalTodo` record (Immutable)
- [x] **Services**
    - [x] `JsonPlaceholderClient` (Typed HttpClient)
    - [x] `GetTodosAsync` method
    - [x] `GetTodoByIdAsync` method
- [x] **Endpoints**
    - [x] `TodoEndpoints` class
    - [x] GET /api/slice2/todos
    - [x] GET /api/slice2/todos/{id}
- [x] **Module Registration**
    - [x] `Slice2Module` (HttpClient registration)

## Future Features / To Do
- [ ] **Resilience**
    - [ ] Add Polly policies (Retry, Circuit Breaker)
- [ ] **Caching**
    - [ ] Implement caching for external API responses
- [ ] **Additional Data**
    - [ ] Fetch Users from external API
