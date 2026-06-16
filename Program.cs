using MyPortfolio.Backend.Auth;
using MyPortfolio.Backend.Configuration;
using MyPortfolio.Backend.Media;
using MyPortfolio.Backend.Portfolio;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.AddPortfolioApi(builder.Configuration, builder.Environment);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(ApiConstants.CorsPolicyName);
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "wwwroot"));
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<PortfolioRepository>().InitializeAsync();
    var authRepository = scope.ServiceProvider.GetRequiredService<AdminAuthRepository>();
    await authRepository.InitializeAsync();
    await authRepository.SeedBootstrapApiKeyAsync(
        scope.ServiceProvider.GetRequiredService<AdminSecurityOptions>().BootstrapApiKey,
        scope.ServiceProvider.GetRequiredService<PasswordHasher>());
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/v1/live", () => Results.Ok(new { status = "ok" }));
app.MapAuthEndpoints();
app.MapPortfolioEndpoints();
app.MapMediaEndpoints();

app.Run();
