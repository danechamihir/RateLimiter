using RateLimiter.Domain;

namespace RateLimiter.Application.Abstractions;

public interface IRateLimitRuleProvider
{
    RateLimitRule GetRule();
}
