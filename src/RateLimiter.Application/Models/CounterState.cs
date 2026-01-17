namespace RateLimiter.Application.Models;

public sealed record CounterState(DateTimeOffset WindowStart, int Count);
