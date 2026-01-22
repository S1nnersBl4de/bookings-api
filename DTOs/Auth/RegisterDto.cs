namespace Bookings.DTOs.Auth;

public class RegisterDto
{
    public string Email { get; set; } = null!;
    public string password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}
