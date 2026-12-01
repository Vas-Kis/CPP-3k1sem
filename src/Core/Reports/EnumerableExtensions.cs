namespace Core.Reports;

public static class EnumerableExtensions
{
    public static IEnumerable<T> TopBy<T>(
        this IEnumerable<T> source, Func<T, int> selector, Func<T, string> tieBreaker, int n)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        ArgumentNullException.ThrowIfNull(tieBreaker);

        return source.OrderByDescending(selector)
            .ThenBy(tieBreaker, StringComparer.Ordinal)
            .Take(n);
    }
}
