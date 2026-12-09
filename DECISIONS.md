# Decisions

## Key Decisions

- **Fee calculation:** The first 30 minutes are free and subtracted once at the start. After that, each started hour costs €2. Full 24-hour periods cost €15 each, and any remaining started hours are charged at €2 each, capped at €15. For example: 90 minutes = €2, 90 minutes and 1 second = €4, and 49 hours = €32. Zero or negative durations (e.g., due to clock skew) result in no charge.
- **Configuration:** Tariff settings (free period, hourly rate, and daily cap) are configurable via `FeeOptions` in `appsettings.json`, with sensible default values matching the specification.
- **Architecture:** The solution is split into Domain, Application, Infrastructure, and API layers to keep pricing rules, parking logic, persistence, and HTTP concerns separate. I intentionally avoided MediatR, CQRS, and generic repositories since they would add unnecessary boilerplate for a service of this size.
- **Time and currency:** `TimeProvider` is injected so time-dependent behavior can be tested deterministically with `FakeTimeProvider`. All timestamps are stored in UTC, and monetary values use `decimal`.
- **License plates:** Plates are trimmed and normalized to uppercase while preserving internal spaces. Empty or whitespace-only plates are rejected with `400 Bad Request`.
- **Concurrency:** A partial unique index on `LicensePlate` (where `ExitTime IS NULL`) prevents duplicate active entries at the database level. Entry operations run inside a serializable transaction to keep capacity and duplicate checks consistent, returning `409 Conflict` on serialization failures.
- **Error handling:** A centralized `IExceptionHandler` maps domain exceptions to standard `ProblemDetails` responses (`409 Conflict` when the garage is full or the plate is already inside, `404 Not Found` when a car is not inside, and `400 Bad Request` for invalid input).

## What I Would Improve With More Time

- **Integration tests:** Add end-to-end tests against a real PostgreSQL instance using Testcontainers and `WebApplicationFactory`, since current tests cover domain and application logic with a fake repository.
- **Transient conflict retries:** Retry serialization failures with brief backoff instead of immediately returning `409 Conflict`.
- **Explicit test configurations:** Pass explicit `FeeOptions` values in unit tests rather than relying on class defaults.
- **Live cloud deployment:** Deploy the API and PostgreSQL database to a cloud environment and expose a public Swagger UI link so reviewers can test the endpoints directly without running Docker locally.

## How I Used AI

AI was used as an implementation aid rather than a source of architectural or product decisions, or a substitute for code review—I reviewed the code myself. Work was performed in small, verifiable steps: requirements were translated into code, I reviewed the generated changes, and tests and the local API were run before proceeding.

To limit unnecessary token use and avoid broad changes, each step was scoped to a specific project area, existing files were inspected before edits, and unrelated or speculative improvements were excluded. I simplified generated code where needed and cross-checked it against the specification.

Examples of suggestions I changed or rejected:

- **Fee calculation edge case:** The initial test table mapped `60:01` to `€4`, whereas the formula yields `€2` (`60:01` minus 30 free minutes leaves `30:01`, which is one started hour). I verified the math manually and corrected the test data.