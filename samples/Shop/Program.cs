using FluentValidation.Results;
using JorgeCostaMacia.DDD.DomainEvent.Domain;
using JorgeCostaMacia.DDD.ValueObject.Domain;
using Shop.Orders.Domain;

// 1. Create validates the whole order. The reference comes back trimmed: StringValueObject's Convert.
Order order = Order.Create(
    Guid.CreateVersion7(),
    "  ORD-1001 ",
    "buyer@example.com",
    3,
    null,
    DateTime.UtcNow);

Console.WriteLine($"Created order {order.Reference}: {order.Quantity} units for {order.CustomerEmail}");

// 2. The order records what happened. Whoever saves it pulls the events once, after the save, and publishes them.
order.AddEvent(new OrderPlacedEvent(
    order.Id,
    order.Reference,
    order.PlacedAt));

foreach (IDomainEvent placed in order.PullEvents())
{
    Console.WriteLine($"Publish {placed}");
}

// 3. Nothing invalid escapes Create, and one exception carries every failure, each with its property path.
try
{
    Order.Create(
        Guid.CreateVersion7(),
        " ",
        "not-an-email",
        20,
        null,
        DateTime.UtcNow);
}
catch (OrderValidationException exception)
{
    Console.WriteLine($"Rejected with code {exception.AggregateCode}:");

    foreach (ValidationFailure failure in exception.Validations)
    {
        Console.WriteLine($"  {failure.PropertyName}: {failure.ErrorMessage}");
    }
}

// 4. From only converts: a test or a mapper builds an order without its rules, and nothing throws.
Order draft = Order.From(
    Guid.CreateVersion7(),
    string.Empty,
    "not-an-email",
    0,
    null,
    DateTime.UtcNow);

Console.WriteLine($"Draft with quantity {draft.Quantity}, never validated");

// 5. A domain error has a fixed code and an HTTP status, whatever its message says.
OrderNotFoundException notFound = new OrderNotFoundException(order.Id);

Console.WriteLine($"{notFound.AggregateHttpCode} {notFound.AggregateCode}: {notFound.Message}");

// 6. Paging arithmetic: the last, partial page survives, and a page past the last resolves to the last.
PageSizeValueObject size = PageSizeValueObject.Create(10);
PageNumberValueObject page = PageNumberValueObject.Create(9);
int pages = size.Pages(25);
int current = page.Within(pages);

Console.WriteLine($"Page {current} of {pages} skips {size.Offset(current)} rows");
