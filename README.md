# YMH219 : Multilingual Translator

**Course:** Nesne Tabanlı Programlama (YMH 219) — Fırat University  
**Assignment:** Çok Dilli Sözlük ve Çeviri Uygulaması (API)  
**Student:** Alaa Madi  
**Status:** **Planning only — application is not implemented yet.**

## Project objective
Build a C#/.NET Windows Forms desktop application that translates user-entered text between selected languages by calling a real translation web API. The assignment focuses on `HttpClient`, `async/await`, JSON parsing with `System.Text.Json`, UI responsiveness, independent service encapsulation, and recoverable network errors.

## Expected features (not yet implemented)
- Source and target language selections.
- Source text input and displayed translated output.
- Real asynchronous translation request with clear progress.
- Graceful offline, service and invalid-response errors.
- Service class independent of Windows Forms.
- Optional translation history, local JSON history file, predefined language menu, and TTS.

## Proposed technology
C#, .NET 10 (pending environment verification), Windows Forms, `HttpClient`, `System.Text.Json`, MyMemory API **candidate** (not yet validated), xUnit (planned), Windows GitHub Actions (planned). No paid API or database is mandatory.

## Setup and running
**Not yet available.** No solution, executable, or completed app exists in the planning phase. STEP 02 will add and verify precise restore/build/run steps on Windows.

## Documentation
The full planning documents are in [docs/](docs/):
- [Project overview](docs/PROJECT_OVERVIEW.md) and [requirements](docs/REQUIREMENTS.md)
- [Architecture](docs/ARCHITECTURE.md), [tech stack](docs/TECH_STACK.md) and [data model](docs/DATA_MODEL.md)
- [API integration](docs/API_INTEGRATION.md), [UI plan](docs/UI_DESIGN.md) and [error handling](docs/ERROR_HANDLING.md)
- [Privacy](docs/SECURITY_PRIVACY.md), [testing](docs/TESTING.md), [troubleshooting](docs/TROUBLESHOOTING.md)
- [Decisions](docs/DECISIONS.md), [development journal](docs/DEVELOPMENT.md), [roadmap](docs/ROADMAP.md), [submission checklist](docs/SUBMISSION_CHECKLIST.md), and [user guide](docs/USER_GUIDE.md)
- [Codex/agent instructions](AGENTS.md)

## Translation API and privacy
MyMemory is a **candidate** because the teacher explicitly offers it as a keyless example. The actual provider, usage limits, privacy policies, supported language list and response schema must be verified before feature development.

Translation text will be sent to an external service only upon a user-requested translation. Do not submit confidential text; never commit keys or private history.

## Screenshots
No authentic application screenshots exist yet. At least **two real screenshots** must be added after implementation, before submission.

## Known limitations / development notes
- No GUI, API client, runnable code or tests are implemented in STEP 01.
- Platform and package compatibility have not been validated.
- Provider reliability, rate limits and language coverage are not guaranteed.
- The assignment PDF does not state a submission date.
- Optional capabilities must not delay mandatory requirements.

## Author
**Alaa Madi** — student number **to be added by the student** before final submission.

## Phase 02 — Initialization update
The five-project .NET 10 solution and minimal Windows Forms shell are now scaffolded on the initialization branch. Earlier planning descriptions are historical; translation features remain unimplemented. On Windows with .NET 10 SDK: `dotnet restore Translator.slnx`, `dotnet build Translator.slnx -c Release`, `dotnet test Translator.slnx -c Release`, `dotnet run --project src/Translator.App`. Local SDK unavailable; Windows CI verification and manual GUI launch pending. See docs/DEVELOPMENT.md.

## Phase 03 — Core domain update
Core now defines translation models, asynchronous service contract, configurable language catalog and UTF-8 input validation. Domain tests use synthetic language fixtures; actual provider support and limits are pending Phase 04. No real translation or UI functionality yet. CI verification pending.
