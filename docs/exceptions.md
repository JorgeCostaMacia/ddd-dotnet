# Exceptions

`JorgeCostaMacia.DDD.Exception` gives a small hierarchy of abstract domain exceptions. Each one carries metadata to trace it across logs and API responses. A bounded context derives one concrete exception for each error it can raise: an `Orders` module, for example, has `OrderNotFoundException`, `OrderExistException` and a validation exception for each validated type.

## The hierarchy

| Type | For | Default HTTP status |
| --- | --- | --- |
| `DomainException` | The root of the hierarchy. | 500 |
| `ValidationException` | Validation failures, in `Validations` (FluentValidation's `ValidationFailure` list). | 400 |
| `NotFoundException` | A thing that does not exist. | 404 |
| `ExistException` | A thing that already exists: a conflict. | 409 |
| `ErrorException` | One or more business errors, in `Errors`. | 400 |

A domain error states a business problem. A timeout or a lost connection is not a domain error: it is an infrastructure failure, and a retry policy handles it.

## The metadata

| Property | What it holds |
| --- | --- |
| `AggregateId` | The id of this occurrence, a UUIDv7. |
| `AggregateType` | The full name of the exception type. |
| `AggregateCode` | The fixed code of the exception type. |
| `AggregateHttpCode` | The HTTP status. An API can answer with it; elsewhere it is metadata. |
| `AggregateOccurredAt` | When it occurred, in UTC. |

`Message` starts with the id and the type name, `<id>/<Type> => <message>`, so a plain-text log line can be traced. A message that is null, empty or whitespace adds no ` => `. An `ErrorException` without a message, or with one of only whitespace, joins its errors with `; `, and a `ValidationException` joins its failures, `Property: message; …`.

## The code

Each exception type has its own **fixed code, a UUIDv7**, written as a literal in its convenience constructor. With it, every occurrence of the error can be found in logs and responses, whatever its message says.

- Mint a new code for each exception type (`Guid.CreateVersion7()`), and never copy one from another type. If a generator writes the same code in every file, the code identifies none of them.
- Nothing in the language checks it. A test in your solution can: find every exception type, build each one, and assert that no two codes are equal.

## The constructors

A concrete exception has two constructors: the full tuple, which a transport uses to rebuild the exception, and the convenience constructor that the code that throws uses. Every null in the convenience call takes its default: a new id, the default type and code of the base, its HTTP status, and the time now.

```csharp
internal sealed class OrderNotFoundException : NotFoundException
{
    public OrderNotFoundException(
        Guid aggregateId,
        string aggregateType,
        Guid aggregateCode,
        int aggregateHttpCode,
        DateTime aggregateOccurredAt,
        string? message,
        Exception? innerException
    ) : base(
        aggregateId,
        aggregateType,
        aggregateCode,
        aggregateHttpCode,
        aggregateOccurredAt,
        message,
        innerException
    )
    { }

    public OrderNotFoundException(
        Guid orderId,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderNotFoundException).FullName ?? typeof(OrderNotFoundException).Name,
        new Guid("01a237e7-1d06-7174-a359-dcfd2a59b3c1"),
        null,
        null,
        $"Order {orderId} was not found.",
        innerException
    )
    { }
}
```

A validation exception has the same two constructors, with the failure list as their last parameter. Its convenience constructor takes the list first: `new OrderValidationException(result.Errors)`.
