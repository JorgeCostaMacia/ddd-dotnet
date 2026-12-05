# JorgeCostaMacia.DDD.Exception

A small hierarchy of **domain exceptions**: validation, not found, already exists and business errors. Each one carries an occurrence id, its type, a fixed code, an HTTP status and the time, to trace it across logs and API responses.

[![NuGet](https://img.shields.io/nuget/v/JorgeCostaMacia.DDD.Exception.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Exception/)
[![Downloads](https://img.shields.io/nuget/dt/JorgeCostaMacia.DDD.Exception.svg)](https://www.nuget.org/packages/JorgeCostaMacia.DDD.Exception/)
[![Build](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/JorgeCostaMacia/ddd-dotnet/actions/workflows/release.yml)
[![License](https://img.shields.io/github/license/JorgeCostaMacia/ddd-dotnet.svg)](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/LICENSE.txt)

---

## Install

```bash
dotnet add package JorgeCostaMacia.DDD.Exception
```

## Usage

```csharp
using JorgeCostaMacia.DDD.Exception.Domain;

throw new OrderNotFoundException(orderId);
// Message: "<occurrence id>/OrderNotFoundException => Order <id> was not found."
// AggregateCode: the fixed code of OrderNotFoundException; AggregateHttpCode: 404
```

`OrderNotFoundException` is the concrete exception of [Exceptions](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/exceptions.md): it derives from `NotFoundException`.

The types are abstract: a bounded context derives one concrete exception for each error it can raise, with a fixed UUIDv7 code of its own.

| Type | For | Default HTTP status |
| --- | --- | --- |
| `DomainException` | the root of the hierarchy | 500 |
| `ValidationException` | validation failures (`Validations`) | 400 |
| `NotFoundException` | a thing that does not exist | 404 |
| `ExistException` | a thing that already exists | 409 |
| `ErrorException` | business errors (`Errors`) | 400 |

## Documentation

- [Exceptions](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/docs/exceptions.md): the metadata, the fixed code, and the two constructors of a concrete exception.

## Requirements

A project on **.NET 10** or **.NET 11**.

Depends on [FluentValidation](https://www.nuget.org/packages/FluentValidation/).

## About

`JorgeCostaMacia.DDD.Exception` is part of **[ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)**: DDD building blocks for .NET, with value objects and their FluentValidation validators, aggregates, entities, domain events and the domain exception hierarchy, each package scoped to a single concern.

- **Repository:** [github.com/JorgeCostaMacia/ddd-dotnet](https://github.com/JorgeCostaMacia/ddd-dotnet)
- **Issues & requests:** [open an issue](https://github.com/JorgeCostaMacia/ddd-dotnet/issues)
- **Contributing:** [CONTRIBUTING.md](https://github.com/JorgeCostaMacia/ddd-dotnet/blob/main/CONTRIBUTING.md)
- **Security:** [report a vulnerability](https://github.com/JorgeCostaMacia/ddd-dotnet/security/advisories/new)

**Author:** Jorge Costa Maciá

- [LinkedIn](https://www.linkedin.com/in/jorge-costa-macia-842817164/)
- [GitHub](https://github.com/JorgeCostaMacia/)
- [Bitbucket](https://bitbucket.org/jorgecostamacia/)
