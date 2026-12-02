# Tasks

## 1. A time of day value object in the package

- [x] 1.1 Write `test/JorgeCostaMacia.DDD.ValueObject.Tests/Domain/TimeValueObjectTests.cs` test first, in the shape of `DateValueObjectTests.cs`, with the cases of the design's test strategy, and verify each fails for the right reason before its code exists
- [x] 1.2 Add `src/JorgeCostaMacia.DDD.ValueObject/Domain/TimeValueObjectValidationException.cs`, copied from `DateValueObjectValidationException.cs`, with a newly minted UUIDv7 code, and verify `ValueObjectValidationExceptionTests` passes with it
- [x] 1.3 Add `src/JorgeCostaMacia.DDD.ValueObject/Domain/TimeValueObjectValidator.cs`, copied from `IntValueObjectValidator.cs` (no rule), and verify `ValueObjectValidatorRaiseTests` passes
- [x] 1.4 Add `src/JorgeCostaMacia.DDD.ValueObject/Domain/TimeValueObject.cs`, copied from `DateValueObject.cs`, with the factories, the `Convert` family, the implicit operator and the invariant ISO `ToString`, and verify `TimeValueObjectTests`, `ValueObjectCreationSurfaceTests` and `ValueObjectToStringTests` pass
- [x] 1.5 Add `TimeOnly` to the list of primitives in `src/JorgeCostaMacia.DDD.ValueObject/README.md`, one paragraph per line as `markdown` asks
- [x] 1.6 Run `dotnet format ddd-dotnet.slnx --verify-no-changes`, `dotnet build ddd-dotnet.slnx -c Release`, `dotnet test ddd-dotnet.slnx -c Release` and the explicit-types guard of `dotnet-build-nuget`, and fix what fails
- [x] 1.7 Stop and present the phase to the person: the tests, the public surface and the pull request to `develop`

## 2. The house skills list the new type

- [ ] 2.1 In `JorgeCostaMacia/code-harness`, add `Time` to the base validators that carry no rule in `.agents/skills/validation-dotnet/SKILL.md`, and verify the list matches the validators in `src/JorgeCostaMacia.DDD.ValueObject/Domain/`
- [ ] 2.2 In the same repository, name `TimeValueObject` in the table of value object types of `.agents/skills/ddd-dotnet/SKILL.md`
- [ ] 2.3 Run that repository's checks (`claude plugin validate .`, Markdown per `markdown`), and fix what fails
- [ ] 2.4 Stop and present the phase to the person: the diff and the pull request in `JorgeCostaMacia/code-harness`

## Workflow follow-up

- Archive the change (`openspec archive`) in the pull request of the last phase, once its checks pass.
- Close JorgeCostaMacia/agent-backlog#3 when the last phase is merged.
