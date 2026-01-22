using Bookings.Data;
using Bookings.DTOs.Auth;
using Bookings.Entities;
using Bookings.Infrastructure.Security;
using Bookings.Services.Abstractions;
using Microsoft.EntityFrameworkCore;


namespace Bookings.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly BookingContext _context;
    private readonly IEmailService _emailService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(BookingContext context, IEmailService emailService, IJwtTokenService jwtTokenService)
    {
        _context = context;
        _emailService = emailService;
        _jwtTokenService = jwtTokenService;
    }


    public async Task RegisterAsync(RegisterDto dto)
    {
        // check if user with email exists
        var existingUser = await _context.Users
            .AnyAsync(u => u.Email == dto.Email);

        if (existingUser)
            throw new Exception("User with this email already exists.");

        // Hash password 
        var passwordHash = PasswordHasher.Hash(dto.password);


        //create new user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = dto.Email,
            PasswordHash = passwordHash,
            IsEmailConfirmed = false,
            Role = "user"
        };

        //save user to DB
        _context.Users.Add(user);
        await _context.SaveChangesAsync();


        //create email verification token
        var token = Random.Shared.Next(100000, 999999).ToString();

        var emailToken = new EmailToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = token,
            Type = "VerifyEmail",
            ExpirationDate = DateTime.UtcNow.AddHours(24)
        };

        _context.EmailTokens.Add(emailToken);
        await _context.SaveChangesAsync();

        //send verification email
        await _emailService.SendVerificationEmailAsync(user.Email, token);
    }

    public async Task VerifyEmailAsync(VerifyEmailDto dto)
    {
        // find token
        var tokenEntity = await _context.EmailTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t =>
            t.Token == dto.Code &&
            t.Type == "VerifyEmail");

        if (tokenEntity == null)
            throw new Exception("Invalid verification code.");


        //check if token expired
        if(tokenEntity.ExpirationDate < DateTime.UtcNow)
            throw new Exception("Verification code has expired.");

        //confirm user email
        tokenEntity.User.IsEmailConfirmed = true;

        //remove token
        _context.EmailTokens.Remove(tokenEntity);

        await _context.SaveChangesAsync();
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        // find user by email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if(user == null)
            throw new Exception("Invalid email or password.");

        //verify password
        var isPasswordValid = BCrypt.Net.BCrypt.Verify(
        dto.Password,
        user.PasswordHash
        );

        if(!isPasswordValid)
            throw new Exception("Invalid email or password.");

        //check if email is confirmed
        if(!user.IsEmailConfirmed)
            throw new Exception("Email is not confirmed.");

        //generate JWT token
        var token = _jwtTokenService.GenerateToken(user);

        //return response token
        return new LoginResponseDto
        {
            Token = token,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user == null)
            return;

        var code = Random.Shared.Next(100000, 999999).ToString();

        var token = new EmailToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = code,
            Type = "ResetPassword",
            ExpirationDate = DateTime.UtcNow.AddMinutes(30)
        };

        _context.EmailTokens.Add(token);
        await _context.SaveChangesAsync();

        //send reset password email
        await _emailService.SendResetPasswordEmailAsync(user.Email, code);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        var token = await _context.EmailTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t =>
               t.Token == dto.Code &&
               t.Type == "ResetPassword");

        if (token == null || token.ExpirationDate < DateTime.UtcNow)
            throw new Exception("Invalid or expired reset code.");

        var user = token.User;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        _context.EmailTokens.Remove(token);
        await _context.SaveChangesAsync();
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if(user == null)
            throw new Exception("User not found.");

        var valid = BCrypt.Net.BCrypt.Verify(
            dto.CurrentPassword,
            user.PasswordHash
            );

        if(!valid)
            throw new Exception("Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword); //hash new password
        await _context.SaveChangesAsync();
    }
}
