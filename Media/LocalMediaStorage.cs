namespace MyPortfolio.Backend.Media;

public sealed class LocalMediaStorage(IWebHostEnvironment environment) : IMediaStorage
{
    public async Task<MediaUploadResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName);
        var key = $"uploads/{Guid.NewGuid():N}{extension}";
        var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var filePath = Path.Combine(webRootPath, key);

        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        await using var stream = File.Create(filePath);
        await file.CopyToAsync(stream, cancellationToken);

        return new MediaUploadResponse($"/{key}", key);
    }
}
