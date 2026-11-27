# Design Decisions

## Architecture
- Modular monolith: one ASP.NET Core API with clear internal sections (claims, staff, events).
  Chosen because the scope fits one sprint, and splitting into microservices would add
  deployment complexity without benefit at this scale.

## Database
- PostgreSQL 16 run through Docker Compose, so the reviewer can start it with one command.
- Entity Framework Core for data access and migrations.

## Communication
- REST for commands and queries (submit claim, review claim, decide).
- Kafka for events (ClaimSubmitted, ClaimAssigned, DecisionMade), added after the core API works.

## Claim lifecycle
Submitted -> Assigned -> UnderReview -> (InfoRequested -> UnderReview) -> Approved | Rejected
Invalid transitions are rejected by the domain model, not just by the API layer.

## Out of scope (for now)
- Real file storage, email notifications, production-grade authentication.

- Auth is a header-based role stub (X-Role), not real security. In production this would be JWT/OAuth with roles from the identity provider, and claimants could only see their own claims. I chose a stub to spend time on the claim lifecycle.