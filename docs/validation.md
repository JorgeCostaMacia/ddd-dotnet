# Validation

Every value object and every aggregate has its own FluentValidation validator, `<X>Validator`, and its own exception, `<X>ValidationException`. The validator holds all the rules of its type. The type runs it in `Create`, and nowhere else. An `Orders` module has a validator for each of its value objects and one for the order.

## The validator of a value object

```csharp
internal sealed class OrderQuantityValidator : AbstractValidator<OrderQuantity>
{
    public OrderQuantityValidator(IValidator<IntValueObject> validator)
    {
        Include(validator);

        RuleFor(v => v.Value)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);
    }

    public static OrderQuantityValidator Create()
        => new OrderQuantityValidator(IntValueObjectValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<OrderQuantity> context,
        ValidationResult result
    ) => throw new OrderQuantityValidationException(result.Errors);
}
```

- **`Include` the base's validator**, so that the base's checks always run, then add the type's own rule. `Include` takes `IValidator<IntValueObject>` for an `OrderQuantity` through the contravariance of `IValidator<in T>`.
- **The constructor takes what the validator composes; the static `Create()` builds the whole chain.** `Create()` calls the `Create()` of every validator it composes and never builds one with `new`. A value object validates inside its own static `Create`, where there is no container, so it uses `XValidator.Create()`. Nothing needs to be registered in DI.
- **`RaiseValidationException` is not optional.** Without the override, FluentValidation throws its own `ValidationException`, which is not the `JorgeCostaMacia.DDD.Exception` one. Code that catches or filters the domain exceptions then misses it.
- **Bounds are literals in the rule**, never a public constant.
- **No `Cascade(CascadeMode.Stop)`.** Every rule runs, so one value can report two failures. Other validators include this one, so it must not decide where their chain stops.
- **The base accepts every value of its type**, so a policy that most types want is still yours to write. The usual ones:

  ```csharp
  // A date: no zero that another system writes when it has none (0001-01-01, 1753-01-01, 1899-12-30,
  // 1900-01-01), no open-end sentinel (9999-12-31), no year mistyped by a century.
  RuleFor(v => v.Value)
      .GreaterThan(new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc))
      .LessThan(DateTime.UtcNow.Date.AddYears(100).AddDays(1));

  // An identifier: Guid.Empty is no identity, and two of them would collide.
  RuleFor(v => v.Value)
      .NotEmpty();
  ```

  A layer that only stores what its source sent leaves such a policy out, and the layer that owns the content holds it.
- **A new validator for each validation.** FluentValidation caches its compiled expressions, so a validator with rules costs about a microsecond and a few KB of memory for each call. That does not matter next to a request or a database call. Never cache a validator with a bound on "now": the bound is read when the constructor runs, and a cached validator keeps the time it was built.

## The validator of an aggregate

The aggregate's validator checks the fields that are not value objects, composes the validators of its parts with one `SetValidator` for each property, and then adds the aggregate's own rules across its fields. An optional part is selected with `!` and guarded with `When`:

```csharp
internal sealed class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator(
        IValidator<OrderReference> reference,
        IValidator<OrderCustomerEmail> customerEmail,
        IValidator<OrderQuantity> quantity,
        IValidator<OrderNote> note,
        IValidator<OrderPlacedAt> placedAt)
    {
        RuleFor(v => v.Id)
            .NotEmpty();

        RuleFor(v => v.Reference)
            .SetValidator(reference);

        RuleFor(v => v.CustomerEmail)
            .SetValidator(customerEmail);

        RuleFor(v => v.Quantity)
            .SetValidator(quantity);

        RuleFor(v => v.Note!)
            .SetValidator(note)
            .When(v => v.Note is not null);

        RuleFor(v => v.PlacedAt)
            .SetValidator(placedAt);

        RuleFor(v => v.Note)
            .NotNull()
            .When(v => v.Quantity.Value > 10)
            .WithMessage("{PropertyName} must explain an order of more than 10 units");
    }

    public static OrderValidator Create()
        => new OrderValidator(
            OrderReferenceValidator.Create(),
            OrderCustomerEmailValidator.Create(),
            OrderQuantityValidator.Create(),
            OrderNoteValidator.Create(),
            OrderPlacedAtValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<Order> context,
        ValidationResult result
    ) => throw new OrderValidationException(result.Errors);
}
```

One `ValidateAndThrow` in the aggregate's `Create` reports every failure in one exception, each one with its property path:

```text
Reference.Value: 'Value' must not be empty.
CustomerEmail.Value: Value must be an email
Note: Note must explain an order of more than 10 units
```

## Messages

A rule of your own names itself and says what it expected. A built-in rule (`NotEmpty`, `LessThan`) keeps FluentValidation's message.

```csharp
RuleFor(v => v.Value)
    .Must(v => MailAddress.TryCreate(v, out MailAddress? address) && address.Address == v)
    .WithErrorCode("EmailValidator")
    .WithMessage("{PropertyName} must be an email");
```

FluentValidation writes the message of a built-in rule in the language of `CultureInfo.CurrentUICulture`, so it can come in the language of the server. The messages of this library's own rules are in English. To fix the language of the built-in messages, set it once at startup:

```csharp
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("en");
```

## With a container

The constructors are public, so an application that wants a validator from its container can register it and let the container compose it:

```csharp
services.AddScoped<IValidator<StringValueObject>, StringValueObjectValidator>();
services.AddScoped<IValidator<EmailValueObject>, EmailValueObjectValidator>();
```

The packages register nothing themselves, and they do not depend on the DI abstractions.

## The validation exception

`<X>ValidationException` derives the exception of its base type (`IntValueObjectValidationException` for a type that derives from `IntValueObject`), or `ValidationException` for an aggregate. It carries the failure list as `Validations` and a fixed code of its own. [exceptions.md](exceptions.md) has the constructors and the code.

FluentValidation also has a `ValidationException`. A file with both `using FluentValidation;` and `using JorgeCostaMacia.DDD.Exception.Domain;` that names `ValidationException` does not compile (`CS0104`, an ambiguous reference): write the full name, or keep the exception in a file of its own.
