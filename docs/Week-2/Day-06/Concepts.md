# Day 06: ASP.NET Core and REST API Basics

## Core Topics Covered
- **HTTP Request/Response & REST Conventions**: Resource-oriented URIs (`/api/employees`, `/api/departments`), stateless requests, standard HTTP verbs (`GET`, `POST`, `PUT`, `DELETE`).
- **Controllers, Routing & Action Methods**: `[ApiController]`, `[Route("api/[controller]")]`, attribute routing (`[HttpGet("{id:int}")]`).
- **Model Binding, DTOs & JSON Serialization**: Separate Request/Response DTOs (`CreateEmployeeRequestDto`, `EmployeeResponseDto`) decoupling API contracts from domain entities.
- **Swagger / OpenAPI**: Configured via `Swashbuckle.AspNetCore` with JWT Bearer security definition.

## Status-Code Table
| Status Code | Meaning | When Used in This API |
|---|---|---|
| `200 OK` | Success with body | `GET` list/by-id, `PUT` update |
| `201 Created` | Resource created | `POST /api/employees`, `POST /api/departments` (with `Location` header) |
| `204 No Content` | Success without body | `DELETE /api/employees/{id}` |
| `400 Bad Request` | Validation/input error | Invalid DTO fields (`[ApiController]` automatic `ValidationProblemDetails`) |
| `401 Unauthorized` | Missing/invalid credentials | Calling protected endpoint without valid JWT |
| `403 Forbidden` | Authenticated but lacks role/policy | `Viewer` role calling `Admin`-only `POST`/`DELETE` |
| `404 Not Found` | Resource does not exist | `GET`/`PUT`/`DELETE` for unknown `id` |
| `500 Internal Server Error` | Unhandled server exception | Handled centrally by `GlobalExceptionMiddleware` (`ProblemDetails`) |

## Interview Practice
1. **What happens when a request reaches the API?**
   Kestrel receives the HTTP request -> constructs `HttpContext` -> passes it through the middleware pipeline (Exception handling, HTTPS redirection, Request logging, Authentication, Authorization) -> Endpoint Routing matches the controller action -> Model Binding & Validation run -> Action executes -> Result is serialized to JSON and sent back through middleware.
2. **PUT vs PATCH?**
   `PUT` replaces the entire resource (idempotent); `PATCH` applies a partial update to specific fields.
3. **When would you return 201, 400, 404, or 204?**
   `201` on resource creation (`CreatedAtAction`); `400` on invalid client input; `404` when the target resource ID does not exist; `204` on successful `DELETE` (or `PUT` with no response body).
