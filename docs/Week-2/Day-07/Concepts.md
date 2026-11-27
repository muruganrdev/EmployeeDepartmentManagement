# Day 07: Dependency Injection and Middleware

## Service Lifetimes Registered
- **Singleton** (`AddSingleton<ISystemClock, SystemClock>`): Created once for the application lifetime; stateless/thread-safe.
- **Scoped** (`AddScoped<IEmployeeAppService, EmployeeAppService>`, `AddScoped<IEmployeeRepository, EmployeeRepository>`, `AddDbContext<AppDbContext>`): Created once per HTTP request; ideal for EF Core `DbContext` and unit-of-work.
- **Transient** (`AddTransient<IOperationIdGenerator, OperationIdGenerator>`): Created every time it is requested; lightweight and stateless.

## Request Pipeline Diagram
```mermaid
flowchart LR
    Req["HTTP Request"] --> Ex["GlobalExceptionMiddleware"]
    Ex --> Https["UseHttpsRedirection"]
    Https --> Log["RequestLoggingMiddleware"]
    Log --> AuthN["UseAuthentication (JWT)"]
    AuthN --> AuthZ["UseAuthorization (Roles/Policies)"]
    AuthZ --> Ctrl["MapControllers (Endpoint)"]
    Ctrl --> Resp["HTTP Response"]
```

## Interview Practice
1. **Why use DI?**
   Decouples abstractions from implementations, improves testability (easy mocking), and centralizes lifetime management.
2. **What is a captive dependency?**
   When a longer-lived service (e.g., Singleton) captures a shorter-lived service (e.g., Scoped `DbContext`), keeping it alive beyond its intended scope and causing concurrency/stale-state bugs.
3. **Why does middleware order matter?**
   Exception handling must wrap everything (`UseMiddleware<GlobalExceptionMiddleware>()` first); `UseAuthentication()` must run before `UseAuthorization()` so `HttpContext.User` is populated before policy checks.
