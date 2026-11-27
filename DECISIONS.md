# Design Decisions

## Architecture
- Modular monolith: one ASP.NET Core API with clear internal sections (claims, staff, events).
  Chosen because the scope fits one sprint, and splitting into microservices would add
  deployment complexity without benefit at this scale.

## Database
- PostgreSQL 16 run through Docker Compose, so the reviewer can start it with one command.
- Entity Framework Core for data access and migrations.

## Communication
- REST for anything the user waits on: submit, assign, review, decide, queries.
- Kafka for side effects that shouldn't slow the request: every status change
  publishes one `ClaimStatusChanged` event (topic `claim-events`, keyed by claim id so
  events for a claim stay in order). A background consumer handles claimant
  notifications (logs only in this sprint).
- One event type with a status field, instead of one per transition: simpler, and
  consumers filter on the status they care about.
- If Kafka is down, the API still succeeds and logs a warning.
- Known gap: the DB save and Kafka publish are not atomic. A crash between them loses
  the event. Production fix: outbox pattern.

## Error handling
- Invalid status change -> 409 Conflict (the request is valid, but conflicts with the
  claim's current state). Bad input -> 400. Missing claim -> 404. Wrong role -> 403.

## Dashboard
- Open exposure = sum of claimed amounts on undecided claims (worst case owed).
- Approved liability = sum of approved amounts.
- Workload = open claims and their value per officer, plus the unassigned count.

## Out of scope
- Angular frontend (time; backend prioritised as the brief advises)
- Real auth, and claimants seeing only their own claims
- File uploads, email, settlement/payment step, integration tests