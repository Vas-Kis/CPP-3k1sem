using Core.Reports;

namespace Core.Tests;

// lab08 S6 - звіти тижня 7 - чисті функції, тому тестуються без сховища.
public class ReportServiceTests
{
    // lab08 S6 - [Theory]: один тест на кількох наборах вхідних даних.
    [Theory]
    [InlineData(10, 2)]
    [InlineData(1, 0)]
    public void LowStock_CountsOnlyBelowThreshold(int threshold, int expected) =>
        Assert.Equal(expected, ReportService.LowStock(TestData.Items(), threshold).Count);

    // lab08 S6 - детермінований топ-N: за рівного залишку SKU-MID іде перед SKU-MIX.
    [Fact]
    public void TopByQuantity_IsDeterministic() =>
        Assert.Equal(new[] { "SKU-BIG", "SKU-MID" },
            ReportService.TopByQuantity(TestData.Items(), 2).Select(l => l.Sku));
}
