# Claims Platform (take-home)

Backend for submitting and processing insurance claims. .NET 8 API, PostgreSQL, Kafka.

## Run it
Prerequisites: Docker Desktop, .NET 8 SDK.

    docker compose up -d                      # Postgres + Kafka
    dotnet tool install --global dotnet-ef --version 8.0.11   # once
    dotnet ef database update --project Claims.Api
    dotnet run --project Claims.Api           # http://localhost:5284

Swagger: http://localhost:5284/swagger
Try it: open `claims.http` in VS Code (REST Client extension).
Tests: `dotnet test`

## What's built
- Claim lifecycle: Submitted → Assigned → UnderReview ⇄ InfoRequested → Approved/Rejected, enforced in the domain (invalid moves return 409)
- Claimant: submit claim, view claim, respond to info request
- Staff: queue, assign, review, request info, approve/reject, dashboard (workload per officer, open exposure, approved liability)
- Kafka: every status change publishes `ClaimStatusChanged`; a background consumer handles notifications (logs for now)
- Roles via `X-Role: claimant|staff` header

## Not built (deliberately)
- Real authentication (header stub; production = JWT/OAuth)
- Claimants restricted to their own claims
- Document uploads, emails, settlement/payment step
- Outbox pattern (DB save and Kafka publish are not atomic)
- Angular frontend

See DECISIONS.md for reasoning and AI_JOURNAL.md for the AI log.