using System.ComponentModel.DataAnnotations;

namespace EmployeeDepartmentManagement.Api.DTOs;

public record DepartmentResponseDto(
    int Id,
    string Name,
    string Code,
    int EmployeeCount);

public class CreateDepartmentRequestDto
{
    [Required(ErrorMessage = "Department name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department code is required.")]
    [StringLength(10, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;
}

public class UpdateDepartmentRequestDto
{
    [Required(ErrorMessage = "Department name is required.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department code is required.")]
    [StringLength(10, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;
}
