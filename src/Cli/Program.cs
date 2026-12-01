using Cli;
using Core;
using Core.Abstractions;
using Core.Reports;
using Core.Services;
using Core.Storage;
using System.Text.Json;

ICatalogStore store = StoreFactory.Create(args);
var service = new CatalogService(store);

var command = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal)) ?? "report-top";

if (command == "import")
{
    string dataPath = args.SkipWhile(a => a != command).Skip(1).FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal))
        ?? Path.Combine(AppContext.BaseDirectory, "data", "import.json");

    // lab08 S5 - Ctrl+C не завершує процес, а скасовує токен (лямбда-обробник події, не async void).
    using var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

    // lab08 S5 - таймаут для демонстрації: --timeout=мс (0 - скасування одразу).
    string? timeout = args.FirstOrDefault(a => a.StartsWith("--timeout=", StringComparison.Ordinal));
    if (timeout is not null && int.TryParse(timeout["--timeout=".Length..], out int ms))
        cts.CancelAfter(ms);

    try
    {
        // lab08 S5, S7, DoD7 - top-level await замість .Result/.Wait(); ланцюжок токена: Cli -> ImportAsync -> LoadAsync.
        var added = await service.ImportAsync(new JsonCatalogImporter(), dataPath, cts.Token);
        Console.WriteLine($"Імпортовано записів: {added}");
    }
    // lab08 S5, DoD4 - скасування перехоплюється першим і дає повідомлення, а не стектрейс.
    catch (OperationCanceledException) { Console.WriteLine("Імпорт скасовано."); }
    catch (DomainException ex) { Console.WriteLine($"Дані відхилено: {ex.Message}"); }
    catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { Console.WriteLine($"Файл не знайдено: {dataPath}"); }
    // lab08 S5 - технічна помилка (зіпсований JSON) лишається технічною, без маскування під доменну.
    catch (JsonException ex) { Console.WriteLine($"Некоректний JSON: {ex.Message}"); }
    return 0;
}

if (command == "demo-events")
{
    EventsDemo.Run(store, service);
    return 0;
}

var items = service.All();
switch (command)
{
    case "report-top":
        Print(ReportService.TopByQuantity(items, 5));
        break;
    case "report-low":
        Print(ReportService.LowStock(items, 10));
        break;
    case "report-groups":
        foreach (var g in ReportService.ByUnit(items))
            Console.WriteLine($"  {g.Key,-8} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;
    case "report-groups-query":
        foreach (var g in ReportService.ByUnitQuery(items))
            Console.WriteLine($"  {g.Key,-8} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;
    case "report-sum":
        var t = ReportService.Totals(items);
        Console.WriteLine($"  позицій {t.Items}, всього {t.Total}, середнє {t.Average:F2}, макс {t.Max}");
        break;
    case "report-movements":
        PrintMovements(ReportService.MovementsByProduct(items, SampleData.Movements()));
        break;
    case "report-active":
        PrintMovements(ReportService.TopByMovements(items, SampleData.Movements(), 5));
        break;
    case "benchmark":
        ReportBenchmark.Run();
        break;
    case "demo-deferred":
        DeferredExecutionDemo.Run(items);
        break;
    default:
        Console.WriteLine("report-top | report-low | report-groups | report-groups-query | report-sum");
        Console.WriteLine("report-movements | report-active | benchmark | demo-deferred | demo-events");
        Console.WriteLine("import [шлях] [--timeout=мс]");
        break;
}

return 0;

static void Print(IReadOnlyList<StockLine> lines)
{
    if (lines.Count == 0)
        Console.WriteLine("  (немає)");
    foreach (var l in lines)
        Console.WriteLine($"  {l.Sku,-10} {l.Name,-22} {l.Quantity,6} {l.Unit}");
}

static void PrintMovements(IReadOnlyList<MovementSummary> lines)
{
    if (lines.Count == 0)
        Console.WriteLine("  (немає)");
    foreach (var l in lines)
        Console.WriteLine($"  {l.Sku,-10} {l.Name,-22} переміщень: {l.Count,2}  прихід: {l.Received,5}  видача: {l.Issued,5} {l.Unit}");
}
