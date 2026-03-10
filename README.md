# PointsBet Backend Online Code Test

This project contains a `StringFormatter` class that takes an array of strings and converts it into a comma-separated list with customizable quotes around each item.

## What It Does

The main method `ToCommaSeparatedList` accepts two parameters:
- An array of strings
- A quote character (can be single quote, double quote, or anything else)

It returns a formatted string like: `'apple', 'banana', 'cherry'`

The implementation uses `StringBuilder` for efficient string building and includes a safety check to prevent memory issues with very large arrays (over 100,000 items).

## Unit Tests

The project includes comprehensive unit tests using xUnit. There are 17 tests covering:

Normal scenarios:
- Formatting with single, double, and custom quotes
- Handling strings with spaces and special characters
- Unicode and emoji support
- Multi-line strings

Edge cases:
- Empty strings in the array
- Large arrays (tested up to 100,000 items)
- Strings that already contain quote characters

Error handling:
- Null or empty array input
- Null quote parameter
- Arrays exceeding the 100,000 item threshold
