using SecureVault.DTOs;
using SecureVault.Repositories;

namespace SecureVault.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _repo;

    public AuthService(IAuthRepository repo) => _repo = repo;

    public async Task<(bool Success, LoginResponseDto? Data, string? Error)> LoginAsync(LoginRequestDto request)
    {
        var user = await _repo.FindByEmailAsync(request.Email);

        if (user is null || user.Password != request.Password)
            return (false, null, "Invalid email or password.");

        return (true, new LoginResponseDto { UserId = user.Id, Message = "Login successful." }, null);
    }
}
