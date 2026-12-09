# Data Model and DTO Plan

> Core models and optional Phase 06 history/speech contracts are implemented. The minimal MyMemory DTOs described below were added in Phase 04; they intentionally include only fields observed and consumed by the adapter.

## TranslationRequest
- `SourceText: string`: required; preserved as entered and validated against the provider's 500-byte UTF-8 limit.
- `SourceLanguageCode: string`: provider-supported source code.
- `TargetLanguageCode: string`: provider-supported target code.

## TranslationResult
- `TranslatedText: string`: non-empty content returned by actual provider.
- `Provider: string`: chosen service identifier.
- `SourceLanguageCode`, `TargetLanguageCode`: selected pair.
- Optional provider metadata only when verified and safe to expose.

## Language
- `Code: string`: provider-approved BCP-47 or service-specific language code.
- `DisplayName: string`: user-facing text.

## TranslationHistoryItem (optional, implemented)
- `Id: Guid`
- `SourceText`, `TranslatedText`: sensitive local contents, not logged or committed.
- `SourceLanguageCode`, `TargetLanguageCode`
- `CreatedAtUtc: DateTimeOffset`
- The model is immutable, validates required values, normalizes the timestamp to UTC, and omits text from `ToString()`.

## Provider-specific DTO
`MyMemoryResponseDto` and `MyMemoryResponseDataDto` are internal Infrastructure types. They model nullable `responseStatus`, `responseData`, and `translatedText` fields observed in the live sample. Unknown fields, including match scores, are ignored. Do not treat a provider match score as translation accuracy. A complete official response schema is not available in the reviewed documentation.

## Persistence (optional, implemented)
`IHistoryRepository` exposes asynchronous load/save/clear operations. `JsonHistoryRepository` serializes a `schemaVersion: 1` document with an `items` array under the current user's LocalAppData, not the repository. Only the explicit Save action writes a record. Missing files mean empty history. Malformed items, malformed JSON, unsupported schema versions, and interrupted `.tmp` writes are reported and not silently overwritten. Writes use a temporary file followed by replacement; explicit Clear deletes both the history and its interrupted-write file.

The JSON contains source and translated text in plaintext. It is local to the Windows profile, not encrypted, and never written to logs or source control.

## Speech contract (optional, implemented)
`ITextToSpeechService` is platform-neutral; `SpeechOperationResult` describes started/stopped, no-compatible-voice, and unavailable outcomes. The Windows App implementation uses `System.Speech` and speaks only translated output using an installed voice in the target language family. Voice presence does not prove that audio playback succeeds; device-level acceptance remains pending.

## State
`Idle`, `Validating`, `Translating`, `Success`, `Failed`, `Cancelled`. Prevent late HTTP responses from overwriting newer state.

## Concrete model contracts
Use immutable request and language records. Result carries successful text or typed failure: Validation, Network, Timeout, Cancelled, RateLimited, ProviderRejected, InvalidResponse, Unexpected. Provider DTO fields nullable until validated. History uses versioned JSON envelope with schemaVersion and items; UTC timestamps, GUID IDs and Unicode. Reject unsupported versions without overwriting the original file.

## Implemented contracts
Language and TranslationRequest are sealed records; request ToString omits text. TranslationResult is a sealed immutable class with Success and Failure factories, nullable success fields on failure, and typed TranslationError. ValidationIssue enumerates text, language, size and Unicode errors. Translation history and speech contracts are implemented; file persistence and Windows voice details remain in their designated layers.
