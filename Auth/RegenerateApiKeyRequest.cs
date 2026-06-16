namespace MyPortfolio.Backend.Auth;

public sealed record RegenerateApiKeyRequest(string Email, string Otp);
