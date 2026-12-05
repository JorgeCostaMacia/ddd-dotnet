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
| `AggregateOccurredAt` | When it occurred: `DateTime.UtcNow` by default, or the value given, kept as given (not converted to UTC). |

The constructor with optional metadata writes `Message` as `<id>/<Type> => <message>`, so a plain-text log line can be traced. It trims the message, and a message that is null, empty or whitespace adds no ` => `. `<Type>` is the short name of the type, as `Type.Name` gives it: the namespace, the declaring type of a nested type and the generic arguments are dropped. An empty or whitespace `aggregateType` takes the default type of the base, as a null one does. An `ErrorException` without a message, or with one of only whitespace, joins the errors that have text with `; `, and a `ValidationException` joins its failures, `Property: message; …`. These two read the sequence of errors or failures once: a null sequence throws `ArgumentNullException`, and a null element throws `ArgumentException`, as `Aggregate.AddEvents` does.

The full constructor, with explicit metadata, keeps the message as it is given: it adds no id and no type, and it does not trim. A transport uses it to rebuild an exception with the `Message` that it received. It keeps the list of errors or failures as given too, except that a null list becomes an empty one, so a transport never fails to rebuild the exception.

`Errors` and `Validations` are never null. An empty list means that the exception carries no detail, not that nothing failed: the exception itself is the error. Read `Count` to know whether there is detail.

## The code

Each exception type has its own **fixed code, a UUIDv7**, written as a literal in its convenience constructor. With it, every occurrence of the error can be found in logs and responses, whatever its message says.

- Mint a new code for each exception type (`Guid.CreateVersion7()`), and never copy one from another type. If a generator writes the same code in every file, the code identifies none of them.
- Nothing in the language checks it. A test in your solution can: find every exception type, build each one, and assert that no two codes are equal.

## The constructors

A concrete exception of your own needs two constructors: the full tuple, which a transport uses to rebuild the exception, and the convenience constructor that the code that throws uses. Every null in the convenience call takes its default: a new id, the default type and code of the base, its HTTP status, and the time now. The validation exceptions of the library (`IntValueObjectValidationException`, …) are not sealed, so they also keep a third, public constructor: the one with optional metadata, which the convenience constructor of a derived exception calls.

The defaults come from the public classes `DomainExceptionDefaults`, `ErrorExceptionDefaults`, `ExistExceptionDefaults`, `NotFoundExceptionDefaults` and `ValidationExceptionDefaults`. Each one has `AGGREGATE_TYPE`, `AGGREGATE_CODE` and `AGGREGATE_HTTP_CODE`.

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

A validation exception has the same two constructors. The full constructor takes the failure list as its last parameter, after the inner exception. The convenience constructor takes the list first and the inner exception last: `new OrderValidationException(result.Errors)`.

An error exception has the same two constructors. The constructors of `ErrorException` take the list of errors, `errors`, as their last parameter, after the inner exception.
