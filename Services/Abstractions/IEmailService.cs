namespace Bookings.Services.Abstractions;

public interface IEmailService
{
    Task SendVerificationEmailAsync(string to, string token);
    Task SendResetPasswordEmailAsync(string to, string token);
}
