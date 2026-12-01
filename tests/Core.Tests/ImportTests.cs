using Core.Services;
using Core.Storage;

namespace Core.Tests;

public class ImportTests
{
    // lab08 S6 - скасування: заздалегідь скасований токен, файл навіть не відкривається.
    [Fact]
    public async Task ImportAsync_WhenAlreadyCancelled_Throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var service = new CatalogService(new InMemoryCatalogStore());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ImportAsync(new JsonCatalogImporter(), "any.json", cts.Token));
    }

    // lab08 S6 - шостий тест: тимчасовий файл із поганим записом -> DomainException з номером запису.
    [Fact]
    public async Task ImportAsync_WithInvalidRecord_ThrowsDomainException_AndAddsNothing()
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        var store = new InMemoryCatalogStore();
        try
        {
            await File.WriteAllTextAsync(path, """
                [
                  { "Id": "A-1", "Sku": "SKU-A1", "Name": "Фарба", "Unit": "л", "Quantity": 5 },
                  { "Id": "A-2", "Sku": "SKU-A2", "Name": "Лак", "Unit": "л", "Quantity": -1 }
                ]
                """);
            var service = new CatalogService(store);

            var ex = await Assert.ThrowsAsync<DomainException>(
                () => service.ImportAsync(new JsonCatalogImporter(), path));

            Assert.StartsWith("Запис 2:", ex.Message);
            Assert.Empty(store.List());
        }
        finally
        {
            // lab08 S6 - тимчасовий файл видаляється завжди, навіть якщо тест упав.
            File.Delete(path);
        }
    }
}
