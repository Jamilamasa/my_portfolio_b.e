namespace MyPortfolio.Backend.Media;

public interface IMediaStorage
{
    Task<MediaUploadResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken);
}
