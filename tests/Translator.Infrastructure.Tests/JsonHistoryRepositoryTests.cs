using System.IO;
using Translator.Core.Models;
using Translator.Infrastructure.Persistence;
using Xunit;

namespace Translator.Infrastructure.Tests;

public sealed class JsonHistoryRepositoryTests
{
    [Fact]
    public async Task LoadAsync_WhenFileDoesNotExistReturnsEmptyHistory()
    {
        using var directory = new TemporaryDirectory();
        var repository = CreateRepository(directory);

        var items = await repository.LoadAsync();

        Assert.Empty(items);
    }

    [Fact]
    public async Task SaveAsyncAndLoadAsync_PreserveExplicitlySavedItem()
    {
        using var directory = new TemporaryDirectory();
        var repository = CreateRepository(directory);
        var item = CreateItem();

        await repository.SaveAsync(item);
        var loadedItems = await repository.LoadAsync();

        var loadedItem = Assert.Single(loadedItems);
        Assert.Equal(item, loadedItem);
        Assert.Contains("\"schemaVersion\": 1", await File.ReadAllTextAsync(directory.FilePath));
    }

    [Theory]
    [InlineData("{")]
    [InlineData("""{"schemaVersion":99,"items":[]}""")]
    public async Task SaveAsync_DoesNotReplaceMalformedOrUnsupportedHistory(string existingContent)
    {
        using var directory = new TemporaryDirectory();
        await File.WriteAllTextAsync(directory.FilePath, existingContent);
        var repository = CreateRepository(directory);

        await Assert.ThrowsAsync<InvalidDataException>(() => repository.SaveAsync(CreateItem()));

        Assert.Equal(existingContent, await File.ReadAllTextAsync(directory.FilePath));
    }

    [Fact]
    public async Task ClearAsync_DeletesHistoryAndInterruptedWriteFile()
    {
        using var directory = new TemporaryDirectory();
        await File.WriteAllTextAsync(directory.FilePath, "{");
        await File.WriteAllTextAsync(directory.FilePath + ".tmp", "interrupted");
        var repository = CreateRepository(directory);

        await repository.ClearAsync();

        Assert.False(File.Exists(directory.FilePath));
        Assert.False(File.Exists(directory.FilePath + ".tmp"));
    }

    [Fact]
    public async Task SaveAsync_WhenInterruptedWriteExistsRequiresExplicitClear()
    {
        using var directory = new TemporaryDirectory();
        await File.WriteAllTextAsync(directory.FilePath + ".tmp", "partial history");
        var repository = CreateRepository(directory);

        await Assert.ThrowsAsync<InvalidDataException>(() => repository.SaveAsync(CreateItem()));

        Assert.False(File.Exists(directory.FilePath));
        Assert.Equal("partial history", await File.ReadAllTextAsync(directory.FilePath + ".tmp"));
    }

    private static JsonHistoryRepository CreateRepository(TemporaryDirectory directory) =>
        new(directory.FilePath);

    private static TranslationHistoryItem CreateItem() =>
        new(
            Guid.Parse("e0a96c9b-e223-4c0a-a302-47f570b8d5c7"),
            "Hello, world!",
            "Merhaba, dünya!",
            "en",
            "tr",
            new DateTimeOffset(2026, 12, 9, 12, 30, 0, TimeSpan.Zero));

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            DirectoryPath = Path.Combine(
                Path.GetTempPath(),
                "YMH219-Translator.Tests",
                Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(DirectoryPath);
            FilePath = Path.Combine(DirectoryPath, "translation-history.json");
        }

        public string DirectoryPath { get; }
        public string FilePath { get; }

        public void Dispose()
        {
            if (Directory.Exists(DirectoryPath))
                Directory.Delete(DirectoryPath, recursive: true);
        }
    }
}
