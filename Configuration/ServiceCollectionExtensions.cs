using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MyPortfolio.Backend.Auth;
using MyPortfolio.Backend.Infrastructure;
using MyPortfolio.Backend.Media;
using MyPortfolio.Backend.Portfolio;
using Npgsql;

namespace MyPortfolio.Backend.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPortfolioApi(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var jwtSecret = configuration.Required("JWT_SECRET", "Jwt:Secret");
        var databaseUrl = configuration.Required("DATABASE_URL", "ConnectionStrings:Default");
        var allowedOrigins = (configuration["ALLOWED_ORIGINS"] ?? "http://localhost:3000,http://localhost:3001,http://localhost:3002")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        services.AddCors(options =>
        {
            options.AddPolicy(ApiConstants.CorsPolicyName, policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = ApiConstants.JwtIssuer,
                    ValidAudience = ApiConstants.JwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                };
            });

        services.AddAuthorization();
        services.AddOpenApi();

        services.AddSingleton(new AdminSecurityOptions(
            configuration.Required("OWNER_EMAIL", "Admin:OwnerEmail"),
            configuration.Required("ADMIN_BOOTSTRAP_API_KEY", "Admin:BootstrapApiKey"),
            TimeSpan.FromMinutes(int.TryParse(configuration["ADMIN_OTP_TTL_MINUTES"], out var otpTtl) ? otpTtl : 10)));
        services.AddSingleton(new JwtSettings(jwtSecret));
        services.AddSingleton<PasswordHasher>();
        services.AddSingleton(NpgsqlDataSource.Create(PostgresConnectionString.Normalize(databaseUrl)));
        services.AddScoped<PortfolioRepository>();
        services.AddScoped<AdminAuthRepository>();
        services.AddScoped<AuthService>();
        services.AddHttpClient<IEmailSender, ResendEmailSender>();
        services.AddSingleton<IMediaStorage>(sp => MediaStorageFactory.Create(configuration, environment));

        return services;
    }

    private static string Required(this IConfiguration configuration, string environmentKey, string configKey)
    {
        var value = Environment.GetEnvironmentVariable(environmentKey) ?? configuration[configKey];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{environmentKey} is required.");
        }

        return value;
    }
}
