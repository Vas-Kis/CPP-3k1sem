using Core.Domain;

namespace Core.Abstractions;

// lab08 S3 - асинхронний контракт імпорту: результат через Task<T>, скасування через токен.
public interface ICatalogImporter
{
    Task<IReadOnlyList<Product>> LoadAsync(string path, CancellationToken ct = default);
}
