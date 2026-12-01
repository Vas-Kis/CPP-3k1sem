using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

// lab08 S3 - async-імпорт JSON: справжній асинхронний ввід-вивід, скасування, DomainException для поганих даних.
public sealed class JsonCatalogImporter : ICatalogImporter
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    // lab08 DoD3 - токен у сигнатурі, передається в DeserializeAsync і перевіряється в циклі.
    public async Task<IReadOnlyList<Product>> LoadAsync(string path, CancellationToken ct = default)
    {
        // lab08 S3 - уже скасований токен зупиняє роботу ще до відкриття файлу.
        ct.ThrowIfCancellationRequested();

        // lab08 S3, DoD2 - useAsync: true дає справжнє асинхронне читання, без Task.Run.
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
            FileShare.Read, 4096, useAsync: true);
        var dtos = await JsonSerializer.DeserializeAsync<List<ProductDto>>(stream, Options, ct)
            ?? throw new DomainException($"Файл {Path.GetFileName(path)} не містить списку.");

        var result = new List<Product>(dtos.Count);
        for (var i = 0; i < dtos.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            if (dtos[i] is null)
                throw new DomainException($"Запис {i + 1}: порожній запис.");

            // lab08 S3, DoD5 - поганий запис стає DomainException з номером запису; inner зберігає причину.
            try { result.Add(Product.FromDto(dtos[i])); }
            catch (ArgumentException ex)
            { throw new DomainException($"Запис {i + 1}: {ex.Message}", ex); }
        }
        return result;
    }
}
