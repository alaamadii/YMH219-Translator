# YMH219 : Multilingual Translator

**Course:** Nesne Tabanlı Programlama (YMH 219) — Fırat University  
**Assignment:** Çok Dilli Sözlük ve Çeviri Uygulaması (API)  
**Student:** Alaa Madi  
**Status:** Core contracts, the MyMemory API adapter, and the WinForms translation workflow are implemented. Manual UI acceptance and final submission evidence remain pending.

## Project objective
Build a C#/.NET Windows Forms desktop application that translates user-entered text between selected languages by calling a real translation web API. The assignment focuses on `HttpClient`, `async/await`, JSON parsing with `System.Text.Json`, UI responsiveness, independent service encapsulation, and recoverable network errors.

## Feature status
- **Implemented:** Core translation contracts and validation; asynchronous MyMemory HTTP adapter with provider response validation and typed failures; WinForms language selection, input/output, explicit translate action, cancellation, validation feedback, and provider error messages.
- **Verified automatically:** Release build and deterministic Core, Infrastructure, and App tests. Automated tests do not contact MyMemory.
- **Manual acceptance pending:** Launch and exercise the UI on Windows with a live translation and offline/error conditions; check responsiveness and capture genuine screenshots.
- **Optional and not yet implemented:** Translation history, local JSON history, and text-to-speech.

## Technology
C#, .NET 10, Windows Forms, `HttpClient`, `System.Text.Json`, MyMemory, xUnit, and Windows GitHub Actions. The local development environment has .NET SDK 10.0.402. The API provider is selected for this phase; see [API integration](docs/API_INTEGRATION.md) for verified scope and limitations.

## Build and run
On Windows with the .NET 10 SDK:

```powershell
dotnet restore Translator.slnx
dotnet build Translator.slnx --configuration Release
dotnet test Translator.slnx --configuration Release
dotnet run --project src/Translator.App
```

The WinForms application is now connected to the API service. Running it requires Windows and network access for live translations. The app exposes English and Turkish; the only live provider smoke check recorded so far was English to Turkish (`en|tr`), so other directions and provider language coverage are not claimed as manually verified.

## Documentation
The full planning documents are in [docs/](docs/):
- [Project overview](docs/PROJECT_OVERVIEW.md) and [requirements](docs/REQUIREMENTS.md)
- [Architecture](docs/ARCHITECTURE.md), [tech stack](docs/TECH_STACK.md) and [data model](docs/DATA_MODEL.md)
- [API integration](docs/API_INTEGRATION.md), [UI plan](docs/UI_DESIGN.md) and [error handling](docs/ERROR_HANDLING.md)
- [Privacy](docs/SECURITY_PRIVACY.md), [testing](docs/TESTING.md), [troubleshooting](docs/TROUBLESHOOTING.md)
- [Decisions](docs/DECISIONS.md), [development journal](docs/DEVELOPMENT.md), [roadmap](docs/ROADMAP.md), [submission checklist](docs/SUBMISSION_CHECKLIST.md), and [user guide](docs/USER_GUIDE.md)
- [Codex/agent instructions](AGENTS.md)

## Translation API and privacy
MyMemory was explicitly allowed as a keyless example in the assignment. Its API endpoint and usage terms were checked on 2026-12-09; one non-sensitive `Hello` / `en|tr` smoke request confirmed a successful response at that time. The reviewed documentation does not publish an exhaustive supported-language list or full response schema. Do not assume other language pairs are verified.

MyMemory's terms state that submitted segments are collected and stored long-term and may be processed with external partners. The application displays a persistent notice and sends text only when the user explicitly selects **Translate**. Treat text sent to the provider as potentially retained and do not submit confidential or sensitive content. The application does not log or persist translation text. No API key, contact email, or local history is configured.

## Screenshots
No authentic application screenshots exist yet. At least **two real screenshots** must be added after implementation, before submission.

## Known limitations / development notes
- Only the `en|tr` language pair has been manually verified. The UI offers English and Turkish; reverse-direction and broader provider language coverage are not manually verified.
- End-to-end manual UI acceptance, including live translation, offline behavior, responsiveness, and authentic screenshots, remains outstanding.
- MyMemory's response schema beyond the consumed fields, quota-specific response behavior, and service availability are not guaranteed by this project.
- MyMemory's anonymous usage limit is documented as 5,000 characters/day; provider limits may change.
- The assignment PDF does not state a submission date.
- Optional capabilities must not delay mandatory requirements.

## Author
**Alaa Madi** — student number **to be added by the student** before final submission.

## Development status
Phases 01–04 are merged. Phase 05 implements the WinForms workflow and deterministic UI orchestration tests; manual acceptance remains outstanding. See [docs/ROADMAP.md](docs/ROADMAP.md) and [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) for the phase-by-phase record.
