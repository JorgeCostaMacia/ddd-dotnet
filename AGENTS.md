# ddd-dotnet — working in this repo

DDD building blocks for .NET — value objects with their FluentValidation validators, aggregates, entities, domain events and the domain exception hierarchy — each scoped to a single concern and shipped independently on NuGet under `JorgeCostaMacia.DDD.*`. The old ids stay on nuget.org, deprecated in favour of these. The package ids match their namespaces (`JorgeCostaMacia.DDD.<X>`), and the prefix names the repo, as `JorgeCostaMacia.Quartz.*` and `JorgeCostaMacia.Serilog` do.

## Features start with a plan

Every `feat` and every breaking change starts with an OpenSpec change (`/create-plan` or `/openspec-propose`): specs and a `plan.md`, which a person approves before any code. Each run of `/implement-plan-phase` or `/openspec-apply-change` implements one phase in its own pull request, and the last phase archives the change. Fixes, chores and dependency updates do not need a plan. OpenSpec's skills live on each machine, not in the repository: on a new machine, run `openspec init --tools claude --scope global` once, and `openspec update` after each CLI update.

## Layout

- `src/JorgeCostaMacia.DDD.<Package>/` — one package per folder. `test/JorgeCostaMacia.DDD.<Package>.Tests/` — its tests, mirroring the package's folders (`Domain/`); the convention tests over a whole assembly (the factory surface, `ToString`, the validation exception shapes, each validator raises its own exception, the UUIDv7 codes) sit at the suite's root. `DomainEvent` and `Entity` are marker interfaces with nothing to test. `docs/` — how to use the packages, one page per topic (the API that the package READMEs link to), with the examples as code blocks. `assets/` — icons + social preview.
- **3-tier `Directory.Build.props`**: **root** (repo identity — Authors / Company / Copyright / Repository — + the single lockstep `VersionPrefix`; TFMs `net10.0;net11.0`; ImplicitUsings, Nullable, AnalysisLevel, EnforceCodeStyleInBuild, TreatWarningsAsErrors, the NuGet audit; `IsPackable` false by default) → **`src/`** (`IsPackable` true, package-output: icon / readme / license, SourceLink, symbols, `GenerateDocumentationFile`, pack of LICENSE/COPYRIGHT/icon/README) → **`test/`** (test settings). Each `src` csproj declares **only** `Description` / `PackageTags` and its references; everything else is inherited from the props (don't restate it).
- **Namespaces** are `JorgeCostaMacia.DDD.<Package>.Domain`: the assembly name gives the root, the folder the rest, and the analyzers keep them matched. Inside them, `Exception` is also the namespace `JorgeCostaMacia.DDD.Exception`, so the BCL type is written `System.Exception`.

## Targets & stack

- TFMs: **`net10.0;net11.0`**, the .NET versions that Microsoft supports, so each consumer gets an assembly built against its own runtime's APIs. A version leaves the list when it reaches end of support, and a new one joins when it ships. net6/7/8/9 were dropped as they reached EOL — net8 and net9 both in November 2026 — and the last release that targeted them is **6.0.6**, under the old `JorgeCostaMacia.<X>` ids, which stays on nuget.org for anyone pinned to a down-level runtime. **No per-TFM conditional** (`#if NET11_0_OR_GREATER`): every target compiles the same source. Add one only when an API of the newer runtime is worth it, and say why.
- FluentValidation: the validators of `ValueObject` and the failure list `Exception`'s `ValidationException` carries. The only third-party dependency of the packages.
- Tests: **xUnit v4 (the `xunit.v3` package, 4.x) on Microsoft.Testing.Platform v2 (MTP)** — test projects are `OutputType=Exe`, `dotnet test` runs MTP because the root **`global.json`** opts in, and `xunit.runner.visualstudio` is referenced for IDE discovery, as `testing-dotnet` sets up. Running them needs the **.NET 11 SDK**, which builds both targets, and the **.NET 10 runtime** for the `net10.0` run: `dotnet test` runs every test project once per target.
- Source is **UTF-8 without BOM** (`.editorconfig` `charset = utf-8`). camelCase locals, PascalCase types, I-prefixed interfaces. Copyright year stays **2023** (deliberate — don't bump).
- **Explicit types everywhere — spell the type out.** Never `var`, never target-typed `new()`, never collection expressions `[]`: write `new Foo(...)`, `new byte[] { ... }`, `new List<T> { ... }`, `Array.Empty<T>()`. The `.editorconfig` sets all three to explicit, but only `var` is analyzer-enforced — the analyzer never reports the implicit forms. The build (`dotnet-build-nuget` from github-workflows) guards target-typed `new(` and implicit `new[]` with a **grep step** that fails the build, and collection expressions `[…]` with a second one (`code-style-dotnet`'s pattern: attributes, indexers, array types and list patterns never match it). Do not introduce any of them.

## The public API and its docs

[docs/value-objects.md](docs/value-objects.md) is the contract of the value objects: the four factories (`From`, `FromOrNull`, `Create`, `CreateOrNull`), `Convert`, and what each base validator checks. A contract test (`ValueObjectCreationSurfaceTests`) scans the assembly by reflection and fails if a value object misses a factory. The nine bases that derive from another base (`EmailValueObject : StringValueObject`, `PageSizeValueObject : IntValueObject`, `DateTimeUtcValueObject : DateTimeValueObject`, …) declare all four with **`static new`**, because a static factory that returns the derived type cannot be inherited; `CS0109` would report a `new` that hides nothing, and the build carries zero warnings.

A change to the public API changes, in the same pull request, the page of `docs/` that describes it and its code blocks, and the package README when its example uses it.

## Inter-package dependencies

Packages reference each other via **`ProjectReference`** (ValueObject → Exception, Aggregate → DomainEvent). `dotnet pack` turns each `ProjectReference` into a NuGet `<dependency>` at the sibling's version, so the dependency graph still ships in the nuspec — but you build against local source and **release everything together** (no phased, tier-by-tier publishing). Don't reintroduce `PackageReference` between these packages.

Nothing here depends on another `JorgeCostaMacia.*` repo. Other repos depend on this one, through the published packages: bus-dotnet's transports on `DDD.DomainEvent` (their `Event` implements `IDomainEvent`), http-dotnet on `DDD.Exception` (it maps the hierarchy to ProblemDetails). A breaking change here is a major for them too.

## Dependencies — Central Package Management

Third-party package versions are centralized in **`Directory.Packages.props`** (repo root, `ManagePackageVersionsCentrally=true`): add or bump them **there** as `<PackageVersion>`, and reference packages in csproj **without** a `Version`. (Inter-package deps are `ProjectReference`, not packages — see above — so CPM doesn't manage them.)

**The strict gates are on**: `TreatWarningsAsErrors` and the NuGet vulnerability audit on every restore (direct and transitive, every severity), so any warning — an advisory included — fails the build. The fix is a version bump or a transitive override in CPM, never `NoWarn`. The root `nuget.config` clears every inherited source and keeps nuget.org alone: this library consumes nothing else, and an inherited second source would raise `NU1507`. It is **deny-read** for agents — hand changes to it to the user.

## CI / publishing

The workflows call the reusable ones of [github-workflows](https://github.com/JorgeCostaMacia/github-workflows) (`@v4`). `pull-request.yml` checks the title and the description of every pull request to `main` and to `release/<major>.x` with `github-pull-request` (a Conventional Commit title, and a breaking change marked in both), again on every edit. `pull-request-code.yml` runs `dotnet-build-nuget` (the explicit-types and collection-expression greps, build, the `dotnet format` check, test, pack — no publish) only when the code changes. `release.yml` runs on each push to `main` and to `release/<major>.x`: `github-release-please` keeps the release pull request up to date with the token of the App `jorgecostamacia-release` (environment `release`), so the release pull request runs its checks; then `dotnet-build-nuget` builds again, from the commit of the release when the run created one, and the `publish` job pushes the `nuget` artifact to nuget.org with Trusted Publishing (`NuGet/login`, OIDC). A merge that makes no release publishes the prerelease `X.Y.Z-dev.<run>`; the merge of the release pull request creates the tag `vX.Y.Z` and its GitHub Release, and publishes `X.Y.Z`. The publish job stays here because the nuget.org policy names this repo's `release.yml`. It runs in the **`nuget` environment**: it accepts only `main` and `release/*.x`, each publish shows under Deployments, and the nuget.org Trusted Publishing policy names it, so a token minted outside it cannot publish. Merging is the approval to publish: the environment asks for no second one.

The actions that `release.yml` uses directly (`actions/download-artifact`, `NuGet/login`) are pinned by commit SHA, with the version as a comment, and the repository setting requires it. `.github/dependabot.yml` proposes the updates of the actions (`ci(deps)`) and of `Directory.Packages.props` (`fix(deps)`, which reaches consumers, so it makes a release) to `main`. The test packages (`xunit*`) come in a group of their own, and their pull request is retitled `build(deps)`, which makes no release, before the merge, with a 3-day wait, like the package age of `build-dotnet`. A major of FluentValidation is ignored: it changes the base of every validator that consumers write, so it comes by hand, as a breaking change.

## Branching & releases — git-workflow

This repository follows the **`git-workflow` skill** of [agent-harness](https://github.com/JorgeCostaMacia/agent-harness) for every branch, pull request, release and tag — never improvise. Every change enters `main` through a pull request, squashed; nothing is committed to it directly, and the ruleset of `main` enforces it.

- A change → a branch from `main` with a flat name (`<name>-<YYYYMMDDHHmm>`) → a pull request to `main` whose title is a Conventional Commit, because the squash turns it into the commit on `main`. The title sets the version: a breaking change is a major, a `feat` a minor, a `fix`, `perf` or `revert` a patch, and the other types make no release.
- Release → release-please keeps the pull request `chore(main): release X.Y.Z`, with the bump of the **single** `VersionPrefix` in the root `Directory.Build.props` (all packages version in lockstep) and the `CHANGELOG.md` entry. The person merges it when they want a release; the run creates the tag and the Release and publishes the packages. Nobody bumps the version by hand.
- A fix for an old major → `release/<major>.x`, as `git-workflow` says.
- The agent never pushes to `main`, never merges a pull request unless the person asks for that merge, never creates a tag, and gives the person the push command when a push is denied.

## Git etiquette

- Commit under **your own identity** — don't hardcode anyone's name/email.
- Keep history clean — **no** `Co-Authored-By` / AI-assistant trailers in commits or messages.
- Commit messages and pull request titles follow the `git-commit` skill (Conventional Commits).
- Permissions: `.claude/settings.json` is a copy of [agent-settings](https://github.com/JorgeCostaMacia/agent-settings). It asks before a push, so the agent does every local step and gives the person the push command.

## Relevant skills

Skills that apply to this repo — let them trigger, or invoke explicitly. The first group is from `jorgecostamacia-code-skills` ([code-harness](https://github.com/JorgeCostaMacia/code-harness): each `-dotnet` skill brings the generic one it realizes) and `jorgecostamacia-agent-skills` ([agent-harness](https://github.com/JorgeCostaMacia/agent-harness): git, planning and writing); the rest from `dotnet-agent-skills` (the `dotnet/skills` marketplace).

A skill listed here but missing on this machine is one command away: `claude plugin marketplace add JorgeCostaMacia/code-harness` (or `JorgeCostaMacia/agent-harness`, `dotnet/skills`) once, then `claude plugin install <plugin>@<marketplace>` (for example `dotnet@jorgecostamacia-code-skills`, `git@jorgecostamacia-agent-skills`).

- **`ddd-dotnet`** (with **`ddd`**) — the patterns this library realizes: the four-factory surface and why every factory is declared, `Convert` as the one place a value is altered, no coercion and no defaults, the aggregate's `From`/`Create`, the exception family with its UUIDv7 codes, events on the root. The concrete API is this repository's `docs/`.
- **`validation-dotnet`** — the validators: one per validated thing, per-call `Create()` chains with `Include`/`SetValidator`, no `Cascade`, `RaiseValidationException` raising the typed exception. What each base validator of this library checks is in `docs/value-objects.md`.
- **`testing-dotnet`** (with **`testing`**) — xUnit v4 (the `xunit.v3` package) on Microsoft.Testing.Platform, the test project layout, convention tests over a kind of type (the factory surface, the distinct exception codes).
- **`code-style-dotnet`** — how the C# is written: explicit types, the 120-column width with declarations and constructions vertical, comments wrapped too, naming, the gates.
- **`build-dotnet`** — the three-tier `Directory.Build.props`, the single `VersionPrefix`, CPM, the three-day package age, the NuGet audit as a build gate, the library's packing metadata, and the `nuget.config` base.
- **`clean-architecture`** / **`solid`** — the inward dependency rule behind the `Domain` namespaces, and design review of the public surface.
- **`git-workflow`** — all branch, pull request, release and tag work.
- **`git-commit`** / **`create-pull-request`** — commit messages and pull request bodies.
- **`markdown`** — how every `.md` here is written, the package READMEs included: one paragraph per line, never wrapped by hand.
- **`dotnet`** — C# language server + general .NET development.
- **`dotnet-msbuild`** — `Directory.Build.props`, project-file quality, CPM.
- **`dotnet-nuget`** — dependency management.
- **`dotnet-test`** / **`dotnet-test-migration`** — tests; the xUnit v4 / MTP v2 setup.
- **`dotnet-upgrade`** — target-framework migrations.

Not relevant to this repo (skip): `efcore-dotnet` / `efcore-postgres-dotnet` (the mapping of these types is the consuming service's — value objects through `ComplexProperty` over `.Value`), `logging-dotnet`, `messaging` / `bus-dotnet` / `bus-kafka-dotnet` / `bus-rabbitmq-dotnet`, `clean-architecture-dotnet` (no modules or composition contexts here), `dotnet-aspnetcore` (that's http-dotnet), `dotnet-data`, `dotnet-ai`, `dotnet-maui`, `dotnet-blazor`, `dotnet-template-engine`, `dotnet11`, `dotnet-diag`, `dotnet-advanced`.

## Build & test

```bash
dotnet format ddd-dotnet.slnx                  # apply .editorconfig (using order, whitespace) — run before committing
dotnet build  ddd-dotnet.slnx -c Release
dotnet test   ddd-dotnet.slnx -c Release       # MTP v2 via global.json, once per target (needs the .NET 11 SDK and the .NET 10 runtime); --logger is VSTest-only (MTP0001)
dotnet pack   ddd-dotnet.slnx -c Release        # packs all packable; tests are IsPackable=false
```

The tests need nothing external.

Run **`dotnet format` before committing** — it applies the `.editorconfig` (using ordering, whitespace, line endings), the CLI equivalent of Visual Studio's *Code Cleanup*, and it is the normalizer for a `.cs` a shell tool wrote with LF. The build checks it with `dotnet format --verify-no-changes --no-restore`: the solution is clean, so the check only ever fails on what the push itself brought. `.gitattributes` checks `*.cs` out as CRLF (`eol=crlf`), so the Linux runner sees what the `.editorconfig` requires.
