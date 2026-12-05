using JorgeCostaMacia.DDD.DomainEvent.Domain;

namespace JorgeCostaMacia.DDD.Aggregate.Domain;

/// <summary>
/// Provides the base implementation for managing and tracking <b>Domain Events</b> within
/// an <b>Aggregate Root</b>, implementing the <see cref="IAggregate"/> contract.
/// </summary>
/// <remarks>
/// <para>
/// This class handles the internal storage of events and provides the necessary
/// logic to add events and to pull and clear them: each event is returned by <see cref="PullEvents"/> once.
/// </para>
/// <para>
/// An instance is not thread-safe: it belongs to one unit of work, and its events are added and pulled on one
/// thread at a time.
/// </para>
/// <para>
/// Whether an aggregate is loaded from persistence — its state restored independently of this
/// base class, e.g. by the ORM or a derived constructor — or created fresh from a service payload,
/// it starts with no pending domain events. They accumulate only as a result of operations
/// performed during the current unit of work, and are drained by <see cref="PullEvents"/> once
/// the aggregate has been persisted.
/// </para>
/// </remarks>
public abstract class Aggregate : IAggregate
{
    private readonly List<IDomainEvent> _events = new List<IDomainEvent>();

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="event"/> is null.</exception>
    public void AddEvent(IDomainEvent @event)
    {
        ArgumentNullException.ThrowIfNull(@event);

        _events.Add(@event);
    }

    /// <inheritdoc/>
    /// <remarks>The sequence is enumerated once.</remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="events"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when an element of <paramref name="events"/> is null; then no event
    /// is added.</exception>
    public void AddEvents(IEnumerable<IDomainEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        List<IDomainEvent> added = events.ToList();

        if (added.Any(e => e is null))
        {
            throw new ArgumentException("An event is null.", nameof(events));
        }

        _events.AddRange(added);
    }

    /// <inheritdoc/>
    public IEnumerable<IDomainEvent> PullEvents()
    {
        IEnumerable<IDomainEvent> events = _events.ToList();
        _events.Clear();

        return events;
    }
}
