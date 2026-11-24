using System.Diagnostics;
using Core;
using Core.Domain;
using Core.Reports;

namespace Cli;

// lab07 Add 4 - вимірювання часу звіту report-low на 100 000 записів: без ToList у середині ланцюжка та з ним.
public static class ReportBenchmark
{
    private const int RecordCount = 100_000;
    private const int Threshold = 500;
    private const int WarmupRuns = 10;
    private const int MeasuredRuns = 51;

    public static void Run()
    {
        IReadOnlyList<Product> products = SampleData.Generate(RecordCount);

        Func<IReadOnlyList<StockLine>> direct = () => ReportService.LowStock(products, Threshold);
        Func<IReadOnlyList<StockLine>> buffered = () => LowStockBuffered(products, Threshold);

        // Обидва варіанти мають дати однаковий результат, інакше порівнювати час немає сенсу.
        IReadOnlyList<StockLine> report = direct();
        bool same = report.SequenceEqual(buffered());

        // Прогрів: перші виклики містять JIT-компіляцію і спотворили б час.
        for (int i = 0; i < WarmupRuns; i++)
        {
            direct();
            buffered();
        }

        // Варіанти чергуються, щоб сторонні навантаження впливали на обидва однаково.
        var directRuns = new List<(double Ms, long Bytes)>(MeasuredRuns);
        var bufferedRuns = new List<(double Ms, long Bytes)>(MeasuredRuns);
        for (int i = 0; i < MeasuredRuns; i++)
        {
            directRuns.Add(Measure(direct));
            bufferedRuns.Add(Measure(buffered));
        }

        Console.WriteLine($"Записів: {products.Count}, у звіті: {report.Count}, результати однакові: {(same ? "так" : "ні")}");
        Print("без ToList у середині", directRuns);
        Print("з ToList у середині", bufferedRuns);
    }

    // Той самий запит, що й ReportService.LowStock, але з матеріалізацією після кожного кроку.
    private static IReadOnlyList<StockLine> LowStockBuffered(IEnumerable<Product> source, int threshold) =>
        source.Where(p => p.Quantity < threshold)
            .ToList()
            .OrderBy(p => p.Quantity).ThenBy(p => p.Sku, StringComparer.Ordinal)
            .ToList()
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    private static (double Ms, long Bytes) Measure(Func<IReadOnlyList<StockLine>> report)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        var stopwatch = Stopwatch.StartNew();
        report();
        stopwatch.Stop();
        return (stopwatch.Elapsed.TotalMilliseconds, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    // Медіана менше за середнє залежить від поодиноких повільних запусків.
    private static void Print(string title, List<(double Ms, long Bytes)> runs)
    {
        var sorted = runs.OrderBy(r => r.Ms).ToList();
        Console.WriteLine($"  {title,-22} медіана {sorted[sorted.Count / 2].Ms,7:F2} мс  мін {sorted[0].Ms,7:F2} мс  пам'ять {sorted[0].Bytes / 1024,6} КБ");
    }
}
