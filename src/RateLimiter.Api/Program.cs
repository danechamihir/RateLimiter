using RateLimiter.Api.Configuration;
using RateLimiter.Api.Models;
using RateLimiter.Api.Services;
using RateLimiter.Application.Abstractions;
using RateLimiter.Application.Services;
using RateLimiter.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<RateLimitingOptions>(
    builder.Configuration.GetSection(RateLimitingOptions.SectionName));

builder.Services.AddSingleton<IRateLimitCounterStore, InMemoryRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitRuleProvider, OptionsRateLimitRuleProvider>();
builder.Services.AddSingleton<IRateLimiter, FixedWindowRateLimiter>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/check", async (
    CheckRequest? request,
    IRateLimiter rateLimiter,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request?.SubjectId))
    {
        return Results.BadRequest(new { error = "subjectId is required." });
    }

    var decision = await rateLimiter.CheckAsync(request.SubjectId, cancellationToken);
    var response = new CheckResponse
    {
        Allowed = decision.Allowed,
        Limit = decision.Limit,
        Remaining = decision.Remaining,
        RetryAfterSeconds = decision.RetryAfterSeconds,
        WindowStart = decision.WindowStart,
        WindowEnd = decision.WindowEnd
    };

    if (!decision.Allowed)
    {
        return Results.Json(response, statusCode: StatusCodes.Status429TooManyRequests);
    }

    return Results.Ok(response);
})
.WithName("CheckRateLimit")
.WithOpenApi();

app.Run();
