using EmployeeDepartmentManagement.Api.DTOs;
using EmployeeDepartmentManagement.Api.Services;
using EmployeeDepartmentManagement.Infrastructure.Entities;
using EmployeeDepartmentManagement.Infrastructure.Repositories;
using Moq;

namespace EmployeeDepartmentManagement.Api.Tests;

public class EmployeeAppServiceTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepoMock = new();
    private readonly Mock<IDepartmentRepository> _departmentRepoMock = new();
    private readonly Mock<ISystemClock> _clockMock = new();
    private readonly EmployeeAppService _sut;

    public EmployeeAppServiceTests()
    {
        _clockMock.Setup(c => c.UtcNow).Returns(new DateTime(2026, 11, 27, 0, 0, 0, DateTimeKind.Utc));
        _sut = new EmployeeAppService(_employeeRepoMock.Object, _departmentRepoMock.Object, _clockMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedEmployeeDto()
    {
        // Arrange
        var request = new CreateEmployeeRequestDto
        {
            FirstName = "Asha",
            LastName = "Nair",
            Email = "asha.nair@company.com",
            EmploymentType = "FullTime",
            BaseSalary = 95000,
            DepartmentId = 1
        };

        _departmentRepoMock.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _employeeRepoMock.Setup(r => r.EmailExistsAsync(request.Email, null, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _employeeRepoMock.Setup(r => r.AddAsync(It.IsAny<EmployeeRecord>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmployeeRecord e, CancellationToken _) =>
            {
                e.Id = 10;
                e.Department = new DepartmentRecord { Id = 1, Name = "Engineering", Code = "ENG" };
                return e;
            });

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        Assert.Equal(10, result.Id);
        Assert.Equal("Asha", result.FirstName);
        Assert.Equal("Engineering", result.DepartmentName);
    }

    [Fact]
    public async Task CreateAsync_MissingDepartment_ThrowsKeyNotFoundException()
    {
        // Arrange
        var request = new CreateEmployeeRequestDto { DepartmentId = 99, Email = "test@company.com" };
        _departmentRepoMock.Setup(r => r.ExistsAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        var request = new CreateEmployeeRequestDto { DepartmentId = 1, Email = "dup@company.com" };
        _departmentRepoMock.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _employeeRepoMock.Setup(r => r.EmailExistsAsync(request.Email, null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(request));
    }

    [Fact]
    public async Task GetEmployeesAsync_InvalidPageAndSize_NormalizesPagination()
    {
        // Arrange
        _employeeRepoMock
            .Setup(r => r.GetPagedAsync(null, null, "id", false, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<EmployeeRecord>(), 0));

        // Act
        var result = await _sut.GetEmployeesAsync(new EmployeeQueryParameters(Page: -5, PageSize: 500));

        // Assert
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
    }
}
