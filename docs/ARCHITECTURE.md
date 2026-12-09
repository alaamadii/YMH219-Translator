# Proposed Software Architecture

> **Status:** Core, Infrastructure adapter, and WinForms composition/workflow are implemented. Manual end-to-end UI acceptance remains pending.

## Decision
Use a small layered architecture with dependency direction toward Core, and infrastructure implementations supplied to the WinForms presentation layer. Keep OOP boundaries understandable for YMH219, avoiding unnecessary frameworks.

```mermaid
flowchart TD
  UI["Translator.App (WinForms)"] --> CORE["Translator.Core (models, validation, interfaces)"]
  UI --> INFRA["Translator.Infrastructure (adapters)"]
  INFRA --> CORE
  INFRA --> API["Translation API (MyMemory)"]
  INFRA --> STORE["Local JSON history (optional)"]
  TEST["Translator.Tests"] --> CORE
  TEST --> INFRA
```

## Intended projects
- `Translator.App`: `net10.0-windows`, UI, dependency wiring, translation status and friendly error presentation.
- `Translator.Core`: `net10.0`, `TranslationRequest`, `TranslationResult`, `Language`, validation, `ITranslationService`, optional `IHistoryRepository`.
- `Translator.Infrastructure`: `net10.0`, HTTP translation client, provider-specific DTOs, local JSON repository. Platform-specific TTS should remain in `Translator.App` or a separate Windows-only adapter to avoid contaminating Core.
- `Translator.Tests`: `net10.0`, deterministic unit tests and fake HTTP handler-based integration tests.
These project names and references are in the current solution.

## Responsibilities and boundaries
- **MainForm**: displays text/language controls, validates input, starts/cancels requests, and displays typed status; does not construct API URLs or parse JSON.
- **TranslationValidator**: confirms supported language pair, required text and configured input size.
- **ITranslationService**: asynchronous `TranslateAsync(TranslationRequest, CancellationToken)`; implementation owns provider-specific HTTP behavior.
- **MyMemoryTranslationService**: creates an encoded HTTP request, uses injected `HttpClient`, validates requests against a configured catalog, and checks HTTP/provider status and JSON fields.
- **LanguageCatalog**: defines configured supported codes. The App configures English (`en`) and Turkish (`tr`); only the `en|tr` direction has a manual live smoke check.
- **JsonHistoryRepository (optional)**: persists explicitly enabled, successful translations under user-local data with safe file handling.
- **HistoryForm (optional)**: displays prior translations without contacting remote provider.
- **Speech adapter (optional)**: uses installed Windows voices, reports unavailable voices.

## Sequence — real translation
```mermaid
sequenceDiagram
  actor User
  participant Form as MainForm
  participant Core as Validation/Core
  participant Service as ITranslationService
  participant API as External Translation API
  User->>Form: Select languages, enter text, Translate
  Form->>Core: Validate request
  Core-->>Form: Valid or errors
  Form->>Service: TranslateAsync(request, cancellationToken)
  Service->>API: HTTP GET/POST asynchronously
  API-->>Service: HTTP response / JSON
  Service-->>Form: Result / typed error
  Form-->>User: Translation or clear error; responsive UI
```

## Class relationships
```mermaid
classDiagram
  class TranslationRequest {
    +string SourceText
    +string SourceLanguage
    +string TargetLanguage
  }
  class TranslationResult {
    +string TranslatedText
    +string Provider
  }
  class ITranslationService {
    <<interface>>
    +TranslateAsync(request, cancellationToken)
  }
  class MyMemoryTranslationService {
    -HttpClient httpClient
    +TranslateAsync(request, cancellationToken)
  }
  class TranslationValidator {
    +Validate(request)
  }
  class MainForm
  ITranslationService <|.. MyMemoryTranslationService
  MainForm --> ITranslationService
  MainForm --> TranslationValidator
  ITranslationService ..> TranslationRequest
  ITranslationService ..> TranslationResult
```

## State model
```mermaid
stateDiagram-v2
  [*] --> Idle
  Idle --> Validating: Translate
  Validating --> Idle: Invalid
  Validating --> Translating: Valid
  Translating --> Success: Response accepted
  Translating --> Failed: Network/HTTP/JSON error
  Translating --> Cancelled: Cancel
  Success --> Idle
  Failed --> Idle
  Cancelled --> Idle
```

## Failure boundaries
Use request cancellation and timeouts, typed error translation, request/response validation, and clear user messaging. HTTP failures must not crash the form. No fabricated fallback translation. Ignore stale responses if a user changes inputs mid-request.

## Security/privacy
The text submitted is transferred to an external provider. Avoid submitting sensitive material. Never commit API keys, local translation history, or secrets. No background network calls unrelated to a user-requested translation.

## Alternatives
Direct calls from Form are easier initially but break assignment's service encapsulation goal. A heavy enterprise architecture adds no educational value. Keep thin Core/Infrastructure separation, with an ADR in [DECISIONS.md](DECISIONS.md).

## Implementation contracts
`Program` creates one reusable finite-timeout `HttpClient`, provider adapter, configured catalog and `MainForm`. Core interfaces use Task and CancellationToken without UI types. The Form owns request cancellation, cancels on close/input change, and uses request versions to prevent stale updates. It snapshots input before awaiting and disposes request tokens; on close, it waits for an active call to finish before the app disposes its HttpClient.

## Source layout
- src/Translator.App/Forms/MainForm.cs, MainForm.Designer.cs, Program.cs, optional Speech/
- src/Translator.Core/Models/, Interfaces/, Validation/, Services/
- src/Translator.Infrastructure/Translation/, Translation/Dto/, Persistence/
- tests/Translator.Core.Tests/ and tests/Translator.Infrastructure.Tests/

## Phase 02 scaffold
Translator.slnx contains App (net10.0-windows), Core and Infrastructure (net10.0), and App, Core, and Infrastructure test projects. App references Core and Infrastructure; Infrastructure references Core. Program composes the service and launches MainForm. Assembly markers support smoke checks.

## Phase 03 Core implementation (merged in PR #4)
Models/Language.cs, TranslationRequest.cs, TranslationResult.cs, TranslationError.cs; Interfaces/ITranslationService.cs; Services/LanguageCatalog.cs; Validation/TranslationValidator.cs and ValidationIssue.cs. Core remains independent. Catalog and validator require configuration supplied by future composition root. No HTTP or UI dependencies added.

## Phase 04 API integration
`Translator.Infrastructure.Translation.MyMemoryTranslationService` implements the Core interface using an injected finite-timeout `HttpClient`. Provider DTOs parse the verified response fields. The service validates requests before sending, maps network, timeout, cancellation, HTTP/provider and JSON failures to `TranslationError`, and never logs translation content.

## Phase 05 WinForms integration
`Program` configures only English/Turkish, creates the reusable finite-timeout HTTP client and service, then injects the service and catalog into `MainForm`. The Form provides language selection, input/output, byte count, validation, privacy disclosure, cancellation and user-facing error states. UI orchestration tests use a deterministic fake service; manual UI acceptance is pending.
