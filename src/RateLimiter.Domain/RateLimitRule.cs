namespace RateLimiter.Domain;

public sealed record RateLimitRule(int MaxRequests, TimeSpan Window);
