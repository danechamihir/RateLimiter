using Microsoft.Extensions.Options;
using RateLimiter.Api.Configuration;
using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.Api.Services;

public sealed class OptionsRateLimitRuleProvider : IRateLimitRuleProvider
{
    private readonly IOptionsMonitor<RateLimitingOptions> _optionsMonitor;

    public OptionsRateLimitRuleProvider(IOptionsMonitor<RateLimitingOptions> optionsMonitor)
    {
        _optionsMonitor = optionsMonitor;
    }

    public RateLimitRule GetRule()
    {
        var options = _optionsMonitor.CurrentValue;
        return new RateLimitRule(options.MaxRequests, TimeSpan.FromSeconds(options.WindowSeconds));
    }
}
