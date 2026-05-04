using Microsoft.EntityFrameworkCore;
using SecureVault.Data;
using SecureVault.Models;

namespace SecureVault.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _db;

    public AuthRepository(AppDbContext db) => _db = db;

    public Task<User?> FindByEmailAsync(string email) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email);
}
