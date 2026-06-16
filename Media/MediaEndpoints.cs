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

        group.MapPost("", UploadAsync).DisableAntiforgery();

        return app;
    }

    private static async Task<IResult> UploadAsync(
        IFormFile file,
        IMediaStorage mediaStorage,
        IWebHostEnvironment environment,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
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

        try
        {
            var upload = await mediaStorage.UploadAsync(file, cancellationToken);
            return Results.Ok(upload);
        }
        catch (Exception ex)
        {
            loggerFactory.CreateLogger("MediaUpload").LogError(ex, "Media upload failed");
            return Results.Problem(
                title: "Media upload failed",
                detail: environment.IsDevelopment()
                    ? ex.Message
                    : "The image passed validation, but storage upload failed. Check Railway R2/AWS_* environment variables and backend logs.",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
