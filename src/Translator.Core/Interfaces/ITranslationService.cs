using Translator.Core.Models;

namespace Translator.Core.Interfaces;

public interface ITranslationService
{
    Task<TranslationResult> TranslateAsync(TranslationRequest request, CancellationToken cancellationToken = default);
}
