using Core.Domain;

namespace Core;

public static class SampleData
{
    // lab07 Step 5, DoD 8 - 20 записів із різними одиницями та залишками.
    public static IReadOnlyList<Product> Products() =>
    [
        Product.Create("P-001", "SKU-001", "Цемент М400", "мішок", 120),
        Product.Create("P-002", "SKU-002", "Пісок річковий", "т", 35),
        Product.Create("P-003", "SKU-003", "Щебінь фракція 5-20", "т", 48),
        Product.Create("P-004", "SKU-004", "Цегла керамічна", "шт", 2400),
        Product.Create("P-005", "SKU-005", "Дошка соснова", "м3", 18),
        Product.Create("P-006", "SKU-006", "Арматура 12 мм", "м", 650),
        Product.Create("P-007", "SKU-007", "Гіпсокартон", "лист", 90),
        Product.Create("P-008", "SKU-008", "Фарба біла", "відро", 24),
        Product.Create("P-009", "SKU-009", "Плитка керамічна", "м2", 75),
        Product.Create("P-010", "SKU-010", "Кабель мідний", "м", 500),
        Product.Create("P-011", "SKU-011", "Труба ПВХ", "м", 140),
        Product.Create("P-012", "SKU-012", "Утеплювач мінеральний", "пакунок", 60),
        Product.Create("P-013", "SKU-013", "Саморізи 50 мм", "коробка", 32),
        Product.Create("P-014", "SKU-014", "Ґрунтовка глибока", "каністра", 16),
        Product.Create("P-015", "SKU-015", "Профіль сталевий", "шт", 210),
        // lab07 Step 5 - додані записи: три із залишком менше 10 для report-low (SKU-016, SKU-017, SKU-020),
        // SKU-019 має такий самий залишок, як SKU-011 (140), - для перевірки другого ключа в топ-5.
        Product.Create("P-016", "SKU-016", "Цвяхи 100 мм", "коробка", 7),
        Product.Create("P-017", "SKU-017", "Двері міжкімнатні", "шт", 4),
        Product.Create("P-018", "SKU-018", "Клей для плитки", "мішок", 85),
        Product.Create("P-019", "SKU-019", "Дріт сталевий", "м", 140),
        Product.Create("P-020", "SKU-020", "Вікно металопластикове", "шт", 9)
    ];

    // lab07 Add 1 - переміщення для GroupJoin; не всі товари мають переміщення.
    public static IReadOnlyList<Movement> Movements() =>
    [
        Movement.Create("M-001", "P-001", 80),
        Movement.Create("M-002", "P-001", -30),
        Movement.Create("M-003", "P-001", 20),
        Movement.Create("M-004", "P-004", 1000),
        Movement.Create("M-005", "P-004", -400),
        Movement.Create("M-006", "P-006", 150),
        Movement.Create("M-007", "P-006", -60),
        Movement.Create("M-008", "P-006", -40),
        Movement.Create("M-009", "P-006", 100),
        Movement.Create("M-010", "P-010", -75),
        Movement.Create("M-011", "P-011", 40),
        Movement.Create("M-012", "P-016", -13),
        Movement.Create("M-013", "P-017", -6),
        Movement.Create("M-014", "P-017", 2),
        Movement.Create("M-015", "P-020", -3)
    ];

    // lab07 Add 4 - згенеровані записи для вимірювання часу; сталий seed дає однакові дані за кожного запуску.
    public static IReadOnlyList<Product> Generate(int count, int seed = 42)
    {
        string[] units = ["шт", "м", "т", "мішок"];
        var random = new Random(seed);
        return Enumerable.Range(1, count)
            .Select(i => Product.Create($"G-{i:D6}", $"GEN-{i:D6}", $"Товар {i}",
                units[random.Next(units.Length)], random.Next(1000)))
            .ToList();
    }
}
