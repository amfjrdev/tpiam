using SecureVault.Models;

namespace SecureVault.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
}
