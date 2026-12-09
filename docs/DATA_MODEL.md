# Data Model and DTO Plan

> Core models are implemented. The minimal MyMemory DTOs described below were added in Phase 04; they intentionally include only fields observed and consumed by the adapter.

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

## TranslationHistoryItem (optional)
- `Id: Guid`
- `SourceText`, `TranslatedText`: sensitive local contents, not logged or committed.
- `SourceLanguageCode`, `TargetLanguageCode`
- `CreatedAtUtc: DateTimeOffset`

## Provider-specific DTO
`MyMemoryResponseDto` and `MyMemoryResponseDataDto` are internal Infrastructure types. They model nullable `responseStatus`, `responseData`, and `translatedText` fields observed in the live sample. Unknown fields, including match scores, are ignored. Do not treat a provider match score as translation accuracy. A complete official response schema is not available in the reviewed documentation.

## Persistence (optional)
Local user-specific JSON under `Environment.SpecialFolder.LocalApplicationData`, not the repo. Use explicit history preference, error handling for missing/corrupt files, atomic replacement where feasible, and deletion behavior.

## State
`Idle`, `Validating`, `Translating`, `Success`, `Failed`, `Cancelled`. Prevent late HTTP responses from overwriting newer state.

## Concrete model contracts
Use immutable request and language records. Result carries successful text or typed failure: Validation, Network, Timeout, Cancelled, RateLimited, ProviderRejected, InvalidResponse, Unexpected. Provider DTO fields nullable until validated. History uses versioned JSON envelope with schemaVersion and items; UTC timestamps, GUID IDs and Unicode. Reject unsupported versions without overwriting original file.

## Implemented contracts
Language and TranslationRequest are sealed records; request ToString omits text. TranslationResult is a sealed immutable class with Success and Failure factories, nullable success fields on failure, and typed TranslationError. ValidationIssue enumerates text, language, size and Unicode errors. History models and persistence are not implemented.
