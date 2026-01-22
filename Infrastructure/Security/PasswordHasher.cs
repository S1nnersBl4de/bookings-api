using BCrypt.Net;

namespace Bookings.Infrastructure.Security;

public class PasswordHasher
{
    public static string Hash(string Password)
    {
        return BCrypt.Net.BCrypt.HashPassword(Password);
    }

    public static bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
