using SecureVault.DTOs;
using SecureVault.Repositories;

namespace SecureVault.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo) => _repo = repo;

    public async Task<UserProfileDto?> GetProfileAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user is null) return null;

        return new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            JoinDate = user.JoinDate
        };
    }
}
