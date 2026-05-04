using Microsoft.AspNetCore.Mvc;
using SecureVault.DTOs;
using SecureVault.Services;

namespace SecureVault.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var (success, data, error) = await _authService.LoginAsync(request);

        if (!success)
            return Unauthorized(new { message = error });

        return Ok(data);
    }
}
