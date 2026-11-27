using EmployeeDepartmentManagement.Api.DTOs;
using EmployeeDepartmentManagement.Infrastructure.Entities;
using EmployeeDepartmentManagement.Infrastructure.Repositories;

namespace EmployeeDepartmentManagement.Api.Services;

public interface IDepartmentAppService
{
    Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DepartmentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DepartmentResponseDto> CreateAsync(CreateDepartmentRequestDto request, CancellationToken cancellationToken = default);
    Task<DepartmentResponseDto> UpdateAsync(int id, UpdateDepartmentRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public class DepartmentAppService : IDepartmentAppService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentAppService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IReadOnlyList<DepartmentResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var departments = await _departmentRepository.GetAllAsync(cancellationToken);
        return departments.Select(MapToDto).ToList();
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository.GetByIdAsync(id, cancellationToken);
        return department is null ? null : MapToDto(department);
    }

    public async Task<DepartmentResponseDto> CreateAsync(CreateDepartmentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await _departmentRepository.CodeExistsAsync(request.Code, cancellationToken))
        {
            throw new InvalidOperationException($"Department code '{request.Code}' already exists.");
        }

        var entity = new DepartmentRecord
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim().ToUpperInvariant()
        };

        var created = await _departmentRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    public async Task<DepartmentResponseDto> UpdateAsync(int id, UpdateDepartmentRequestDto request, CancellationToken cancellationToken = default)
    {
        var existing = await _departmentRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Department with ID {id} was not found.");

        existing.Name = request.Name.Trim();
        existing.Code = request.Code.Trim().ToUpperInvariant();

        await _departmentRepository.UpdateAsync(existing, cancellationToken);
        return MapToDto(existing);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _departmentRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Department with ID {id} was not found.");

        if (existing.Employees.Count > 0)
        {
            throw new InvalidOperationException("Cannot delete a department that still has assigned employees.");
        }

        await _departmentRepository.DeleteAsync(existing, cancellationToken);
    }

    private static DepartmentResponseDto MapToDto(DepartmentRecord d) => new(
        d.Id,
        d.Name,
        d.Code,
        d.Employees.Count);
}
