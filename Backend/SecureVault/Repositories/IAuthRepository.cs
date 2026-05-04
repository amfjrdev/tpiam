using SecureVault.Models;

namespace SecureVault.Repositories;

public interface IAuthRepository
{
    Task<User?> FindByEmailAsync(string email);
}
