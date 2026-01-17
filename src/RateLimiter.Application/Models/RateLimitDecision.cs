namespace RateLimiter.Application.Models;

public sealed record RateLimitDecision(
    bool Allowed,
    int Limit,
    int Remaining,
    int? RetryAfterSeconds,
    DateTimeOffset WindowStart,
    DateTimeOffset WindowEnd);
