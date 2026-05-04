using SecureVault.DTOs;

namespace SecureVault.Services;

public interface IAuthService
{
    Task<(bool Success, LoginResponseDto? Data, string? Error)> LoginAsync(LoginRequestDto request);
}
