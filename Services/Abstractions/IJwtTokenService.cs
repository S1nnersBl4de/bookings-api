using Bookings.Entities;

namespace Bookings.Services.Abstractions;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
