# aggregate/domain-events Specification

## Purpose

Keeps the domain events that an aggregate root collects free of nulls, so a dispatcher that pulls the events never meets a null event.

## Requirements

### Requirement: Adding a null event adds nothing

`Aggregate.AddEvents(events)` SHALL throw `ArgumentException` when an element of the sequence is null, and then add no event of the sequence.

#### Scenario: A null among valid events

- GIVEN an aggregate with no events, WHEN `AddEvents` gets a valid event and a null, THEN it throws `ArgumentException` and `PullEvents` gives no event

### Requirement: The event sequence is enumerated once

`Aggregate.AddEvents(events)` SHALL enumerate the sequence it gets exactly once.

#### Scenario: A lazy sequence of two events

- GIVEN a lazy sequence that creates an event each time it yields one, two in all, WHEN `AddEvents` gets it, THEN the sequence created 2 events and `PullEvents` gives 2 events
