# User Guide

> Translation, optional history, and local speech controls are implemented. Two application screenshots are linked from README; manual UI/live-provider acceptance remains incomplete.

## Prerequisites
Windows machine with the .NET 10 runtime and network access for live translations.

## Expected workflow
1. Open the Translator desktop application.
2. Choose source language.
3. Choose target language.
4. Type the text to translate.
5. Press **Translate**.
6. Read the translated result or friendly error message.
7. Use **Cancel** to cancel an active request, **Swap** to reverse the selected languages, or **Clear** to reset the form.
8. Optionally select **Save translation** to store the current successful pair locally, **History** to view it later, or **Read aloud** to use an installed local voice for the translated output.

## Offline behavior
The app displays a network/service error and retains source text. Automated tests cover the error status; a manual offline UI demonstration is still pending.

## Optional history
History is saved only when you select **Save translation**; translation results are not persisted automatically. **History** displays saved entries. In that window, **Clear history** asks for confirmation and deletes the history file, including unreadable or interrupted data. The file is stored as JSON under `%LocalAppData%\YMH219-Translator\translation-history.json`; it is not encrypted, so use Clear history on shared or managed devices when appropriate.

If the file is malformed, from an unsupported version, or an interrupted write is detected, the app reports that it was not changed. Clear history is the explicit way to remove it; the app does not silently replace it.

## Optional speech
**Read aloud** uses a locally installed Windows speech voice matching the target language. Speech is not sent to MyMemory. If a compatible voice is missing or unavailable, the app displays a recoverable message. Voice availability varies by device. This development environment has an enabled English (`en-US`) voice but no Turkish voice; audio playback has not yet been manually tested.

## Privacy
Texts submitted for translation are sent to a third-party provider. Avoid entering confidential or identifying information.

## Installation, screenshots and troubleshooting
From the repository root, run `dotnet run --project src/Translator.App` on Windows with .NET 10 installed. The app uses MyMemory; the UI warns that submitted text may be retained. Two user-provided application screenshots are linked from README. Consult [TROUBLESHOOTING.md](TROUBLESHOOTING.md) for provider and setup limitations.

## Setup and example
Run `dotnet restore Translator.slnx`, `dotnet build Translator.slnx --configuration Release`, `dotnet test Translator.slnx --configuration Release`, then `dotnet run --project src/Translator.App`. Select English and Turkish, enter a single paragraph of at most 500 UTF-8 bytes, and select **Translate**. Only the `en|tr` direction has a recorded live smoke check. Automated tests cover history persistence and fake speech/UI behavior; app-level history and audio playback have not been manually verified.

## Validation status
Release build and automated tests run locally on Windows with .NET SDK 10.0.402; exact command results are listed in [TESTING.md](TESTING.md). Manual visual/UI verification, history restart/corruption walkthrough, and actual speech playback remain outstanding. Two screenshots are linked from README.
