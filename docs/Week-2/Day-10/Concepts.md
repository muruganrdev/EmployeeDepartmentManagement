# Day 10: API Checkpoint and Security (Gate 2)

## Authentication vs Authorization
- **Authentication (`401 Unauthorized`)**: Verifying *who* the caller is (validating the JWT Bearer signature, issuer, audience, and expiration).
- **Authorization (`403 Forbidden`)**: Verifying *what* an authenticated caller is allowed to do (e.g., `Viewer` role can `GET`, while only `Admin` role can `POST`, `PUT`, `DELETE`).

## Secrets & Configuration
- `appsettings.json` contains only placeholder values (`REPLACE_WITH_USER_SECRET_OR_ENV_VAR_IN_PRODUCTION`).
- For local development, store the signing key using .NET User Secrets or environment variables:
  ```bash
  dotnet user-secrets init --project src/EmployeeDepartmentManagement.Api
  dotnet user-secrets set "Jwt:SecretKey" "your-super-secret-32-char-minimum-key" --project src/EmployeeDepartmentManagement.Api
  ```

## Interview Practice
1. **Authentication vs Authorization?**
   AuthN = identity verification (who are you?); AuthZ = permission check (are you allowed?).
2. **What is a claim?**
   A key-value pair inside a token/identity describing a subject (e.g., `sub`, `name`, `role`).
3. **401 vs 403?**
   `401` = missing/invalid credentials; `403` = valid credentials, but insufficient permissions.
