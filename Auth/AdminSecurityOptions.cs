namespace MyPortfolio.Backend.Auth;

public sealed record AdminSecurityOptions(
    string OwnerEmail,
    string BootstrapApiKey,
    TimeSpan OtpTtl);
