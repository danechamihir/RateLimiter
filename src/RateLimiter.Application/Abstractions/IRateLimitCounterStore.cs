using RateLimiter.Application.Models;

namespace RateLimiter.Application.Abstractions;

public interface IRateLimitCounterStore
{
    Task<CounterState?> GetAsync(string key, CancellationToken cancellationToken = default);
    Task<bool> TryAddAsync(string key, CounterState state, CancellationToken cancellationToken = default);
    Task<bool> TryUpdateAsync(string key, CounterState newState, CounterState expectedState, CancellationToken cancellationToken = default);
}
