using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace MyPortfolio.Backend.Media;

public sealed class R2MediaStorage : IMediaStorage, IDisposable
{
    private readonly string bucket;
    private readonly string publicBaseUrl;
    private readonly AmazonS3Client client;

    public R2MediaStorage(
        string endpoint,
        string region,
        string accessKeyId,
        string secretAccessKey,
        string bucket,
        string publicBaseUrl)
    {
        this.bucket = bucket;
        this.publicBaseUrl = publicBaseUrl.TrimEnd('/');

        var credentials = new BasicAWSCredentials(accessKeyId, secretAccessKey);
        client = new AmazonS3Client(credentials, new AmazonS3Config
        {
            ServiceURL = endpoint,
            ForcePathStyle = true,
            AuthenticationRegion = region,
            MaxErrorRetry = 1,
            ConnectTimeout = TimeSpan.FromSeconds(5),
            Timeout = TimeSpan.FromSeconds(20)
        });
    }

    public async Task<MediaUploadResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName);
        var key = $"portfolio/{Guid.NewGuid():N}{extension}";

        await using var stream = file.OpenReadStream();
        await client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = stream,
            Headers =
            {
                ContentLength = file.Length
            },
            ContentType = file.ContentType,
            UseChunkEncoding = false,
            DisablePayloadSigning = true,
            DisableDefaultChecksumValidation = true
        }, cancellationToken);

        return new MediaUploadResponse($"{publicBaseUrl}/{key}", key);
    }

    public void Dispose()
    {
        client.Dispose();
    }
}
