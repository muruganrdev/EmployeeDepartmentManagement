# Day 09: EF Core and Database Integration

## Persistence & Query Design
- **`AppDbContext`**: Configures `DepartmentRecord` (1) <-> `EmployeeRecord` (*) with `DeleteBehavior.Restrict`, unique indexes on `Email` and `Department.Code`, and `decimal(18,2)` precision on `BaseSalary`.
- **Database**: Connected to **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB` → `EmployeeDepartmentManagementDb`) via `Microsoft.EntityFrameworkCore.SqlServer`.
- **Tracking vs `AsNoTracking()`**: Read-only queries (`GetPagedAsync`, `GetAllAsync`, `EmailExistsAsync`) use `.AsNoTracking()` to avoid change-tracker overhead.
- **Eager Loading**: `.Include(e => e.Department)` loads related department data in a single SQL `JOIN`, preventing the N+1 problem.
- **Filtering, Sorting & Pagination**: Executed in SQL via `IQueryable` (`Where`, `OrderBy`, `Skip`, `Take`).

## Database Setup / Migrations
```bash
dotnet ef migrations add InitialCreate --project src/EmployeeDepartmentManagement.Infrastructure --startup-project src/EmployeeDepartmentManagement.Api
dotnet ef database update --project src/EmployeeDepartmentManagement.Infrastructure --startup-project src/EmployeeDepartmentManagement.Api
```
*(The API also calls `dbContext.Database.EnsureCreated()` on startup for local SQL Server LocalDB convenience.)*

## Interview Practice
1. **EF Core vs Dapper?**
   EF Core is a full ORM with change tracking, LINQ-to-SQL, and migrations. Dapper is a lightweight micro-ORM for raw SQL with minimal overhead.
2. **What causes the N+1 problem?**
   Loading N parent rows and lazily querying child rows one-by-one in a loop. Fixed by eager loading (`Include`) or projection (`Select`).
3. **Tracking vs no-tracking?**
   Tracking caches entity snapshots for `SaveChanges()`. `AsNoTracking()` skips snapshot tracking for faster read-only queries.
