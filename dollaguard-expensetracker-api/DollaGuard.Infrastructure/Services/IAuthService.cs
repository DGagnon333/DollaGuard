using DollaGuard.Models.DTOs;

namespace DollaGuard.Infrastructure.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(CreateUserDto createUserDto);
    string GenerateJwtToken(UserDto user);
    bool ValidatePassword(string password, string passwordHash);
    string HashPassword(string password);
}
