using PointsBet_Backend_Online_Code_Test;

Console.WriteLine("StringFormatter Demo\n");
Console.WriteLine("=".PadRight(50, '='));

var fruits = new[] { "apple", "banana", "cherry", "date", "elderberry" };

var resultSingleQuote = StringFormatter.ToCommaSeparatedList(fruits, "'");
Console.WriteLine($"\nWith single quotes:\n{resultSingleQuote}");

var resultDoubleQuote = StringFormatter.ToCommaSeparatedList(fruits, "\"");
Console.WriteLine($"\nWith double quotes:\n{resultDoubleQuote}");

var resultBacktick = StringFormatter.ToCommaSeparatedList(fruits, "`");
Console.WriteLine($"\nWith backticks:\n{resultBacktick}");

var cities = new[] { "New York", "Los Angeles", "Chicago" };
var citiesResult = StringFormatter.ToCommaSeparatedList(cities, "'");
Console.WriteLine($"\nCities with spaces:\n{citiesResult}");

Console.WriteLine("\n" + "=".PadRight(50, '='));

try
{
    var largeArray = new string[100001];
    StringFormatter.ToCommaSeparatedList(largeArray, "'");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"\nException caught for large array:\n{ex.Message}");
}

Console.WriteLine("\nDemo completed!");
