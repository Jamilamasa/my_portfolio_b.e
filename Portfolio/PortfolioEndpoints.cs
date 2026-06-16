using System.Text.Json;

namespace MyPortfolio.Backend.Portfolio;

public static class PortfolioEndpoints
{
    public static IEndpointRouteBuilder MapPortfolioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/portfolio", async (PortfolioRepository repository) =>
        {
            var content = await repository.GetContentAsync();
            return Results.Json(content);
        }).WithTags("Portfolio");

        var admin = app.MapGroup("/api/admin/portfolio")
            .RequireAuthorization()
            .WithTags("Admin Portfolio");

        admin.MapPut("/", async (JsonElement content, PortfolioRepository repository) =>
        {
            await repository.SaveContentAsync(content);
            return Results.Ok(new { saved = true, updatedAt = DateTime.UtcNow });
        });

        admin.MapPut("/{section}", async (string section, JsonElement content, PortfolioRepository repository) =>
        {
            if (!PortfolioSection.Paths.TryGetValue(section, out var path))
            {
                return Results.BadRequest(new { error = "Unsupported portfolio section." });
            }

            await repository.SaveSectionAsync(path, content);
            return Results.Ok(new { saved = true, section, updatedAt = DateTime.UtcNow });
        });

        return app;
    }
}
