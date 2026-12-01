using Core.Domain;

namespace Core.Tests;

// lab08 S6 - власний маленький фіксований набір; SKU-MIX і SKU-MID мають однаковий залишок для перевірки другого ключа.
internal static class TestData
{
    public static IReadOnlyList<Product> Items() =>
    [
        Product.Create("T-1", "SKU-MIX", "Змішувач", "шт", 50),
        Product.Create("T-2", "SKU-BIG", "Цегла", "шт", 100),
        Product.Create("T-3", "SKU-MID", "Кабель", "м", 50),
        Product.Create("T-4", "SKU-LOW", "Гвинт", "шт", 5),
        Product.Create("T-5", "SKU-ONE", "Двері", "шт", 1)
    ];
}
