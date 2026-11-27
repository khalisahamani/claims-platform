# AI Journal

## Entry 1: Setup and stack choice
- Prompt: asked AI to explain the test and what to install.
- AI suggested: .NET or Spring Boot, VS Code, Docker for Postgres/Kafka.
- Decision: chose .NET 8 (my choice).
- Issue: Swagger page failed to render. I pinned Swashbuckle to 6.6.2 (only if you did this).

## Entry 2: Design and lifecycle
- Prompt: asked AI to design the claim data model and status flow.
- AI suggested: modular monolith, PostgreSQL + EF Core, a 6-state lifecycle.
- My decision: accepted / changed (write what you changed and why).

## Entry 3: Claim endpoints
- Prompt: asked AI for the claim lifecycle endpoints.
- AI gave: minimal API endpoints with a shared Transition helper (invalid move -> 409).
- Issue: build failed with CS0841. AI's instruction didn't say where to put
  app.MapClaimEndpoints(); I had it before builder.Build(). Fixed the order.
- Accepted the template weather sample removal after asking why; it's unused code I couldn't defend.

## Entry 4: Roles and dashboard
- AI gave: header-based role filter (X-Role) and a dashboard endpoint.
- Issue: I put .RequireRole after a semicolon; build failed. Fixed the chaining.
- Mistake caught: I sent two X-Role headers per request; that combines to
  "staff,claimant" and gets 403. Corrected to one role per request.
- Overrode: AI rewrote my whole claims.http test file. I rejected that and kept
  my original with only the role headers added (smaller, I understand every line).
- Decision: header stub instead of JWT, to spend time on the lifecycle. Documented as not real security.

## Entry 5: Kafka
- AI gave: a publisher, a background consumer, and changes to every endpoint.
- Caught in review: the decide route used `pub` without declaring it, and submit didn't publish at all.
- Tested failure: stopped Kafka, submitted a claim -> still 201, publish failure logged as a warning.
  Accepted the "Kafka down must not break the API" design.

## Entry 6: Tests and scope
- AI gave: state machine unit tests (valid, invalid, final states, failed transition keeps status).
- Decision: no Angular frontend. Near the 5h cap; the brief prefers a strong backend over a rushed frontend.