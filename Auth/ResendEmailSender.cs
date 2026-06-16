using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyPortfolio.Backend.Auth;

public sealed class ResendEmailSender(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<ResendEmailSender> logger) : IEmailSender
{
    public async Task SendOtpAsync(string email, string otp, CancellationToken cancellationToken)
    {
        var apiKey = configuration["RESEND_API_KEY"];
        var from = configuration["EMAIL_FROM"] ?? configuration["SMTP_FROM"] ?? "no-reply@portfolio.local";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("Admin OTP for {Email}: {Otp}", email, otp);
            return;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = JsonContent.Create(new
        {
            from,
            to = new[] { email.Trim() },
            subject = "Portfolio admin verification code",
            text = $"Your portfolio admin verification code is {otp}. It expires in 10 minutes.",
            html = $"<p>Your portfolio admin verification code is <strong>{otp}</strong>.</p><p>It expires in 10 minutes.</p>"
        });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
