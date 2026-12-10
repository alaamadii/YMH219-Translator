# YMH219 Multilingual Translator

[![Windows .NET CI](https://github.com/alaamadii/YMH219-Translator/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/alaamadii/YMH219-Translator/actions/workflows/dotnet.yml)

A C# Windows Forms application that translates text between English and Turkish through the MyMemory web API. The project demonstrates object-oriented design, asynchronous HTTP requests, JSON parsing, responsive UI behavior, validation, and recoverable error handling.

| Course information | Details |
|---|---|
| Course | Nesne Tabanlı Programlama (YMH 219), Fırat University |
| Assignment | Çok Dilli Sözlük ve Çeviri Uygulaması (API) |
| Student | Alaa Madi |
| Student number | Omitted at the author's request |

## Features

- Select English or Turkish as the source and target language.
- Send translations asynchronously without freezing the interface.
- Cancel an active request and prevent stale responses from replacing newer input.
- Show clear feedback for invalid input, offline/network failures, timeouts, rate limits, rejected requests, and invalid provider responses.
- Save successful translations locally only when the user chooses **Save translation**.
- View and clear the local translation history.
- Read translated text aloud through a compatible locally installed Windows voice.
- Display a UTF-8 byte counter and enforce MyMemory's documented 500-byte request limit.
- Keep HTTP and provider JSON logic outside the WinForms form through `ITranslationService`.

## Screenshots

### Successful translation

![English-to-Turkish translation displayed in the application](docs/images/01-successful-translation.png)

### Ready state

![Translator application ready for input](docs/images/02-ready-state.png)

## Technologies and packages

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application platform |
| Windows Forms | Desktop user interface |
| `HttpClient` and `async`/`await` | Non-blocking API communication |
| `System.Text.Json` | Provider response and local history serialization |
| MyMemory API | Keyless external translation service |
| `System.Speech` 11.0.1 | Optional local Windows text-to-speech |
| xUnit and Microsoft.NET.Test.Sdk | Deterministic automated tests |
| GitHub Actions | Windows restore, build, and test workflow |

MyMemory is used without an API key or contact email. Automated tests use fakes and fixed responses; they do not call the live provider.

## Requirements

- Windows with the .NET 10 SDK installed.
- Internet access for live translation.
- An installed Windows voice matching the target language for the optional speech feature.

## Setup and run

```powershell
git clone https://github.com/alaamadii/YMH219-Translator.git
cd YMH219-Translator
dotnet restore Translator.slnx
dotnet build Translator.slnx --configuration Release
dotnet test Translator.slnx --configuration Release
dotnet run --project src/Translator.App
```

## How to use

1. Select different source and target languages.
2. Enter one paragraph containing no more than 500 UTF-8 bytes.
3. Select **Translate** and wait for the provider response.
4. Optionally use **Save translation**, **History**, or **Read aloud**.
5. Use **Cancel** to stop an active request, **Swap** to reverse the selected languages, or **Clear** to reset the form.

History is stored as unencrypted JSON under `%LocalAppData%\YMH219-Translator\translation-history.json`. It is never saved automatically and can be deleted from the History window.

## Project structure

```text
src/
  Translator.App/             WinForms UI, composition root, and Windows speech
  Translator.Core/            Models, validation, service contracts, and language catalog
  Translator.Infrastructure/  MyMemory HTTP adapter and JSON history repository
tests/
  Translator.App.Tests/
  Translator.Core.Tests/
  Translator.Infrastructure.Tests/
docs/                          Requirements, design, testing, privacy, and user guidance
```

The UI depends on abstractions from Core. Provider-specific HTTP and JSON handling stays in Infrastructure, and the Windows-only speech implementation stays in the App project.

## Testing

The solution contains 58 deterministic tests across Core, Infrastructure, and App. They cover validation, architecture boundaries, URL encoding, provider/error mapping, cancellation, stale-response protection, history persistence and recovery, and UI orchestration with fakes. The Windows GitHub Actions workflow restores, builds, and tests the solution without depending on provider uptime, audio hardware, or installed voices.

Detailed commands and evidence are recorded in [docs/TESTING.md](docs/TESTING.md).

## Privacy

Selecting **Translate** sends the entered text and language pair to MyMemory over HTTPS. MyMemory states that submitted segments may be retained and processed with partners. Do not submit confidential, sensitive, or identifying text. The application does not log translation text, credentials, request URIs, or response bodies.

Saved history is separate, local, opt-in, and unencrypted. Text-to-speech uses installed Windows voices and does not send speech text to another service. See [docs/SECURITY_PRIVACY.md](docs/SECURITY_PRIVACY.md) for the complete data-flow notes.

## Known limitations

- The UI currently exposes only English and Turkish.
- Only English-to-Turkish has a recorded live API/UI smoke check; the reverse direction is implemented but has not been manually verified.
- Live translation depends on MyMemory availability, terms, schema, and anonymous usage limits.
- Offline behavior, slow-request responsiveness/cancellation, history across restarts and corrupt-file recovery, and audible speech playback still need a complete manual acceptance walkthrough.
- Voice availability varies by Windows installation; the development machine had an English voice but no Turkish voice.
- Local history is plaintext and is readable by anyone with access to the Windows profile.
- The assignment sheet leaves the submission deadline blank.

## Documentation

- [User guide](docs/USER_GUIDE.md)
- [Requirements and traceability](docs/REQUIREMENTS.md)
- [Architecture](docs/ARCHITECTURE.md)
- [API integration](docs/API_INTEGRATION.md)
- [Testing evidence](docs/TESTING.md)
- [Troubleshooting](docs/TROUBLESHOOTING.md)
- [Submission checklist](docs/SUBMISSION_CHECKLIST.md)
- [Development history](docs/DEVELOPMENT.md) and [roadmap](docs/ROADMAP.md)

## Author

**Alaa Madi**

The student number is intentionally not published. The course handout lists it as required submission content, so this remains an explicit checklist item rather than a fabricated value.
