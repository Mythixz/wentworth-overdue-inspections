# Overdue Inspections API

A small ASP.NET Core (.NET 8) Web API that returns equipment with overdue
inspections, plus the SQL query behind it. Built for the InspectNTrack scenario.

## Project structure
- `sql/overdue_inspections.sql` — the SQL Server query (Task 1)
- `src/InspectNTrack.Api/` — the REST API (Task 2)

## How to run

API (requires the .NET 8 SDK):

    cd src/InspectNTrack.Api
    dotnet run

Then open one of:

    http://localhost:5039/api/inspections/overdue
    http://localhost:5039/api/inspections/overdue?siteId=1
    http://localhost:5039/api/inspections/overdue?siteId=2&minDaysOverdue=20

The port may differ — check the "Now listening on..." line. Swagger UI is at
`/swagger`. The data layer is mocked with in-memory data, so the API runs
without a database.

SQL: run `sql/overdue_inspections.sql` against a SQL Server database that has the
`Equipment`, `InspectionSchedule`, and `InspectionLog` tables from the brief.
A live database is not required to review the query.

## Assumptions
- Never-inspected equipment is overdue immediately. When `LastInspectedDate` is
  NULL there is no due date, so `DaysSinceLastInspection` and `DaysOverdue` are
  returned as null. These rows are still returned and sorted to the top, since
  "never inspected" is the most urgent case.
- `InspectionSchedule.LastInspectedDate` is treated as the source of truth for
  the last inspection. It could be derived from `InspectionLog`, but the schedule
  already stores it and using it keeps the query simpler.
- Dates are compared by day (`CAST(GETDATE() AS DATE)`); time of day is ignored
  and all dates are assumed to be in the same time zone.
- Validation: `siteId` must be a positive integer and `minDaysOverdue` must be
  zero or greater; invalid values return `400 Bad Request`. Both are optional.
- No matching results returns `200 OK` with an empty array, not an error.

## Trade-offs
- Mocked data layer: I focused on the API structure and the SQL rather than a
  real database connection. The `IInspectionService` interface separates the
  controller from the data source, so a real SQL-backed version can replace the
  mock without changing the controller.
- Validation is kept minimal — just enough to reject clearly invalid input with
  a helpful message.
- The query reads `LastInspectedDate` from the schedule instead of recomputing
  it from `InspectionLog`. This is simpler and matches the schema, but assumes
  that field is kept up to date when an inspection is logged.
- The shipped `.sql` returns the full overdue set; the `siteId` and
  `minDaysOverdue` filters are applied in the service layer. A SQL-backed
  implementation would push these down as parameters — and `minDaysOverdue` must
  be written as `(DaysOverdue IS NULL OR DaysOverdue >= @minDaysOverdue)` so that
  never-inspected rows (null `DaysOverdue`) are not silently dropped by the
  threshold.

## What I would improve with more time
- Replace the mock with a real data layer (Dapper or EF Core) running the query.
- Add unit tests for the edge-case logic and integration tests for the endpoint.
- Add pagination and sorting for large result sets.
- Add authentication, structured logging, and fuller API documentation.