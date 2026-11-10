---
knowledge_container:
  methodology: me-defense-in-depth
  role: development-lead
  charter-heading: Defense-in-Depth Validation
  layers-headings:
    10-knowledge:
    - Why Multiple Layers
    - The Four Layers
    - 'Layer 1: Frontend Input Validation (Entry Point)'
    - 'Layer 2: FluentValidation (MediatR Pipeline)'
    - 'Layer 3: Handler / Domain Guard Clauses (Business Logic)'
    - 'Layer 4: MassTransit Consumer Guards (Cross-Service Boundaries)'
    - When to Apply
    - Key Insight
    20-methodology: Integration with Bug-Fix Workflow
    30-assets: 'Example: Incident Assigned to Deleted User'
  evaluations:
    knowledge:
      What guidance does Defense-in-Depth Validation provide?: Accurately applies the
        documented guidance from the source.
    boundary:
      When should Defense-in-Depth Validation not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---
# Defense-in-Depth Validation

Supporting technique for the bug-fix workflow. Use after finding a root cause to make the bug structurally impossible to recur.

**Core principle:** Validate at EVERY layer data passes through. Make the bug structurally impossible.

## Why Multiple Layers

Single validation: "We fixed the bug."
Multiple layers: "We made the bug impossible."

Different layers catch different failure modes:
- Frontend input validation catches malformed user input
- FluentValidation (pipeline) catches invalid commands before the handler runs
- Handler guard clauses catch domain rule violations
- EF constraints / DB-level checks catch data integrity issues at persistence

## The Four Layers

### Layer 1: Frontend Input Validation (Entry Point)
Reject obviously invalid input before it leaves the browser.

```typescript
// Angular Reactive Form with validators
this.form = this.fb.group({
  name: ['', [Validators.required, Validators.maxLength(200)]],
  locationCode: ['', [Validators.required, Validators.pattern(/^[A-Z]{3}-\d{4}$/)]],
});

// In the component — disable submit until form is valid
onSubmit(): void {
  if (this.form.invalid) return;
  this.store.dispatch(createFactory({ request: this.form.getRawValue() }));
}
```

### Layer 2: FluentValidation (MediatR Pipeline)
Catch invalid commands before the handler runs — enforced for every request by the pipeline behavior.

```csharp
public class CreateFactoryCommandValidator : AbstractValidator<CreateFactoryCommand>
{
    public CreateFactoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200);

        RuleFor(x => x.LocationCode)
            .NotEmpty()
            .Matches(@"^[A-Z]{3}-\d{4}$").WithMessage("Location code must be in format ABC-1234.");
    }
}
```

This layer runs even if the frontend is bypassed (Postman, curl, service-to-service calls).

### Layer 3: Handler / Domain Guard Clauses (Business Logic)
Enforce business rules inside the handler — things FluentValidation cannot check because they require DB state.

```csharp
public async Task<List<IncidentDto>> Handle(GetIncidentDetailsCommand request, CancellationToken cancellationToken)
{
    ArgumentNullException.ThrowIfNull(request);

    var incident = await dbContext.Incidents
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == request.IncidentId, cancellationToken);

    if (incident is null)
        throw new NotFoundException($"Incident {request.IncidentId} not found.");

    if (!currentUserService.HasAccessTo(incident))
        throw new ForbiddenException("Current user does not have access to this incident.");

    // ... proceed
}
```

Guard clauses go at the top. Fail fast, no nesting.

### Layer 4: MassTransit Consumer Guards (Cross-Service Boundaries)
Validate incoming messages before processing — messages can arrive from any service and must not be trusted blindly.

```csharp
public class IncidentCreatedConsumer : IConsumer<IncidentCreatedEvent>
{
    public async Task Consume(ConsumeContext<IncidentCreatedEvent> context)
    {
        var message = context.Message;

        if (message.IncidentId == Guid.Empty)
        {
            // Log and skip — do not throw (would trigger retry loop)
            logger.LogWarning("Received IncidentCreatedEvent with empty IncidentId. Skipping.");
            return;
        }

        if (message.OccurredAt > DateTimeOffset.UtcNow.AddMinutes(5))
        {
            logger.LogWarning("Received IncidentCreatedEvent with future timestamp {Ts}. Skipping.", message.OccurredAt);
            return;
        }

        // Process...
    }
}
```

**Key rule for consumers:** Do NOT throw on invalid message shape — that triggers infinite retries. Log and return.

## When to Apply

After finding any bug, ask:

1. **Trace the data flow** — where did bad data originate? Where was it consumed?
2. **Map all checkpoints** — list every layer the data passed through (Angular form → action → effect → API → Traefik → handler → DB)
3. **Add validation at each layer** — form, FluentValidation, handler guard, consumer guard
4. **Verify each layer independently** — bypass layer 1 (Postman), verify layer 2 still catches it

## Example: Incident Assigned to Deleted User

Bug: Handler throws `NullReferenceException` when processing an assignment to a user that was deactivated between the form submit and the handler running.

**Data flow:**
1. Angular form submits `AssignIncidentCommand { IncidentId, AssigneeUserId }`
2. FluentValidation checks `AssigneeUserId` is not empty — passes
3. Handler loads `Incident`, then calls `userService.GetUser(AssigneeUserId)`
4. User was deactivated 2 seconds ago — service returns `null`
5. Handler accesses `user.Email` → **NullReferenceException**

**Four layers added:**
- Layer 1: Angular form pre-validates assignee from a dropdown of active users only
- Layer 2: FluentValidation checks `AssigneeUserId != Guid.Empty`
- Layer 3: Handler guard: `if (user is null) throw new NotFoundException(...)` before accessing user properties
- Layer 4: If assignment flows through a MassTransit event, consumer checks user exists before processing

**Result:** Null user unreachable in the handler. All paths validated.

## Key Insight

All four layers are necessary. Each catches bugs the others miss:
- Frontend validation catches user mistakes early (good UX)
- FluentValidation catches bypassed frontends and service-to-service calls
- Handler guard clauses catch race conditions and business rule violations
- Consumer guards prevent message-driven failures and infinite retry loops

**Don't stop at one validation point.** Add checks at every layer the data passes through.

## Integration with Bug-Fix Workflow

After Phase 3 (Fix) in the bug-fix workflow:
1. Apply root-cause-tracing to find the source
2. Fix the root cause
3. Apply defense-in-depth at each layer the bad data passed through
4. Proceed to Phase 4 (Verify) with all layers in place
