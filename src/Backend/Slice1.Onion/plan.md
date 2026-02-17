# Implementation Plan - Slice 1 (Onion Architecture + CQRS)

## Goal
Manage Products using Onion Architecture and CQRS pattern (without MediatR).

## Current Implementation
- [x] **Domain Layer**
    - [x] `Product` entity (Id, Name, Price)
- [x] **Application Layer (CQRS)**
    - [x] `GetProductsQuery` and `GetProductsHandler`
    - [x] `GetProductByIdQuery` and `GetProductByIdHandler`
    - [x] `CreateProductCommand` and `CreateProductHandler`
- [x] **Infrastructure Layer**
    - [x] `Slice1DbContext` (EF Core)
    - [x] Database Migrations (Initial)
- [x] **Endpoints**
    - [x] `ProductEndpoints` class
    - [x] GET /api/slice1/products
    - [x] GET /api/slice1/products/{id}
    - [x] POST /api/slice1/products
- [x] **Module Registration**
    - [x] `Slice1Module` (DI and Endpoint mapping)

## Future Features / To Do
- [ ] **Update Product**
    - [ ] Create `UpdateProductCommand`
    - [ ] Create `UpdateProductHandler`
    - [ ] Add PUT endpoint
- [ ] **Delete Product**
    - [ ] Create `DeleteProductCommand`
    - [ ] Create `DeleteProductHandler`
    - [ ] Add DELETE endpoint
- [ ] **Validation**
    - [ ] Add validation pipeline (e.g., FluentValidation)
