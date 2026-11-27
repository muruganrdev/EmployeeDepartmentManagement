using EmployeeDepartmentManagement.Api.DTOs;
using EmployeeDepartmentManagement.Infrastructure.Entities;
using EmployeeDepartmentManagement.Infrastructure.Repositories;

namespace EmployeeDepartmentManagement.Api.Services;

public interface IEmployeeAppService
{
    Task<PagedResultDto<EmployeeResponseDto>> GetEmployeesAsync(EmployeeQueryParameters query, CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeRequestDto request, CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public class EmployeeAppService : IEmployeeAppService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ISystemClock _clock;

    public EmployeeAppService(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        ISystemClock clock)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _clock = clock;
    }

    public async Task<PagedResultDto<EmployeeResponseDto>> GetEmployeesAsync(
        EmployeeQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var (items, totalCount) = await _employeeRepository.GetPagedAsync(
            query.Search,
            query.DepartmentId,
            query.SortBy,
            query.Descending,
            page,
            pageSize,
            cancellationToken);

        var dtos = items.Select(MapToDto).ToList();
        return new PagedResultDto<EmployeeResponseDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        return employee is null ? null : MapToDto(employee);
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken))
        {
            throw new KeyNotFoundException($"Department with ID {request.DepartmentId} was not found.");
        }

        if (await _employeeRepository.EmailExistsAsync(request.Email, null, cancellationToken))
        {
            throw new InvalidOperationException($"An employee with email '{request.Email}' already exists.");
        }

        var entity = new EmployeeRecord
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            EmploymentType = request.EmploymentType,
            BaseSalary = request.BaseSalary,
            DepartmentId = request.DepartmentId,
            HireDate = _clock.UtcNow
        };

        var created = await _employeeRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    public async Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeRequestDto request, CancellationToken cancellationToken = default)
    {
        var existing = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Employee with ID {id} was not found.");

        if (!await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken))
        {
            throw new KeyNotFoundException($"Department with ID {request.DepartmentId} was not found.");
        }

        if (await _employeeRepository.EmailExistsAsync(request.Email, id, cancellationToken))
        {
            throw new InvalidOperationException($"An employee with email '{request.Email}' already exists.");
        }

        existing.FirstName = request.FirstName.Trim();
        existing.LastName = request.LastName.Trim();
        existing.Email = request.Email.Trim();
        existing.BaseSalary = request.BaseSalary;
        existing.DepartmentId = request.DepartmentId;

        await _employeeRepository.UpdateAsync(existing, cancellationToken);
        return MapToDto(existing);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Employee with ID {id} was not found.");

        await _employeeRepository.DeleteAsync(existing, cancellationToken);
    }

    private static EmployeeResponseDto MapToDto(EmployeeRecord e) => new(
        e.Id,
        e.FirstName,
        e.LastName,
        e.Email,
        e.EmploymentType,
        e.BaseSalary,
        e.DepartmentId,
        e.Department?.Name,
        e.HireDate);
}
