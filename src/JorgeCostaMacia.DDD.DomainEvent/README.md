# JorgeCostaMacia.DDD.DomainEvent

The `IDomainEvent` marker for **domain events**. It has no members and knows no transport. **No dependencies.**

[![NuGet](https://img.shields.io/nuget/v/JorgeCostaMacia.DDD.DomainEvent.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.DomainEvent/)
[![Downloads](https://img.shields.io/nuget/dt/JorgeCostaMacia.DDD.DomainEvent.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.DomainEvent/)
[![Build](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml)
[![License](https://img.shields.io/github/license/JorgeCostaMacia/ddd-dotnet.svg)](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/LICENSE.txt)

---

## Install

```bash
dotnet add package JorgeCostaMacia.DDD.DomainEvent
```

## Usage

```csharp
using JorgeCostaMacia.DDD.DomainEvent.Domain;

internal sealed record OrderPlacedEvent(
    Guid OrderId,
    string Reference,
    DateTime PlacedAt) : IDomainEvent;
```

A messaging library can extend the marker, so its own events fit an aggregate's event list and the domain still names no transport.

## Documentation

- [Aggregates, entities and events](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/aggregates.md): how a root collects its events and when they are published.

## Requirements

A project on **.NET 10** or **.NET 11**.

## About

`JorgeCostaMacia.DDD.DomainEvent` is part of **[ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)**: DDD building blocks for .NET, with value objects and their FluentValidation validators, aggregates, entities, domain events and the domain exception hierarchy, each package scoped to a single concern.

- **Repository:** [github.com/JorgeCostaMacia/ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)
- **Issues & requests:** [open an issue](https://github.com/JorgeCostaMacia/ddd-dotnet/issues)
- **Contributing:** [CONTRIBUTING.md](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/CONTRIBUTING.md)
- **Security:** [report a vulnerability](https://github.com/JorgeCostaMacia/ddd-dotnet/security/advisories/new)

**Author:** Jorge Costa Maciá

- [LinkedIn](https://www.linkedin.com/in/jorge-costa-macia-842817164/)
- [GitHub](https://github.com/JorgeCostaMacia/)
- [Bitbucket](https://bitbucket.org/jorgecostamacia/)
