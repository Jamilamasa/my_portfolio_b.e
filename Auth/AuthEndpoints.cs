namespace MyPortfolio.Backend.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (RegisterAdminRequest request, HttpRequest httpRequest, AuthService authService) =>
        {
            var apiKey = httpRequest.Headers["X-Admin-API-Key"].FirstOrDefault();
            return await authService.RegisterAsync(request, apiKey);
        });

        group.MapPost("/login", async (LoginRequest request, AuthService authService) =>
        {
            var response = await authService.LoginAsync(request);
            return response is null ? Results.Unauthorized() : Results.Ok(response);
        });

        group.MapPost("/api-key/otp", async (RequestApiKeyOtpRequest request, AuthService authService, CancellationToken cancellationToken) =>
        {
            await authService.RequestApiKeyOtpAsync(request, cancellationToken);
            return Results.Ok(new { sent = true });
        });

        group.MapPost("/api-key/regenerate", async (RegenerateApiKeyRequest request, AuthService authService) =>
        {
            var response = await authService.RegenerateApiKeyAsync(request);
            return response is null ? Results.Unauthorized() : Results.Ok(response);
        });

        return app;
    }
}
