<p align="center">
  <img src="https://raw.githubusercontent.com/JorgeCostaMacia/ddd-dotnet/main/assets/social-preview.png" width="100%" alt="ddd-dotnet" />
</p>

# ddd-dotnet

> DDD building blocks for .NET — value objects with their FluentValidation validators, aggregates, entities, domain events and a domain exception hierarchy — each scoped to a single concern and shipped independently under `JorgeCostaMacia.DDD.*`.

[![License](https://img.shields.io/github/license/JorgeCostaMacia/ddd-dotnet.svg)](LICENSE.txt)
[![Release](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml)

Part of the `JorgeCostaMacia.*` family, alongside [quartz-dotnet](https://github.com/JorgeCostaMacia/quartz-dotnet) (Quartz.NET extensions), [serilog-dotnet](https://github.com/JorgeCostaMacia/serilog-dotnet) (the Serilog baseline), [bus-dotnet](https://github.com/JorgeCostaMacia/bus-dotnet) (messaging) and [http-dotnet](https://github.com/JorgeCostaMacia/http-dotnet) (ASP.NET Core).

## Requirements

A project on **.NET 10** or **.NET 11**. To build this repository, see [CONTRIBUTING.md](CONTRIBUTING.md).

## Packages

| Package | What it does |
| --- | --- |
| [JorgeCostaMacia.DDD.ValueObject](https://www.nuget.org/packages/JorgeCostaMacia.DDD.ValueObject/) | Immutable typed value objects (primitives, semantic types, paging, ordering) with their FluentValidation validators and the four-factory surface (`From`, `FromOrNull`, `Create`, `CreateOrNull`). |
| [JorgeCostaMacia.DDD.Aggregate](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Aggregate/) | The aggregate root base, which collects `IDomainEvent`s for a pull-and-publish unit of work. |
| [JorgeCostaMacia.DDD.Entity](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Entity/) | `IEntity` marker — identity-based entities. |
| [JorgeCostaMacia.DDD.DomainEvent](https://www.nuget.org/packages/JorgeCostaMacia.DDD.DomainEvent/) | `IDomainEvent` marker — transport-agnostic domain events. |
| [JorgeCostaMacia.DDD.Exception](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Exception/) | The domain exception hierarchy (`Validation`, `NotFound`, `Exist`, `Error`) with traceable metadata. |

## Documentation

[docs/](docs) explains each part: [value objects](docs/value-objects.md), [validation](docs/validation.md), [aggregates, entities and events](docs/aggregates.md) and [exceptions](docs/exceptions.md), with code blocks for each package.

## Upgrading

What each version asks of you, when it asks anything, and what it changes are in [CHANGELOG.md](CHANGELOG.md). Every run on `main` that makes no release also publishes a prerelease, `X.Y.Z-dev.<run>`, to try a change before its release; depend only on the stable versions. The runs go one at a time: after quick merges, only the last one publishes, and its prerelease has the changes of the ones before.

## Contact

- [LinkedIn](https://www.linkedin.com/in/jorge-costa-macia-842817164/)
- [GitHub](https://github.com/JorgeCostaMacia/)
- [Bitbucket](https://bitbucket.org/jorgecostamacia/)
