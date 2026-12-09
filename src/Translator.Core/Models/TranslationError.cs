namespace Translator.Core.Models;

public enum TranslationError
{
    Validation, Network, Timeout, Cancelled, RateLimited,
    ProviderRejected, InvalidResponse, Unexpected
}
