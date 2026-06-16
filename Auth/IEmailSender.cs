namespace MyPortfolio.Backend.Auth;

public interface IEmailSender
{
    Task SendOtpAsync(string email, string otp, CancellationToken cancellationToken);
}
