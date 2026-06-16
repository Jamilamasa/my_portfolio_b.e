namespace MyPortfolio.Backend.Auth;

public sealed record AdminUser(Guid Id, string Email, string PasswordHash);
