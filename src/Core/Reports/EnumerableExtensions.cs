namespace Core.Reports;

public static class EnumerableExtensions
{
    // lab07 Add 2 - власний метод-розширення: n елементів із найбільшим значенням selector.
    // tieBreaker - другий ключ, щоб порядок був однаковим і за рівних значень (як вимагає DoD 3).
    // Виконання відкладене: метод лише будує ланцюжок, перебирає його викликач.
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
