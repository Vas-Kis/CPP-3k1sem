using Core.Events;
using Core.Services;
using Core.Storage;

namespace Core.Tests;

// lab08 S6, DoD6 - тести сервісу на InMemory-сховищі: кожен тест створює власне сховище, диск не потрібен.
public class CatalogServiceTests
{
    // lab08 S6 - інваріант: відмова і незмінний стан.
    [Fact]
    public void Receive_WithNegativeQuantity_Throws_AndKeepsState()
    {
        var store = new InMemoryCatalogStore();
        var service = new CatalogService(store);
        var p = service.Add("SKU-1", "Кабель", "м", 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.Receive(p.Id, -5));
        Assert.Equal(10, store.GetById(p.Id)!.Quantity);
    }

    // lab08 S6 - подія тижня 6 як спосіб перевірки: рівно одна, потрібного виду.
    [Fact]
    public void Add_RaisesChangedExactlyOnce()
    {
        var service = new CatalogService(new InMemoryCatalogStore());
        var events = new List<CatalogChangedEventArgs>();
        service.Changed += (_, e) => events.Add(e);

        service.Add("SKU-2", "Гвинт", "шт", 7);

        Assert.Single(events);
        Assert.Equal(CatalogChangeKind.Added, events[0].Kind);
    }

    // lab08 S6, DoD5 - бізнес-правило дає DomainException, а залишок не змінюється.
    [Fact]
    public void Issue_MoreThanStock_ThrowsDomainException_AndKeepsState()
    {
        var store = new InMemoryCatalogStore();
        var service = new CatalogService(store);
        var p = service.Add("SKU-3", "Цвяхи", "кг", 3);

        Assert.Throws<DomainException>(() => service.Issue(p.Id, 5));
        Assert.Equal(3, store.GetById(p.Id)!.Quantity);
    }
}
