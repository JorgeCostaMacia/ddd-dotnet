# value-objects/paging Specification

## Purpose

Makes the paging arithmetic of a page size exact over the whole int range, so a large row count or page number gives the right answer or a clear error, never a wrapped number.

## Requirements

### Requirement: The page count is exact for every count

`PageSizeValueObject.Pages(count)` SHALL give the number of pages that hold `count` rows, with the last partial page counted, for every `int` count and without an overflow. A count of zero or less gives zero pages.

#### Scenario: A count that ends in a partial page

- GIVEN a page size of 10, WHEN the pages of 21 rows are counted, THEN the result is 3

#### Scenario: The largest count

- GIVEN a page size of 10, WHEN the pages of 2147483647 rows are counted, THEN the result is 214748365

#### Scenario: The largest count with a page size of one

- GIVEN a page size of 1, WHEN the pages of 2147483647 rows are counted, THEN the result is 2147483647

### Requirement: An offset that does not fit an int throws

`PageSizeValueObject.Offset(page)` SHALL throw `OverflowException` when the offset of the page does not fit in an `int`, instead of a wrapped number.

#### Scenario: The largest page number

- GIVEN a page size of 10, WHEN the offset of page 2147483647 is computed, THEN it throws `OverflowException`

### Requirement: The offset of a bounded page never throws

`PageSizeValueObject.Offset(page)` SHALL give an offset that fits in an `int` for a page that was first bounded with `PageNumberValueObject.Within` against `Pages(count)`.

#### Scenario: The largest page bounded by the largest count

- GIVEN a page size of 10 and the page number 2147483647, WHEN the page is bounded with `Within` against the pages of 2147483647 rows and its offset is computed, THEN the offset is 2147483640

### Requirement: A bounded page is always a valid page number

`PageNumberValueObject.Within(pages)` SHALL give the page number when it is not after the last page, the last page when it is after it, and at least 1 in every case: with no pages, it gives the first page.

#### Scenario: A page after the last one

- GIVEN the page number 9, WHEN it is bounded with `Within` against 3 pages, THEN the result is 3

#### Scenario: No pages

- GIVEN the page number 9, WHEN it is bounded with `Within` against 0 pages, THEN the result is 1, and its offset with a page size of 10 is 0
