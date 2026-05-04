using SecureVault.DTOs;

namespace SecureVault.Services;

public interface IUserService
{
    Task<UserProfileDto?> GetProfileAsync(int id);
}
