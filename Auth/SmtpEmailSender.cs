using System.Net;
using System.Net.Mail;

namespace MyPortfolio.Backend.Auth;

public sealed class SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task SendOtpAsync(string email, string otp, CancellationToken cancellationToken)
    {
        var host = configuration["SMTP_HOST"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogWarning("Admin OTP for {Email}: {Otp}", email, otp);
            return;
        }

        var port = int.TryParse(configuration["SMTP_PORT"], out var configuredPort) ? configuredPort : 587;
        var from = configuration["SMTP_FROM"] ?? "no-reply@portfolio.local";
        var user = configuration["SMTP_USER"];
        var pass = configuration["SMTP_PASS"];

        using var message = new MailMessage(from, email)
        {
            Subject = "Portfolio admin verification code",
            Body = $"Your portfolio admin verification code is {otp}. It expires in 10 minutes."
        };

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true
        };

        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(pass))
        {
            client.Credentials = new NetworkCredential(user, pass);
        }

        await client.SendMailAsync(message, cancellationToken);
    }
}
