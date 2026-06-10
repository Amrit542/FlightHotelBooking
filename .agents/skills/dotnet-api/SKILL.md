---
name: dotnet-api-skill
description: Use this skill when working on ASP.NET Core Web API projects using clean architecture      and Entity Framework Core with a focus on best practices.
---

# ASP.NET Core API Guidelines

Use: 
- .NET 9
- Clean Architecture
- Entity Framework Core with SQL Server 
- Dependency Injection
- xUnit for testing
- AutoMapper for object mapping

## Architecture Guideline

### Clean Architecture Layer


- **Domain**
  - Entities
  - Value Objects
  - Enums
  - Domain Events
  - Repository interfaces (only abstractions)
  - No external dependencies


- **Application**
  - Business Logic
  - CQRS (Commands and Queries)
  - Interfaces (repositories, services)
  - DTOs
  - Validators (FluentValidation)

- **Infrastructure**
  - Entity Framework Core implementation
  - Database context
  - Repository implementations
  - External services 


- **API**
  - Controllers / Minimal APIs
  - Middleware
  - Filters
  - Dependency injection wiring


---

## Design Patterns & Practices
- SOLID principles must be followed
- Use Repository and Unit of Work patterns for data access (avoid over-abstraction)
- Avoid business logic in controllers
- Use MediatR for decoupling request handling
- Prefer constructor injection
- Soft deletes (if needed)
- Separate configuration classes per entity
---


## Error Handling

- Global exception handling middleware
- Standardized API response format.

---

## Mapping

- Use AutoMapper
- Create Profiles for mapping
- Avoid manual mapping unless performance-critical

---

## Validation

- Use **FluentValidation**
- Validate:
  - Commands
  - DTOs
- Integrate validation pipeline with MediatR

---
## Naming:
- Interfaces start with I
- Async methods end with Async
- Use PascalCase for classes and methods
- Use camelCase for variables and parameters
- Dto

---
## Documentation

- Use Swagger / OpenAPI
- Document all endpoints with:
- Request/response examples
- Status codes

---
## Code Quality

- Use nullable reference types
- Enable analyzers and warnings
- Write clean, readable code
- Avoid magic strings and numbers
- Prefer immutability where possible