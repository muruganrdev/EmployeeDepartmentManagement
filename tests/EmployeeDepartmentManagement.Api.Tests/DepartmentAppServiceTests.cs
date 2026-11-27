using EmployeeDepartmentManagement.Api.DTOs;
using EmployeeDepartmentManagement.Api.Services;
using EmployeeDepartmentManagement.Infrastructure.Entities;
using EmployeeDepartmentManagement.Infrastructure.Repositories;
using Moq;

namespace EmployeeDepartmentManagement.Api.Tests;

public class DepartmentAppServiceTests
{
    private readonly Mock<IDepartmentRepository> _departmentRepoMock = new();
    private readonly DepartmentAppService _sut;

    public DepartmentAppServiceTests()
    {
        _sut = new DepartmentAppService(_departmentRepoMock.Object);
    }

    [Fact]
    public async Task CreateAsync_DuplicateCode_ThrowsInvalidOperationException()
    {
        // Arrange
        var request = new CreateDepartmentRequestDto { Name = "Engineering", Code = "ENG" };
        _departmentRepoMock.Setup(r => r.CodeExistsAsync("ENG", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(request));
    }

    [Fact]
    public async Task DeleteAsync_DepartmentWithEmployees_ThrowsInvalidOperationException()
    {
        // Arrange
        var department = new DepartmentRecord
        {
            Id = 1,
            Name = "Engineering",
            Code = "ENG",
            Employees = new List<EmployeeRecord> { new() { Id = 1, FirstName = "Asha" } }
        };
        _departmentRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(department);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.DeleteAsync(1));
    }
}
