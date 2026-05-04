using Microsoft.AspNetCore.Mvc;
using SecureVault.Services;

namespace SecureVault.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProfile(int id)
    {
        var profile = await _userService.GetProfileAsync(id);

        if (profile is null)
            return NotFound(new { message = "User not found." });

        return Ok(profile);
    }
}
