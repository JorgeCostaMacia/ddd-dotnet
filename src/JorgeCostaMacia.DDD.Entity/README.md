# JorgeCostaMacia.DDD.Entity

The `IEntity` marker for **entities**: objects that keep one identity through every change of their state. **No dependencies.**

[![NuGet](https://img.shields.io/nuget/v/JorgeCostaMacia.DDD.Entity.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Entity/)
[![Downloads](https://img.shields.io/nuget/dt/JorgeCostaMacia.DDD.Entity.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Entity/)
[![Build](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml)
[![License](https://img.shields.io/github/license/JorgeCostaMacia/ddd-dotnet.svg)](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/LICENSE.txt)

---

## Install

```bash
dotnet add package JorgeCostaMacia.DDD.Entity
```

## Usage

```csharp
using JorgeCostaMacia.DDD.Entity.Domain;

internal sealed class Customer : IEntity
{
    public Guid Id { get; init; }
}
```

Two entities with the same identity are the same entity, whatever their other values. A value object, instead, is equal to another one by its value.

## Documentation

- [Aggregates, entities and events](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/aggregates.md): entities, aggregate roots and their events.
- [samples/Shop](https://github.com/JorgeCostaMacia/ddd-dotnet/tree/main/samples/Shop): an application with an `Orders` module that uses every package together.

## Requirements

The **.NET 10** or **.NET 11** SDK.

## About

`JorgeCostaMacia.DDD.Entity` is part of **[ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)**: DDD building blocks for .NET, with value objects and their FluentValidation validators, aggregates, entities, domain events and the domain exception hierarchy, each package scoped to a single concern.

- **Repository:** [github.com/JorgeCostaMacia/ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)
- **Issues & requests:** [open an issue](https://github.com/JorgeCostaMacia/ddd-dotnet/issues)
- **Contributing:** [CONTRIBUTING.md](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/CONTRIBUTING.md)
- **Security:** [report a vulnerability](https://github.com/JorgeCostaMacia/ddd-dotnet/security/advisories/new)

**Author:** Jorge Costa Maciá

- [LinkedIn](https://www.linkedin.com/in/jorge-costa-macia-842817164/)
- [GitHub](https://github.com/JorgeCostaMacia/)
- [Bitbucket](https://bitbucket.org/jorgecostamacia/)
