using System.ComponentModel.DataAnnotations;
using EmployeeDepartmentManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDepartmentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IJwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    public record LoginRequest(
        [Required] string Username,
        [Required] string Password);

    public record LoginResponse(string Token, string Role);

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Demo credential check for training purposes; never hardcode production credentials.
        var role = (request.Username.ToLowerInvariant(), request.Password) switch
        {
            ("admin", "AdminPassword123!") => "Admin",
            ("viewer", "ViewerPassword123!") => "Viewer",
            _ => null
        };

        if (role is null)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var token = _jwtTokenService.GenerateToken(request.Username, role);
        return Ok(new LoginResponse(token, role));
    }
}
