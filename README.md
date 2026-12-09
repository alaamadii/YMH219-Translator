# YMH219: Multilingual Translator

**Course:** Nesne Tabanlı Programlama (YMH 219) — Fırat University  
**Assignment:** Çok Dilli Sözlük ve Çeviri Uygulaması (API)  
**Student:** Alaa Madi  
**Status:** Translation, optional user-controlled history, and local speech integrations are implemented. Phase 07 is merged; Phase 08 has added screenshot evidence, while full manual acceptance remains pending.

## Project objective
Build a C#/.NET Windows Forms desktop application that translates user-entered text between selected languages through a real translation web API. The assignment focuses on `HttpClient`, `async/await`, JSON parsing with `System.Text.Json`, UI responsiveness, service encapsulation, and recoverable network errors.

## Feature status
- **Implemented:** Core translation contracts and validation; asynchronous MyMemory adapter; WinForms language selection, translation, cancellation and error feedback; optional explicit local history save/view/delete; local Windows text-to-speech for a compatible installed voice.
- **Verified automatically:** Release build and 58 deterministic Core, Infrastructure, and App tests. Automated tests use fixed data and fakes; they do not call MyMemory, require audio hardware, or depend on an installed voice.
- **Manual acceptance pending:** Complete the UI walkthrough for offline behavior, responsiveness/cancellation, history across app restarts and corrupt-file recovery, and speech playback.

## Technology
C#, .NET 10, Windows Forms, `HttpClient`, `System.Text.Json`, MyMemory, `System.Speech` 11.0.1, xUnit, and Windows GitHub Actions. The local development environment has .NET SDK 10.0.402. See [API integration](docs/API_INTEGRATION.md) and [technology stack](docs/TECH_STACK.md) for verified scope and limitations.

## Build and run
On Windows with the .NET 10 SDK:

```powershell
dotnet restore Translator.slnx
dotnet build Translator.slnx --configuration Release
dotnet test Translator.slnx --configuration Release
dotnet run --project src/Translator.App
```

Running the app requires Windows and network access for live translations. It currently exposes English and Turkish. Only English to Turkish (`en|tr`) has a recorded live API smoke check; broader provider language support and the reverse direction are not claimed as manually verified.

## Using optional features
- Select **Save translation** to store the current successful pair locally. Nothing is saved automatically.
- Select **History** to view saved entries or use **Clear history** to delete the history file, including unreadable data.
- Select **Read aloud** to use an installed Windows voice matching the translation's target language. Speech is local and is not sent to MyMemory. Use **Stop speech** to cancel playback.
- History is stored as JSON under the current user's LocalAppData. It is not encrypted; use Clear history on shared or managed devices when appropriate.

## Documentation
The full planning and implementation records are in [docs/](docs/):
- [Project overview](docs/PROJECT_OVERVIEW.md) and [requirements](docs/REQUIREMENTS.md)
- [Architecture](docs/ARCHITECTURE.md), [tech stack](docs/TECH_STACK.md) and [data model](docs/DATA_MODEL.md)
- [API integration](docs/API_INTEGRATION.md), [UI design](docs/UI_DESIGN.md) and [error handling](docs/ERROR_HANDLING.md)
- [Privacy](docs/SECURITY_PRIVACY.md), [testing](docs/TESTING.md), [troubleshooting](docs/TROUBLESHOOTING.md)
- [Decisions](docs/DECISIONS.md), [development journal](docs/DEVELOPMENT.md), [roadmap](docs/ROADMAP.md), [submission checklist](docs/SUBMISSION_CHECKLIST.md), and [user guide](docs/USER_GUIDE.md)
- [Agent instructions](AGENTS.md)

## Translation API and privacy
MyMemory was explicitly allowed as a keyless example in the assignment. Its API endpoint and usage terms were checked on 2026-12-09; one non-sensitive `Hello` / `en|tr` request returned a non-empty translation. The reviewed documentation does not publish an exhaustive supported-language list or complete response schema.

MyMemory's terms state that submitted segments are collected and stored long-term and may be processed with external partners. The application displays a persistent notice and sends text only when the user selects **Translate**. Treat submitted text as potentially retained and do not send confidential or sensitive information. The application does not log translation text, credentials, or request URIs containing user text. No API key or contact email is configured.

History is separately user-controlled: it contains source and translated text only after **Save translation** is selected, stays under LocalAppData, and can be deleted in the History window. Speech uses installed local Windows voices and does not transmit text.

## Screenshots
Two genuine application screenshots were provided and are included below. They are visual evidence only; they do not establish that a live provider request was performed as part of Phase 08.

![Translator showing a sample translation](docs/images/%D9%84%D9%82%D8%B7%D8%A9%20%D8%B4%D8%A7%D8%B4%D8%A9%202026-12-09%20191623.png)

![Translator in its ready state](docs/images/%D9%84%D9%82%D8%B7%D8%A9%20%D8%B4%D8%A7%D8%B4%D8%A9%202026-12-09%20191635.png)

## Known limitations
- One user-authorized live UI check on 2026-12-09 used generic text for English-to-Turkish and displayed a response. Only this one request and pair are verified; the UI also offers Turkish-to-English, which remains unverified.
- Offline demonstration, responsiveness/cancellation, history restart/corruption walkthrough, speech playback, and full manual acceptance remain outstanding.
- On the development machine, speech-voice enumeration found an enabled English (`en-US`) voice and no Turkish voice; audio playback was not tested. Voice availability varies by Windows installation.
- The MyMemory response schema beyond the fields consumed, quota-specific response behavior, and service availability are not guaranteed. The documented anonymous usage limit is 5,000 characters/day and may change.
- The assignment PDF does not specify a submission date.

## Author
**Alaa Madi**

## Development status
Phases 01–07 are merged, including Phase 07 quality work in [PR #8](https://github.com/alaamadii/YMH219-Translator/pull/8), whose Windows CI passed. Phase 08 final-submission preparation is in [PR #9](https://github.com/alaamadii/YMH219-Translator/pull/9). The author requested that the student number be omitted; other manual acceptance remains pending. See [docs/ROADMAP.md](docs/ROADMAP.md) and [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) for evidence and outstanding work.
