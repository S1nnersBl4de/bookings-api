using Bookings.DTOs.Auth;

namespace Bookings.Services.Abstractions;

public interface IAuthService
{
    Task RegisterAsync(RegisterDto dto);
    Task VerifyEmailAsync(VerifyEmailDto dto);
    Task<LoginResponseDto> LoginAsync (LoginDto dto);
    Task ForgotPasswordAsync(ForgotPasswordDto dto);    
    Task ResetPasswordAsync(ResetPasswordDto dto);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
}
