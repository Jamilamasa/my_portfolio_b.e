using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens;
using MyPortfolio.Backend.Configuration;

namespace MyPortfolio.Backend.Auth;

public sealed class AuthService(
    AdminAuthRepository repository,
    AdminSecurityOptions options,
    JwtSettings jwtSettings,
    PasswordHasher passwordHasher,
    IEmailSender emailSender)
{
    private const string ApiKeyRegenerationPurpose = "admin-api-key-regeneration";

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        if (!IsOwnerEmail(request.Email))
        {
            return null;
        }

        var user = await repository.FindUserByEmailAsync(request.Email);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        return CreateToken(user.Email);
    }

    public async Task<Results<Ok, BadRequest<object>, Conflict<object>, UnauthorizedHttpResult>> RegisterAsync(RegisterAdminRequest request, string? apiKey)
    {
        if (!IsOwnerEmail(request.Email))
        {
            return TypedResults.BadRequest(new { error = "Only the configured owner email can register." });
        }

        if (string.IsNullOrWhiteSpace(apiKey) || !await repository.ValidateApiKeyAsync(apiKey, passwordHasher))
        {
            return TypedResults.Unauthorized();
        }

        if (await repository.AdminExistsAsync())
        {
            return TypedResults.Conflict(new { error = "Admin account already exists." });
        }

        if (request.Password.Length < 12)
        {
            return TypedResults.BadRequest(new { error = "Password must be at least 12 characters." });
        }

        await repository.CreateAdminAsync(request.Email, passwordHasher.Hash(request.Password));
        return TypedResults.Ok();
    }

    public async Task RequestApiKeyOtpAsync(RequestApiKeyOtpRequest request, CancellationToken cancellationToken)
    {
        if (!IsOwnerEmail(request.Email))
        {
            return;
        }

        var otp = passwordHasher.GenerateOtp();
        await repository.StoreOtpAsync(
            request.Email,
            ApiKeyRegenerationPurpose,
            passwordHasher.Hash(otp),
            DateTimeOffset.UtcNow.Add(options.OtpTtl));

        await emailSender.SendOtpAsync(request.Email, otp, cancellationToken);
    }

    public async Task<RegenerateApiKeyResponse?> RegenerateApiKeyAsync(RegenerateApiKeyRequest request)
    {
        if (!IsOwnerEmail(request.Email))
        {
            return null;
        }

        var otpHash = await repository.GetLatestOtpHashAsync(request.Email, ApiKeyRegenerationPurpose);
        if (otpHash is null || !passwordHasher.Verify(request.Otp, otpHash))
        {
            return null;
        }

        var apiKey = $"pk_admin_{passwordHasher.GenerateSecret(36)}";
        await repository.RevokeActiveApiKeysAsync();
        await repository.StoreApiKeyAsync(apiKey, passwordHasher);
        await repository.ConsumeLatestOtpAsync(request.Email, ApiKeyRegenerationPurpose);

        return new RegenerateApiKeyResponse(apiKey);
    }

    private LoginResponse CreateToken(string email)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);
        var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, "admin")
            ]),
            Expires = DateTime.UtcNow.AddHours(8),
            Issuer = ApiConstants.JwtIssuer,
            Audience = ApiConstants.JwtAudience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        });

        return new LoginResponse(tokenHandler.WriteToken(token));
    }

    private bool IsOwnerEmail(string email)
    {
        return string.Equals(email, options.OwnerEmail, StringComparison.OrdinalIgnoreCase);
    }
}
