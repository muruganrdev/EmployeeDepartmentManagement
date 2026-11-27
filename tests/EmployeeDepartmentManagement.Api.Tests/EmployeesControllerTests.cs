using System.Reflection;
using EmployeeDepartmentManagement.Api.Controllers;
using EmployeeDepartmentManagement.Api.DTOs;
using EmployeeDepartmentManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeDepartmentManagement.Api.Tests;

public class EmployeesControllerTests
{
    private readonly Mock<IEmployeeAppService> _serviceMock = new();
    private readonly EmployeesController _sut;

    public EmployeesControllerTests()
    {
        _sut = new EmployeesController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetById_NotFound_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((EmployeeResponseDto?)null);

        // Act
        var result = await _sut.GetById(999, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var dto = new EmployeeResponseDto(1, "Asha", "Nair", "asha@company.com", "FullTime", 95000, 1, "Engineering", DateTime.UtcNow);
        _serviceMock.Setup(s => s.CreateAsync(It.IsAny<CreateEmployeeRequestDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(dto);

        // Act
        var result = await _sut.Create(new CreateEmployeeRequestDto(), CancellationToken.None);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(EmployeesController.GetById), created.ActionName);
    }

    [Fact]
    public void WriteEndpoints_RequireAdminRole()
    {
        var createAuth = typeof(EmployeesController).GetMethod(nameof(EmployeesController.Create))!
            .GetCustomAttribute<AuthorizeAttribute>();
        var deleteAuth = typeof(EmployeesController).GetMethod(nameof(EmployeesController.Delete))!
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(createAuth);
        Assert.Equal("Admin", createAuth!.Roles);
        Assert.NotNull(deleteAuth);
        Assert.Equal("Admin", deleteAuth!.Roles);
    }
}
