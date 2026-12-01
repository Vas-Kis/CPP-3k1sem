using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    public static IReadOnlyList<StockLine> LowStock(IEnumerable<Product> source, int threshold) =>
        source.Where(p => p.Quantity < threshold)
            .OrderBy(p => p.Quantity).ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    public static IReadOnlyList<StockLine> TopByQuantity(IEnumerable<Product> source, int n) =>
        source.TopBy(p => p.Quantity, p => p.Sku, n)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    public static IReadOnlyList<GroupSummary> ByUnit(IEnumerable<Product> source) =>
        source.GroupBy(p => p.Unit, StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(p => p.Quantity)))
            .OrderByDescending(s => s.TotalQuantity)
            .ToList();

    public static (int Items, int Total, double Average, int Max) Totals(IEnumerable<Product> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0, 0d, 0)
            : (list.Count, list.Sum(p => p.Quantity),
               list.Average(p => p.Quantity), list.Max(p => p.Quantity));
    }

    public static IReadOnlyList<MovementSummary> MovementsByProduct(
        IEnumerable<Product> products, IEnumerable<Movement> movements) =>
        products.GroupJoin(movements,
                product => product.Id,
                movement => movement.ProductId,
                (product, group) => new MovementSummary(product.Sku, product.Name, product.Unit,
                    group.Count(),
                    group.Sum(m => Math.Max(m.Delta, 0)),
                    group.Sum(m => Math.Max(-m.Delta, 0))),
                StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s.Sku, StringComparer.Ordinal)
            .ToList();

    public static IReadOnlyList<MovementSummary> TopByMovements(
        IEnumerable<Product> products, IEnumerable<Movement> movements, int n) =>
        MovementsByProduct(products, movements)
            .TopBy(s => s.Count, s => s.Sku, n)
            .ToList();

    public static IReadOnlyList<GroupSummary> ByUnitQuery(IEnumerable<Product> source) =>
        (from product in source
         group product by product.Unit into g
         let total = g.Sum(p => p.Quantity)
         orderby total descending
         select new GroupSummary(g.Key, g.Count(), total))
        .ToList();
}
