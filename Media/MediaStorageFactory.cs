namespace MyPortfolio.Backend.Media;

public static class MediaStorageFactory
{
    public static IMediaStorage Create(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var endpoint = configuration["AWS_ENDPOINT"] ?? configuration["R2_ENDPOINT"];
        var accessKeyId = configuration["AWS_ACCESS_KEY"] ?? configuration["R2_ACCESS_KEY_ID"];
        var secretAccessKey = configuration["AWS_SECRET_KEY"] ?? configuration["R2_SECRET_ACCESS_KEY"];
        var bucket = configuration["AWS_BUCKET"] ?? configuration["R2_BUCKET"];
        var publicBaseUrl = configuration["AWS_PUBLIC_BASE_URL"] ?? configuration["R2_PUBLIC_BASE_URL"];

        if (!string.IsNullOrWhiteSpace(endpoint) &&
            !string.IsNullOrWhiteSpace(accessKeyId) &&
            !string.IsNullOrWhiteSpace(secretAccessKey) &&
            !string.IsNullOrWhiteSpace(bucket) &&
            !string.IsNullOrWhiteSpace(publicBaseUrl))
        {
            return new R2MediaStorage(endpoint, accessKeyId, secretAccessKey, bucket, publicBaseUrl);
        }

        return new LocalMediaStorage(environment);
    }
}
