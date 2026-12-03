# JorgeCostaMacia.DDD.ValueObject

Immutable, typed **value objects** for the primitives (numbers, `string`, `bool`, `Guid`, `DateTime`, UTC `DateTime`, `DateOnly`, `TimeOnly`, bytes), for semantic types (email, IPv4, JSON, URI) and for paging and ordering. Each one has the same creation surface, a FluentValidation validator and a typed validation exception.

[![NuGet](https://img.shields.io/nuget/v/JorgeCostaMacia.DDD.ValueObject.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.ValueObject/)
[![Downloads](https://img.shields.io/nuget/dt/JorgeCostaMacia.DDD.ValueObject.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.ValueObject/)
[![Build](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml)
[![License](https://img.shields.io/github/license/JorgeCostaMacia/ddd-dotnet.svg)](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/LICENSE.txt)

---

## Install

```bash
dotnet add package JorgeCostaMacia.DDD.ValueObject
```

## Usage

```csharp
using JorgeCostaMacia.DDD.ValueObject.Domain;

EmailValueObject email = EmailValueObject.Create("user@host.com");   // validated: nothing invalid gets out of Create
EmailValueObject draft = EmailValueObject.From("  user@host.com ");  // trimmed, not validated
EmailValueObject? none = EmailValueObject.CreateOrNull(null);         // the field did not come: null in, null out
string raw = email;                                                  // the primitive, through an implicit operator
```

A value object of your own derives from the base of its primitive and declares the four factories (`From`, `FromOrNull`, `Create`, `CreateOrNull`) and its own validator.

## Documentation

- [Value objects](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/value-objects.md): the four factories, `Convert`, your own value objects, and what each base checks.
- [Validation](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/validation.md): the validator of a value object, and every failure in one exception.
- [samples/Shop](https://github.com/JorgeCostaMacia/ddd-dotnet/tree/main/samples/Shop): an application with an `Orders` module that uses every package together.

## Requirements

The **.NET 10** or **.NET 11** SDK.

Depends on [JorgeCostaMacia.DDD.Exception](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Exception/) and [FluentValidation](https://www.nuget.org/packages/FluentValidation/).

## About

`JorgeCostaMacia.DDD.ValueObject` is part of **[ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)**: DDD building blocks for .NET, with value objects and their FluentValidation validators, aggregates, entities, domain events and the domain exception hierarchy, each package scoped to a single concern.

- **Repository:** [github.com/JorgeCostaMacia/ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)
- **Issues & requests:** [open an issue](https://github.com/JorgeCostaMacia/ddd-dotnet/issues)
- **Contributing:** [CONTRIBUTING.md](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/CONTRIBUTING.md)
- **Security:** [report a vulnerability](https://github.com/JorgeCostaMacia/ddd-dotnet/security/advisories/new)

**Author:** Jorge Costa Maciá

- [LinkedIn](https://www.linkedin.com/in/jorge-costa-macia-842817164/)
- [GitHub](https://github.com/JorgeCostaMacia/)
- [Bitbucket](https://bitbucket.org/jorgecostamacia/)
