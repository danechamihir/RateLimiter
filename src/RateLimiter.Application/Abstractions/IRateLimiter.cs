using RateLimiter.Application.Models;

namespace RateLimiter.Application.Abstractions;

public interface IRateLimiter
{
    Task<RateLimitDecision> CheckAsync(string subjectId, CancellationToken cancellationToken = default);
}
