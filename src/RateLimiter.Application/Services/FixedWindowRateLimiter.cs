using RateLimiter.Application.Abstractions;
using RateLimiter.Application.Models;
using RateLimiter.Domain;

namespace RateLimiter.Application.Services;

public sealed class FixedWindowRateLimiter : IRateLimiter
{
    private readonly IRateLimitCounterStore _store;
    private readonly IRateLimitRuleProvider _ruleProvider;
    private readonly TimeProvider _timeProvider;

    public FixedWindowRateLimiter(
        IRateLimitCounterStore store,
        IRateLimitRuleProvider ruleProvider,
        TimeProvider timeProvider)
    {
        _store = store;
        _ruleProvider = ruleProvider;
        _timeProvider = timeProvider;
    }

    public async Task<RateLimitDecision> CheckAsync(string subjectId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(subjectId))
        {
            throw new ArgumentException("Subject id is required.", nameof(subjectId));
        }

        var rule = _ruleProvider.GetRule();
        if (rule.MaxRequests <= 0 || rule.Window <= TimeSpan.Zero)
        {
            throw new InvalidOperationException("Rate limit rule must specify a positive limit and window.");
        }

        var now = _timeProvider.GetUtcNow();
        var windowStart = GetWindowStart(now, rule.Window);

        while (true)
        {
            var current = await _store.GetAsync(subjectId, cancellationToken);
            CounterState nextState;

            if (current is null || current.WindowStart != windowStart)
            {
                nextState = new CounterState(windowStart, 1);

                if (await _store.TryAddAsync(subjectId, nextState, cancellationToken))
                {
                    return BuildDecision(nextState, rule, now);
                }
            }
            else
            {
                nextState = new CounterState(windowStart, current.Count + 1);

                if (await _store.TryUpdateAsync(subjectId, nextState, current, cancellationToken))
                {
                    return BuildDecision(nextState, rule, now);
                }
            }
        }
    }

    private static RateLimitDecision BuildDecision(CounterState state, RateLimitRule rule, DateTimeOffset now)
    {
        var windowEnd = state.WindowStart.Add(rule.Window);
        var remaining = Math.Max(0, rule.MaxRequests - state.Count);
        var allowed = state.Count <= rule.MaxRequests;
        int? retryAfter = allowed ? null : (int)Math.Ceiling((windowEnd - now).TotalSeconds);

        return new RateLimitDecision(allowed, rule.MaxRequests, remaining, retryAfter, state.WindowStart, windowEnd);
    }

    private static DateTimeOffset GetWindowStart(DateTimeOffset now, TimeSpan window)
    {
        var ticks = window.Ticks;
        var windowTicks = now.Ticks / ticks * ticks;
        return new DateTimeOffset(windowTicks, TimeSpan.Zero);
    }
}
