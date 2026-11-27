# Day 08: Layered Architecture and Validation

## Architecture Diagram
```mermaid
flowchart TB
    API["EmployeeDepartmentManagement.Api\n(Controllers, DTOs, Middleware, Auth)"] --> APP["Application Services\n(IEmployeeAppService, IDepartmentAppService)"]
    API --> INFRA["EmployeeDepartmentManagement.Infrastructure\n(AppDbContext, EF Core Repositories)"]
    APP --> CORE["EmployeeDepartmentManagement.Core\n(Domain Models, Interfaces)"]
    INFRA --> CORE
```

## Layer Responsibilities
1. **API Layer (`Controllers`, `DTOs`, `Middleware`)**: HTTP routing, model binding, DataAnnotations validation, JWT auth, and mapping exceptions to `ProblemDetails`.
2. **Application / Service Layer (`Services`)**: Business rules (e.g., unique email check, department existence check), DTO <-> Entity mapping, orchestration.
3. **Infrastructure / Data Layer (`Data`, `Repositories`)**: EF Core `AppDbContext`, SQLite persistence, LINQ-to-SQL filtering/sorting/pagination.
4. **Core / Domain Layer (`Models`, `Interfaces`)**: Shared domain entities (`Employee`, `Department`).

## Interview Practice
1. **Repository vs Service?**
   A **Repository** abstracts data access/persistence (CRUD, queries over `DbContext`). A **Service** encapsulates business logic, validation rules, and coordinates one or more repositories.
2. **DTO vs Entity?**
   An **Entity** represents the domain/database model. A **DTO** shapes data for API requests/responses, preventing over-posting and hiding internal fields.
3. **Middleware vs Filters?**
   **Middleware** runs on every HTTP request in the ASP.NET Core pipeline before routing. **Filters** run inside MVC/Controller execution with access to `ActionContext` and model-binding results.
