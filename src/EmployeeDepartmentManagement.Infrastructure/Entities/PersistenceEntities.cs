namespace EmployeeDepartmentManagement.Infrastructure.Entities;

public class DepartmentRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public ICollection<EmployeeRecord> Employees { get; set; } = new List<EmployeeRecord>();
}

public class EmployeeRecord
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = "FullTime";
    public decimal BaseSalary { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    public int DepartmentId { get; set; }
    public DepartmentRecord? Department { get; set; }
}
