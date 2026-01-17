namespace RateLimiter.Api.Configuration;

public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public int MaxRequests { get; set; } = 100;
    public int WindowSeconds { get; set; } = 60;
}
