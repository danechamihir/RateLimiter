# Rate Limiter Service

## Project Overview
A .NET 8 in-memory rate limiting service that exposes a single `POST /check` endpoint to approve or reject requests based on a configurable request-per-window rule. The solution follows Clean Architecture with a swappable storage layer.

## Setup and Execution
1) Build the solution:
```bash
dotnet build RateLimiter.sln
```

2) Configure rate limits:
Edit `src/RateLimiter.Api/appsettings.json`:
```json
"RateLimiting": {
  "MaxRequests": 100,
  "WindowSeconds": 60
}
```
Configuration reloads on change via `IOptionsMonitor` (no service restart required).

3) Run the service:
```bash
dotnet run --project src/RateLimiter.Api
```

4) Run tests:
```bash
dotnet test RateLimiter.sln
```

## API Documentation
Endpoint:
- `POST /check`

Request:
```json
{ "subjectId": "user-123" }
```

Success response (200):
```json
{
  "allowed": true,
  "limit": 100,
  "remaining": 99,
  "retryAfterSeconds": null,
  "windowStart": "1970-01-01T00:00:00Z",
  "windowEnd": "1970-01-01T00:01:00Z"
}
```

Blocked response (429):
```json
{
  "allowed": false,
  "limit": 100,
  "remaining": 0,
  "retryAfterSeconds": 42,
  "windowStart": "1970-01-01T00:00:00Z",
  "windowEnd": "1970-01-01T00:01:00Z"
}
```

## Design Decisions & Trade-offs
- **Algorithm choice**: Fixed Window Counter. It is simple, fast, and deterministic for an in-memory MVP. The window boundary makes retry-after trivial to compute and keeps the implementation small and testable.
- **Code structure**: Clean Architecture split into Domain (rule model), Application (use case + abstractions + algorithm), Infrastructure (storage implementation), and API (composition, configuration, HTTP). This keeps business logic independent of storage or transport.
- **Trade-offs**: Fixed windows can allow brief bursts at window boundaries. Sliding window algorithms improve accuracy but increase complexity and storage overhead. For this assignment, simplicity and clarity were prioritized over perfect fairness.
- **Storage replacement**: The `IRateLimitCounterStore` interface hides storage mechanics. Swapping to Redis or Memcached only requires a new infrastructure implementation without changes to the application logic or API.
- **Distributed systems approach**: For a multi-instance deployment, implement `IRateLimitCounterStore` using Redis with atomic operations (e.g., Lua scripts or `INCR` + `EXPIRE`) to ensure correctness across nodes, and consider consistent hashing or key partitioning.
- **Future improvements**: Add sliding window/token bucket options, per-subject rule overrides, metrics/telemetry, and persistence/eviction policies. Also add load tests and stress tests for concurrency behavior.
