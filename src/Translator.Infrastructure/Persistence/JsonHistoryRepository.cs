using System.Text;
using System.Text.Json;
using Translator.Core.Interfaces;
using Translator.Core.Models;

namespace Translator.Infrastructure.Persistence;

public sealed class JsonHistoryRepository : IHistoryRepository
{
    private const int CurrentSchemaVersion = 1;
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string filePath;
    private readonly string temporaryFilePath;
    private readonly SemaphoreSlim operationLock = new(1, 1);

    public JsonHistoryRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        this.filePath = Path.GetFullPath(filePath);
        temporaryFilePath = this.filePath + ".tmp";

        if (Path.GetDirectoryName(this.filePath) is null)
            throw new ArgumentException("The history file must have a parent directory.", nameof(filePath));
    }

    public async Task<IReadOnlyList<TranslationHistoryItem>> LoadAsync(
        CancellationToken cancellationToken = default)
    {
        await operationLock.WaitAsync(cancellationToken);
        try
        {
            var items = await ReadItemsAsync(cancellationToken);
            return items.AsReadOnly();
        }
        finally
        {
            operationLock.Release();
        }
    }

    public async Task SaveAsync(
        TranslationHistoryItem item,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        await operationLock.WaitAsync(cancellationToken);
        try
        {
            var items = await ReadItemsAsync(cancellationToken);
            if (items.Any(existing => existing.Id == item.Id))
                throw new InvalidDataException("A history item with the same identifier already exists.");

            items.Insert(0, item);
            await WriteItemsAsync(items, cancellationToken);
        }
        finally
        {
            operationLock.Release();
        }
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        await operationLock.WaitAsync(cancellationToken);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (File.Exists(filePath))
                File.Delete(filePath);
            if (File.Exists(temporaryFilePath))
                File.Delete(temporaryFilePath);
        }
        finally
        {
            operationLock.Release();
        }
    }

    private async Task<List<TranslationHistoryItem>> ReadItemsAsync(CancellationToken cancellationToken)
    {
        if (File.Exists(temporaryFilePath))
        {
            throw new InvalidDataException(
                "An interrupted history write was found. History was not changed; clear it explicitly to remove the saved data.");
        }

        if (!File.Exists(filePath))
            return [];

        var json = await File.ReadAllTextAsync(filePath, cancellationToken);
        HistoryDocumentDto? document;
        try
        {
            document = JsonSerializer.Deserialize<HistoryDocumentDto>(json, SerializerOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                "The saved translation history is malformed and was not changed.",
                exception);
        }

        if (document is null)
            throw new InvalidDataException("The saved translation history is empty or invalid and was not changed.");
        if (document.SchemaVersion != CurrentSchemaVersion)
            throw new InvalidDataException(
                $"The saved translation history uses unsupported schema version {document.SchemaVersion} and was not changed.");
        if (document.Items is null)
            throw new InvalidDataException("The saved translation history has no item list and was not changed.");

        var items = new List<TranslationHistoryItem>(document.Items.Count);
        var ids = new HashSet<Guid>();
        foreach (var item in document.Items)
        {
            if (item is null
                || item.Id == Guid.Empty
                || string.IsNullOrWhiteSpace(item.SourceText)
                || string.IsNullOrWhiteSpace(item.TranslatedText)
                || string.IsNullOrWhiteSpace(item.SourceLanguageCode)
                || string.IsNullOrWhiteSpace(item.TargetLanguageCode)
                || item.CreatedAtUtc == default)
            {
                throw new InvalidDataException(
                    "The saved translation history contains an invalid item and was not changed.");
            }

            if (!ids.Add(item.Id))
                throw new InvalidDataException("The saved translation history contains duplicate items and was not changed.");

            items.Add(new TranslationHistoryItem(
                item.Id,
                item.SourceText,
                item.TranslatedText,
                item.SourceLanguageCode,
                item.TargetLanguageCode,
                item.CreatedAtUtc));
        }

        return items;
    }

    private async Task WriteItemsAsync(
        IReadOnlyCollection<TranslationHistoryItem> items,
        CancellationToken cancellationToken)
    {
        var document = new HistoryDocumentDto
        {
            SchemaVersion = CurrentSchemaVersion,
            Items = items.Select(item => (HistoryItemDto?)new HistoryItemDto
            {
                Id = item.Id,
                SourceText = item.SourceText,
                TranslatedText = item.TranslatedText,
                SourceLanguageCode = item.SourceLanguageCode,
                TargetLanguageCode = item.TargetLanguageCode,
                CreatedAtUtc = item.CreatedAtUtc
            }).ToList()
        };
        var json = JsonSerializer.Serialize(document, SerializerOptions);
        var directoryPath = Path.GetDirectoryName(filePath)!;
        Directory.CreateDirectory(directoryPath);

        try
        {
            await File.WriteAllTextAsync(
                temporaryFilePath,
                json,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                cancellationToken);
            File.Move(temporaryFilePath, filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryFilePath))
                File.Delete(temporaryFilePath);
        }
    }

    private sealed class HistoryDocumentDto
    {
        public int SchemaVersion { get; set; }
        public List<HistoryItemDto?>? Items { get; set; }
    }

    private sealed class HistoryItemDto
    {
        public Guid Id { get; set; }
        public string? SourceText { get; set; }
        public string? TranslatedText { get; set; }
        public string? SourceLanguageCode { get; set; }
        public string? TargetLanguageCode { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
    }
}
