---
name: "drop-base-value-object-policies"
description: "Removes the date range and the not-empty rule from the date and UUID base validators, so the policy lives in the value object that derives them."
created_at: "2026-12-08T15:20:00Z"
story: "none"

created_by:
  tool: "Claude Code"
  model:
    name: "Claude Opus"
    version: "5.5"
    reasoning_effort: "low"
---

# Drop the policies of the date and UUID bases

## Goal

The date bases reject dates before 1900 and more than 100 years ahead, and the UUID base rejects `Guid.Empty`. Those rules are policies, and a derived validator can add a rule but never remove one that it includes. So a layer that keeps what its source sent cannot store a `0001-01-01` that arrived. After this change, every base accepts every value of its type, and the consumer writes the range or the not-empty rule in the validator of its own value object.

## Decisions

- The bases with a meaning (`Email`, `Ipv4`, `Json`, `Uri`, the paging and ordering bases) keep their checks: the meaning is why the base exists.
- `Float` and `Double` keep the finite rule: NaN and infinity are not values that System.Text.Json or SQL Server accept, so the rule is technical, not a policy.
- `Byte` keeps "not null": it is the type.
- The discarded alternatives: a wider range (200 years), which still cannot hold `9999-12-31` and stays a policy that nobody can remove; and the range only on `DateTimeUtcValueObject`, which ties a range to a time zone.
- `docs/validation.md` shows the usual range and the not-empty identifier, for a consumer to copy.
- Out of scope: the consumers. A consumer that wants the old rules adds them to its own validators when it takes 13.0.0.

## Phases

### Phase 1: Bases without policies

The four base validators carry no rule, with their tests, the docs and the specs.

**Contracts**

```csharp
// JorgeCostaMacia.DDD.ValueObject: validators with no rule
public DateTimeValueObjectValidator();      // accepts DateTime.MinValue to DateTime.MaxValue
public DateTimeUtcValueObjectValidator(IValidator<DateTimeValueObject> validator);   // includes the base, no rule of its own
public DateValueObjectValidator();          // accepts 0001-01-01 to 9999-12-31
public UuidValueObjectValidator();          // accepts Guid.Empty
```

**Tests**

- `DateTimeValueObjectTests`, `DateTimeUtcValueObjectTests`, `DateValueObjectTests`, `UuidValueObjectTests`: the extremes of each type and the zero dates of other systems are accepted.
- `DateTimeUtcValueObjectValidatorTests`: the range of `docs/validation.md`, added by a derived validator, rejects the zeros and the open-end sentinel.

- [x] Remove the rules of `DateTimeValueObjectValidator`, `DateValueObjectValidator` and `UuidValueObjectValidator`, and update the remarks of `DateTimeUtcValueObjectValidator`.
- [x] Replace the range tests with tests that the bases accept every value, and test the documented range through a derived validator.
- [x] Update the table of the bases in `docs/value-objects.md`, and add the usual range and the not-empty identifier to `docs/validation.md`.
- [x] Run the build, the format check and the tests, and fix what fails.

## Next step

Nothing: the change is implemented and archived in the same pull request.
