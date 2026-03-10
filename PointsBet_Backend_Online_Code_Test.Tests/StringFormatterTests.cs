using System.Text;
using Xunit;

namespace PointsBet_Backend_Online_Code_Test.Tests
{
    public class StringFormatterTests
    {
        [Fact]
        public void ToCommaSeparatedList_WithSingleItem_ReturnsQuotedItem()
        {
            var items = new[] { "apple" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'apple'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithMultipleItems_ReturnsCommaSeparatedList()
        {
            var items = new[] { "apple", "banana", "cherry" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'apple', 'banana', 'cherry'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithDoubleQuotes_UsesDoubleQuotes()
        {
            var items = new[] { "apple", "banana" };
            var result = StringFormatter.ToCommaSeparatedList(items, "\"");

            Assert.Equal("\"apple\", \"banana\"", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithEmptyString_QuotesEmptyString()
        {
            var items = new[] { "apple", "", "cherry" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'apple', '', 'cherry'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithSpecialCharacters_HandlesCorrectly()
        {
            var items = new[] { "hello world", "foo-bar", "test_value" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'hello world', 'foo-bar', 'test_value'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithBacktickQuote_UsesBackticks()
        {
            var items = new[] { "apple", "banana" };
            var result = StringFormatter.ToCommaSeparatedList(items, "`");

            Assert.Equal("`apple`, `banana`", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithEmptyQuoteString_ReturnsUnquotedItems()
        {
            var items = new[] { "apple", "banana" };
            var result = StringFormatter.ToCommaSeparatedList(items, "");

            Assert.Equal("apple, banana", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithNullArray_ThrowsArgumentException()
        {
            var exception = Assert.Throws<ArgumentException>(() =>
                StringFormatter.ToCommaSeparatedList(null!, "'"));

            Assert.Contains("Items array cannot be null or empty", exception.Message);
            Assert.Equal("items", exception.ParamName);
        }

        [Fact]
        public void ToCommaSeparatedList_WithEmptyArray_ThrowsArgumentException()
        {
            var items = Array.Empty<string>();
            var exception = Assert.Throws<ArgumentException>(() =>
                StringFormatter.ToCommaSeparatedList(items, "'"));

            Assert.Contains("Items array cannot be null or empty", exception.Message);
            Assert.Equal("items", exception.ParamName);
        }

        [Fact]
        public void ToCommaSeparatedList_WithNullQuote_ThrowsArgumentNullException()
        {
            var items = new[] { "apple" };
            var exception = Assert.Throws<ArgumentNullException>(() =>
                StringFormatter.ToCommaSeparatedList(items, null!));

            Assert.Equal("quote", exception.ParamName);
        }

        [Fact]
        public void ToCommaSeparatedList_WithArrayExceedingThreshold_ThrowsInvalidOperationException()
        {
            var items = new string[100001];
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = "item";
            }

            var exception = Assert.Throws<InvalidOperationException>(() =>
                StringFormatter.ToCommaSeparatedList(items, "'"));

            Assert.Contains("exceeds the streaming threshold", exception.Message);
            Assert.Contains("100,001", exception.Message);
            Assert.Contains("100,000", exception.Message);
        }

        [Fact]
        public void ToCommaSeparatedList_WithArrayAtThreshold_Succeeds()
        {
            var items = new string[100000];
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = "x";
            }

            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.StartsWith("'x', 'x'", result);
            Assert.EndsWith("'x'", result);
            Assert.Contains(", ", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithLargeArray_PerformsEfficiently()
        {
            var items = new string[10000];
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = $"item{i}";
            }

            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.StartsWith("'item0', 'item1'", result);
            Assert.EndsWith("'item9999'", result);
            Assert.Contains("'item5000'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithMultiLineStrings_HandlesCorrectly()
        {
            var items = new[] { "line1\nline2", "single", "tab\there" };
            var result = StringFormatter.ToCommaSeparatedList(items, "\"");

            Assert.Equal("\"line1\nline2\", \"single\", \"tab\there\"", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithUnicodeCharacters_HandlesCorrectly()
        {
            var items = new[] { "hello", "世界", "🌍" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'hello', '世界', '🌍'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithTwoItems_FormatsCorrectly()
        {
            var items = new[] { "first", "second" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'first', 'second'", result);
        }

        [Fact]
        public void ToCommaSeparatedList_WithItemsContainingQuotes_DoesNotEscape()
        {
            var items = new[] { "it's", "test\"value" };
            var result = StringFormatter.ToCommaSeparatedList(items, "'");

            Assert.Equal("'it's', 'test\"value'", result);
        }
    }
}
