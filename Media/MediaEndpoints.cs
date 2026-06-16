namespace MyPortfolio.Backend.Media;

public static class MediaEndpoints
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/svg+xml"
    };

    public static IEndpointRouteBuilder MapMediaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin/media")
            .RequireAuthorization()
            .WithTags("Admin Media");

        group.MapPost("/", async (IFormFile file, IMediaStorage mediaStorage, CancellationToken cancellationToken) =>
        {
            if (file.Length == 0)
            {
                return Results.BadRequest(new { error = "File is empty." });
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                return Results.BadRequest(new { error = "File must be 5MB or smaller." });
            }

            if (!AllowedContentTypes.Contains(file.ContentType))
            {
                return Results.BadRequest(new { error = "Unsupported file type." });
            }

            var upload = await mediaStorage.UploadAsync(file, cancellationToken);
            return Results.Ok(upload);
        }).DisableAntiforgery();

        return app;
    }
}
