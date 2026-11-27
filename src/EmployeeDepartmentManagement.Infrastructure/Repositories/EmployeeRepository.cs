using EmployeeDepartmentManagement.Infrastructure.Data;
using EmployeeDepartmentManagement.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDepartmentManagement.Infrastructure.Repositories;

public interface IEmployeeRepository
{
    Task<(IReadOnlyList<EmployeeRecord> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int? departmentId,
        string? sortBy,
        bool descending,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<EmployeeRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<EmployeeRecord> AddAsync(EmployeeRecord employee, CancellationToken cancellationToken = default);
    Task UpdateAsync(EmployeeRecord employee, CancellationToken cancellationToken = default);
    Task DeleteAsync(EmployeeRecord employee, CancellationToken cancellationToken = default);
}

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _dbContext;

    public EmployeeRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<EmployeeRecord> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int? departmentId,
        string? sortBy,
        bool descending,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<EmployeeRecord> query = _dbContext.Employees
            .AsNoTracking()
            .Include(e => e.Department);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(term) ||
                e.LastName.ToLower().Contains(term) ||
                e.Email.ToLower().Contains(term));
        }

        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        }

        query = (sortBy?.ToLowerInvariant(), descending) switch
        {
            ("name", false) => query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName),
            ("name", true) => query.OrderByDescending(e => e.LastName).ThenByDescending(e => e.FirstName),
            ("salary", false) => query.OrderBy(e => e.BaseSalary),
            ("salary", true) => query.OrderByDescending(e => e.BaseSalary),
            (_, true) => query.OrderByDescending(e => e.Id),
            _ => query.OrderBy(e => e.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<EmployeeRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLower();
        return await _dbContext.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Email.ToLower() == normalized && (!excludeId.HasValue || e.Id != excludeId.Value), cancellationToken);
    }

    public async Task<EmployeeRecord> AddAsync(EmployeeRecord employee, CancellationToken cancellationToken = default)
    {
        _dbContext.Employees.Add(employee);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _dbContext.Entry(employee).Reference(e => e.Department).LoadAsync(cancellationToken);
        return employee;
    }

    public async Task UpdateAsync(EmployeeRecord employee, CancellationToken cancellationToken = default)
    {
        _dbContext.Employees.Update(employee);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(EmployeeRecord employee, CancellationToken cancellationToken = default)
    {
        _dbContext.Employees.Remove(employee);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
