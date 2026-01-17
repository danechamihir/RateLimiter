using RateLimiter.Application.Abstractions;
using RateLimiter.Application.Services;
using RateLimiter.Domain;
using RateLimiter.Infrastructure.Storage;
using Xunit;

namespace RateLimiter.Tests;

public sealed class FixedWindowRateLimiterTests
{
    [Fact]
    public async Task AllowsRequestsWithinLimit()
    {
        var rule = new RateLimitRule(2, TimeSpan.FromMinutes(1));
        var timeProvider = new TestTimeProvider(DateTimeOffset.UnixEpoch);
        var limiter = CreateLimiter(rule, timeProvider);

        var first = await limiter.CheckAsync("user-1");
        var second = await limiter.CheckAsync("user-1");

        Assert.True(first.Allowed);
        Assert.True(second.Allowed);
        Assert.Equal(0, second.Remaining);
    }

    [Fact]
    public async Task BlocksRequestsOverLimit()
    {
        var rule = new RateLimitRule(1, TimeSpan.FromMinutes(1));
        var timeProvider = new TestTimeProvider(DateTimeOffset.UnixEpoch);
        var limiter = CreateLimiter(rule, timeProvider);

        var first = await limiter.CheckAsync("user-1");
        var second = await limiter.CheckAsync("user-1");

        Assert.True(first.Allowed);
        Assert.False(second.Allowed);
        Assert.Equal(0, second.Remaining);
    }

    [Fact]
    public async Task ReturnsRetryAfterSeconds()
    {
        var rule = new RateLimitRule(1, TimeSpan.FromMinutes(1));
        var timeProvider = new TestTimeProvider(DateTimeOffset.UnixEpoch.AddSeconds(30));
        var limiter = CreateLimiter(rule, timeProvider);

        await limiter.CheckAsync("user-1");
        var blocked = await limiter.CheckAsync("user-1");

        Assert.False(blocked.Allowed);
        Assert.Equal(30, blocked.RetryAfterSeconds);
    }

    private static FixedWindowRateLimiter CreateLimiter(RateLimitRule rule, TimeProvider timeProvider)
    {
        var store = new InMemoryRateLimitCounterStore();
        var provider = new StaticRuleProvider(rule);
        return new FixedWindowRateLimiter(store, provider, timeProvider);
    }

    private sealed class StaticRuleProvider : IRateLimitRuleProvider
    {
        private readonly RateLimitRule _rule;

        public StaticRuleProvider(RateLimitRule rule)
        {
            _rule = rule;
        }

        public RateLimitRule GetRule() => _rule;
    }

    private sealed class TestTimeProvider : TimeProvider
    {
        private DateTimeOffset _utcNow;

        public TestTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public void Advance(TimeSpan delta)
        {
            _utcNow = _utcNow.Add(delta);
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}
