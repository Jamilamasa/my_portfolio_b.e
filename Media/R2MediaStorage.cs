using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace MyPortfolio.Backend.Media;

public sealed class R2MediaStorage(
    string accountId,
    string accessKeyId,
    string secretAccessKey,
    string bucket,
    string publicBaseUrl) : IMediaStorage
{
    public async Task<MediaUploadResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName);
        var key = $"portfolio/{Guid.NewGuid():N}{extension}";
        var credentials = new BasicAWSCredentials(accessKeyId, secretAccessKey);
        using var client = new AmazonS3Client(credentials, new AmazonS3Config
        {
            ServiceURL = $"https://{accountId}.r2.cloudflarestorage.com",
            ForcePathStyle = true
        });

        await using var stream = file.OpenReadStream();
        await client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = stream,
            ContentType = file.ContentType
        }, cancellationToken);

        return new MediaUploadResponse($"{publicBaseUrl.TrimEnd('/')}/{key}", key);
    }
}
