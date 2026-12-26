# Technical report
## Decisions
- Minimal APIs without repository or service layers: DbContext already covers that role at this size.
- DTOs keep entities out of the API contract. Errors use ProblemDetails.
- SQL Server by default, SQLite for quick runs and tests.

## Trade-offs and limitations
- No authentication, pagination, edit; only franchises can be deleted.
- Concurrent stock updates: last write wins.
- SQLite uses EnsureCreated; migrations target SQL Server only.
- No frontend tests. Swagger is enabled in every environment for review purposes.
