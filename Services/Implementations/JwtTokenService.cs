namespace Bookings.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bookings.Entities;
using Bookings.Services.Abstractions;


public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
               _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        //  Read JWT settings from appsettings.json
        var jwtSettings = _configuration.GetSection("JwtSettings");

        //create security key for signing the token
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

        //create signing credentials means of which algorithm we will sign the token
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // token should always expire
        var expiresInMinutes = jwtSettings.GetValue<int>("ExpireInMinutes");

        // claims who the user is
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        //create the token
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
            signingCredentials: creds
        );

        // 4️⃣ Return token string converts the token to a string
        return new JwtSecurityTokenHandler().WriteToken(token);

    }

}
