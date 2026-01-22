using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Bookings.Infrastructure.Email;
using Bookings.Services.Abstractions;


namespace Bookings.Services.Implementations;

public class EmailService :IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendVerificationEmailAsync(string to, string token)
    {
        var body = $"Your verification code is: {token}";
        await SendAsync(to, "Email Verification", body);
    }

    public async Task SendResetPasswordEmailAsync(string to, string token)
    {
        var body = $"Your password reset code is: {token}";
        await SendAsync(to, "Reset Password", body);
    }


    private async Task SendAsync(string to, string subject, string body)
    {
        var mail = new MailMessage
        {
            From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };

        mail.To.Add(to);

        using var smtp = new SmtpClient(_settings.SmtpServer)
        {
            Port = _settings.Port,
            EnableSsl = true,
            Credentials = new NetworkCredential(
                _settings.Username,
                _settings.Password)
        };

        await smtp.SendMailAsync(mail);
    }
}
