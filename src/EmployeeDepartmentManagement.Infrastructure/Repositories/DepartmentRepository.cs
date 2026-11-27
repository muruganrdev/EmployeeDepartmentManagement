using EmployeeDepartmentManagement.Infrastructure.Data;
using EmployeeDepartmentManagement.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDepartmentManagement.Infrastructure.Repositories;

public interface IDepartmentRepository
{
    Task<IReadOnlyList<DepartmentRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DepartmentRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    Task<DepartmentRecord> AddAsync(DepartmentRecord department, CancellationToken cancellationToken = default);
    Task UpdateAsync(DepartmentRecord department, CancellationToken cancellationToken = default);
    Task DeleteAsync(DepartmentRecord department, CancellationToken cancellationToken = default);
}

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _dbContext;

    public DepartmentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<DepartmentRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Departments
            .AsNoTracking()
            .Include(d => d.Employees)
            .OrderBy(d => d.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<DepartmentRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Departments.AsNoTracking().AnyAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToLower();
        return await _dbContext.Departments.AsNoTracking().AnyAsync(d => d.Code.ToLower() == normalized, cancellationToken);
    }

    public async Task<DepartmentRecord> AddAsync(DepartmentRecord department, CancellationToken cancellationToken = default)
    {
        _dbContext.Departments.Add(department);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return department;
    }

    public async Task UpdateAsync(DepartmentRecord department, CancellationToken cancellationToken = default)
    {
        _dbContext.Departments.Update(department);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(DepartmentRecord department, CancellationToken cancellationToken = default)
    {
        _dbContext.Departments.Remove(department);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
