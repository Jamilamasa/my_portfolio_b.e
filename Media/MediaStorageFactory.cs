namespace MyPortfolio.Backend.Media;

public static class MediaStorageFactory
{
    public static IMediaStorage Create(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var accountId = configuration["R2_ACCOUNT_ID"];
        var accessKeyId = configuration["R2_ACCESS_KEY_ID"];
        var secretAccessKey = configuration["R2_SECRET_ACCESS_KEY"];
        var bucket = configuration["R2_BUCKET"];
        var publicBaseUrl = configuration["R2_PUBLIC_BASE_URL"];

        if (!string.IsNullOrWhiteSpace(accountId) &&
            !string.IsNullOrWhiteSpace(accessKeyId) &&
            !string.IsNullOrWhiteSpace(secretAccessKey) &&
            !string.IsNullOrWhiteSpace(bucket) &&
            !string.IsNullOrWhiteSpace(publicBaseUrl))
        {
            return new R2MediaStorage(accountId, accessKeyId, secretAccessKey, bucket, publicBaseUrl);
        }

        return new LocalMediaStorage(environment);
    }
}
