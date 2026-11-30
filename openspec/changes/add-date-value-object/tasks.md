# Tasks

## 1. A calendar date value object in the package

- [x] 1.1 Write `test/JorgeCostaMacia.DDD.ValueObject.Tests/Domain/DateValueObjectTests.cs` test first, in the shape of `DateTimeValueObjectTests.cs`, with the cases of the design's test strategy, and verify each fails for the right reason before its code exists
- [x] 1.2 Add `src/JorgeCostaMacia.DDD.ValueObject/Domain/DateValueObjectValidationException.cs`, copied from `DateTimeValueObjectValidationException.cs`, with a newly minted UUIDv7 code, and verify `ValueObjectValidationExceptionTests` passes with it
- [x] 1.3 Add `src/JorgeCostaMacia.DDD.ValueObject/Domain/DateValueObjectValidator.cs`, copied from `DateTimeValueObjectValidator.cs`, with the floor and ceiling over `DateOnly`, and verify `ValueObjectValidatorRaiseTests` and the validation cases of `DateValueObjectTests` pass
- [x] 1.4 Add `src/JorgeCostaMacia.DDD.ValueObject/Domain/DateValueObject.cs`, copied from `DateTimeValueObject.cs`, with the factories, the `Convert` family, the implicit operator and the invariant ISO `ToString`, and verify `DateValueObjectTests`, `ValueObjectCreationSurfaceTests` and `ValueObjectToStringTests` pass
- [x] 1.5 Add `DateOnly` to the list of primitives in `src/JorgeCostaMacia.DDD.ValueObject/README.md`, one paragraph per line as `code-style-md` asks, and verify the README reads the new type
- [x] 1.6 Run `dotnet format ddd-dotnet.slnx --verify-no-changes`, `dotnet build ddd-dotnet.slnx -c Release`, `dotnet test ddd-dotnet.slnx -c Release` and the explicit-types greps of `AGENTS.md`, and fix what fails
- [x] 1.7 Stop and present the phase to the person: the tests, the public surface and the pull request to `develop`

## 2. The house skills list the new type

- [ ] 2.1 In `JorgeCostaMacia/agent-harness`, add the date value object and its validator rule (after 1900, at most a century ahead) to the list of base validators in `plugins/validation-dotnet/SKILL.md`, and verify the list matches the validators in `src/JorgeCostaMacia.DDD.ValueObject/Domain/`
- [ ] 2.2 In the same repository, name `DateValueObject` wherever `plugins/ddd-dotnet/SKILL.md` lists the value object types, and verify no list of types there misses it
- [ ] 2.3 Run that repository's own checks on the two files (its Markdown style per `code-style-md`), and fix what fails
- [ ] 2.4 Stop and present the phase to the person: the diff and the pull request in `JorgeCostaMacia/agent-harness`

## Workflow follow-up

- Archive the change (`/openspec-archive-change`) in the pull request of the last phase, once its checks pass.
- Close JorgeCostaMacia/backlog#2 when the last phase is merged.
