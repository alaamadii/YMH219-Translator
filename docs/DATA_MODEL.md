# Data Model and DTO Plan

> Proposed shapes; actual names and fields subject to implementation review.

## TranslationRequest
- `SourceText: string`: required; trim/size rules documented.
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
Model only actual JSON fields verified against response samples, in Infrastructure, not Core. Do not treat an external numeric match score as translation accuracy without validation.

## Persistence (optional)
Local user-specific JSON under `Environment.SpecialFolder.LocalApplicationData`, not the repo. Use explicit history preference, error handling for missing/corrupt files, atomic replacement where feasible, and deletion behavior.

## State
`Idle`, `Validating`, `Translating`, `Success`, `Failed`, `Cancelled`. Prevent late HTTP responses from overwriting newer state.

## Concrete model contracts
Use immutable request and language records. Result carries successful text or typed failure: Validation, Network, Timeout, Cancelled, RateLimited, ProviderRejected, InvalidResponse, Unexpected. Provider DTO fields nullable until validated. History uses versioned JSON envelope with schemaVersion and items; UTC timestamps, GUID IDs and Unicode. Reject unsupported versions without overwriting original file.

## Phase 03 implemented contracts
Language and TranslationRequest are sealed records; request ToString omits text. TranslationResult is a sealed immutable class with Success and Failure factories, nullable success fields on failure, and typed TranslationError. ValidationIssue enumerates text, language, size and Unicode errors. No history or provider DTOs yet.
