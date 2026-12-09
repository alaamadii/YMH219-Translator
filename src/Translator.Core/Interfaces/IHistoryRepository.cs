using Translator.Core.Models;

namespace Translator.Core.Interfaces;

public interface IHistoryRepository
{
    Task<IReadOnlyList<TranslationHistoryItem>> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(TranslationHistoryItem item, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}
