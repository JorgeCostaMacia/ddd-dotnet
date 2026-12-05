# JorgeCostaMacia.DDD.Aggregate

The base of an **aggregate root**. It collects the domain events of a unit of work and hands them over once, for persistence and publication.

[![NuGet](https://img.shields.io/nuget/v/JorgeCostaMacia.DDD.Aggregate.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Aggregate/)
[![Downloads](https://img.shields.io/nuget/dt/JorgeCostaMacia.DDD.Aggregate.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Aggregate/)
[![Build](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml)
[![License](https://img.shields.io/github/license/JorgeCostaMacia/ddd-dotnet.svg)](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/LICENSE.txt)

---

## Install

```bash
dotnet add package JorgeCostaMacia.DDD.Aggregate
```

## Usage

```csharp
using JorgeCostaMacia.DDD.Aggregate.Domain;
using JorgeCostaMacia.DDD.DomainEvent.Domain;

internal sealed class Order : Aggregate
{
    public Guid Id { get; init; }

    public OrderReference Reference { get; init; }

    public OrderPlacedAt PlacedAt { get; init; }

    // ... the constructor, From, Create and Validate
}

internal sealed class PlaceOrder
{
    public void Handle(Order order)
    {
        order.AddEvent(new OrderPlacedEvent(
            order.Id,
            order.Reference,
            order.PlacedAt));

        // ... save the order, then: the pending events, once
        IEnumerable<IDomainEvent> events = order.PullEvents();
    }
}
```

`Order`, its value objects and `OrderPlacedEvent` are the example of [Aggregates, entities and events](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/aggregates.md).

## Documentation

- [Aggregates, entities and events](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/aggregates.md): the root, `From` and `Create`, and when to pull the events.
- [Validation](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/validation.md): the aggregate's validator, which composes the validators of its parts.

## Requirements

A project on **.NET 10** or **.NET 11**.

Depends on [JorgeCostaMacia.DDD.DomainEvent](https://www.nuget.org/packages/JorgeCostaMacia.DDD.DomainEvent/).

## About

`JorgeCostaMacia.DDD.Aggregate` is part of **[ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)**: DDD building blocks for .NET, with value objects and their FluentValidation validators, aggregates, entities, domain events and the domain exception hierarchy, each package scoped to a single concern.

- **Repository:** [github.com/JorgeCostaMacia/ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)
- **Issues & requests:** [open an issue](https://github.com/JorgeCostaMacia/ddd-dotnet/issues)
- **Contributing:** [CONTRIBUTING.md](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/CONTRIBUTING.md)
- **Security:** [report a vulnerability](https://github.com/JorgeCostaMacia/ddd-dotnet/security/advisories/new)

**Author:** Jorge Costa Maciá

- [LinkedIn](https://www.linkedin.com/in/jorge-costa-macia-842817164/)
- [GitHub](https://github.com/JorgeCostaMacia/)
- [Bitbucket](https://bitbucket.org/jorgecostamacia/)
