# Implementation Plan - Slice 3 (Repository Pattern)

## Goal
Manage Customers using Repository Pattern.

## Current Implementation
- [x] **Domain Layer**
    - [x] `Customer` entity (Id, FullName, Email)
- [x] **Data Access Layer**
    - [x] `ICustomerRepository` interface
    - [x] `CustomerRepository` implementation
    - [x] `Slice3DbContext` (EF Core)
    - [x] Database Migrations (Initial)
- [x] **Endpoints**
    - [x] `CustomerEndpoints` class
    - [x] GET /api/slice3/customers
    - [x] GET /api/slice3/customers/{id}
    - [x] POST /api/slice3/customers
- [x] **Module Registration**
    - [x] `Slice3Module` (DI and Endpoint mapping)

## Future Features / To Do
- [ ] **Update Customer**
    - [ ] Update Repository interface
    - [ ] Add PUT endpoint
- [ ] **Delete Customer**
    - [ ] Update Repository interface
    - [ ] Add DELETE endpoint
- [ ] **Filtering**
    - [ ] Add search by Email
