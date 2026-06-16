namespace MyPortfolio.Backend.Media;

public static class MediaStorageFactory
{
    public static IMediaStorage Create(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var endpoint = configuration["AWS_ENDPOINT"] ?? configuration["R2_ENDPOINT"];
        var region = configuration["AWS_REGION"] ?? "auto";
        var accessKeyId = configuration["AWS_ACCESS_KEY"] ?? configuration["R2_ACCESS_KEY_ID"];
        var secretAccessKey = configuration["AWS_SECRET_KEY"] ?? configuration["R2_SECRET_ACCESS_KEY"];
        var bucket = configuration["AWS_BUCKET"] ?? configuration["R2_BUCKET"];
        var publicBaseUrl = configuration["AWS_PUBLIC_BASE_URL"] ?? configuration["R2_PUBLIC_BASE_URL"];

        if (HasR2Configuration(endpoint, accessKeyId, secretAccessKey, bucket, publicBaseUrl))
        {
            return new R2MediaStorage(endpoint!, region, accessKeyId!, secretAccessKey!, bucket!, publicBaseUrl!);
        }

        if (environment.IsProduction())
        {
            throw new InvalidOperationException("R2 media storage is not fully configured. Set AWS_ENDPOINT, AWS_ACCESS_KEY, AWS_SECRET_KEY, AWS_BUCKET, and AWS_PUBLIC_BASE_URL.");
        }

        return new LocalMediaStorage(environment);
    }

    private static bool HasR2Configuration(params string?[] values)
    {
        return values.All(value => !string.IsNullOrWhiteSpace(value) && !IsPlaceholder(value));
    }

    private static bool IsPlaceholder(string value)
    {
        return value.Contains("example", StringComparison.OrdinalIgnoreCase) ||
            value.Contains("local-access-key", StringComparison.OrdinalIgnoreCase) ||
            value.Contains("local-secret-key", StringComparison.OrdinalIgnoreCase) ||
            value.Contains("replace-", StringComparison.OrdinalIgnoreCase);
    }
}
