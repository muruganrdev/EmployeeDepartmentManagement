using System.ComponentModel.DataAnnotations;

namespace EmployeeDepartmentManagement.Api.DTOs;

public record EmployeeResponseDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string EmploymentType,
    decimal BaseSalary,
    int DepartmentId,
    string? DepartmentName,
    DateTime HireDate);

public class CreateEmployeeRequestDto
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "EmploymentType is required (FullTime or Contract).")]
    [RegularExpression("^(FullTime|Contract)$", ErrorMessage = "EmploymentType must be 'FullTime' or 'Contract'.")]
    public string EmploymentType { get; set; } = "FullTime";

    [Range(1000, 1_000_000, ErrorMessage = "BaseSalary must be between 1,000 and 1,000,000.")]
    public decimal BaseSalary { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "DepartmentId must be a positive integer.")]
    public int DepartmentId { get; set; }
}

public class UpdateEmployeeRequestDto
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1000, 1_000_000)]
    public decimal BaseSalary { get; set; }

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }
}

public record EmployeeQueryParameters(
    string? Search = null,
    int? DepartmentId = null,
    string? SortBy = "id",
    bool Descending = false,
    int Page = 1,
    int PageSize = 10);

public record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
