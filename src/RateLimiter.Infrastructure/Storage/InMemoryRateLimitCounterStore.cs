using System.Collections.Concurrent;
using RateLimiter.Application.Abstractions;
using RateLimiter.Application.Models;

namespace RateLimiter.Infrastructure.Storage;

public sealed class InMemoryRateLimitCounterStore : IRateLimitCounterStore
{
    private readonly ConcurrentDictionary<string, CounterState> _store = new(StringComparer.Ordinal);

    public Task<CounterState?> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(key, out var state);
        return Task.FromResult(state);
    }

    public Task<bool> TryAddAsync(string key, CounterState state, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.TryAdd(key, state));
    }

    public Task<bool> TryUpdateAsync(string key, CounterState newState, CounterState expectedState, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.TryUpdate(key, newState, expectedState));
    }
}
