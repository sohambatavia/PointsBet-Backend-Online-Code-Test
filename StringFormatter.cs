using System.Text;

namespace PointsBet_Backend_Online_Code_Test
{
    /// <summary>
    /// Provides a method to format string arrays as comma-separated lists with quotes.
    /// Uses in-memory StringBuilder for arrays up to 100k items and throws an exception for larger datasets.
    /// </summary>
    public class StringFormatter
    {
        /// <summary>
        /// Default threshold for switching from StringBuilder to streaming approach.
        /// Based on production scenarios with data-heavy applications:
        /// 
        /// Capacity Guidelines:
        /// - 0-10k items: ~1-5 MB, StringBuilder optimal
        /// - 10k-100k items: ~5-50 MB, StringBuilder still efficient
        /// - 100k+ items: 50+ MB, streaming recommended to avoid:
        ///   * Large object heap fragmentation
        ///   * Memory pressure on high-traffic APIs
        ///   * Potential OutOfMemoryException with concurrent requests
        /// 
        /// Calculation: 100k items × 50 char avg × 2 quotes × 2 bytes/char ≈ 20 MB minimum
        /// </summary>
        private const int StreamingThreshold = 100000;

        /// <summary>
        /// Converts an array of strings to a comma-separated list with quotes using StringBuilder.
        /// Efficient for arrays up to 100k items.
        /// Throws InvalidOperationException if array exceeds StreamingThreshold.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when array size exceeds streaming threshold</exception>
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            if (items == null || items.Length == 0)
            {
                throw new ArgumentException("Items array cannot be null or empty.", nameof(items));
            }

            if (quote == null)
            {
                throw new ArgumentNullException(nameof(quote));
            }

            if (items.Length > StreamingThreshold)
            {
                throw new InvalidOperationException(
                    $"Array size ({items.Length:N0} items) exceeds the streaming threshold ({StreamingThreshold:N0}). " +
                    $"For large datasets, consider using streaming methods to avoid memory issues.");
            }

            var estimatedLength = items.Sum(item => item.Length + quote.Length * 2 + 2);

            var sb = new StringBuilder(estimatedLength);

            for (var i = 0; i < items.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }

                sb.Append($"{quote}{items[i]}{quote}");
            }

            return sb.ToString();
        }

    }
}
