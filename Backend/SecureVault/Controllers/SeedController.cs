using Microsoft.AspNetCore.Mvc;
using SecureVault.Data;
using SecureVault.Models;

namespace SecureVault.Controllers;

[ApiController]
[Route("api/seed")]
public class SeedController : ControllerBase
{
    private readonly AppDbContext _db;

    public SeedController(AppDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Seed()
    {
        if (_db.Users.Any()) return Ok(new { message = "Already seeded." });

        _db.Users.Add(new User
        {
            Email = "admin@vault.com",
            Password = "admin1234",
            Role = "Admin",
            JoinDate = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(new { message = "Seeded successfully." });
    }
}
