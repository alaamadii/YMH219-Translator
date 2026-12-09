# User Guide

> Phase 05 UI implementation is in place. Manual live UI acceptance and screenshots have not yet been completed.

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

## Offline behavior
The app displays a network/service error and retains source text. Automated tests cover the error status; a manual offline UI demonstration is still pending.

## Optional history
When implemented, history should be user-controlled, stored locally and have deletion behavior. Do not mistake history for a professor-mandated feature.

## Privacy
Texts submitted for translation are sent to a third-party provider. Avoid entering confidential or identifying information.

## Installation, screenshots and troubleshooting
From the repository root, run `dotnet run --project src/Translator.App` on Windows with .NET 10 installed. The app uses MyMemory; the UI warns that submitted text may be retained. No genuine application screenshots have been recorded yet. Consult [TROUBLESHOOTING.md](TROUBLESHOOTING.md) for provider and setup limitations.

## Setup and example
Run `dotnet restore Translator.slnx`, `dotnet build Translator.slnx --configuration Release`, `dotnet test Translator.slnx --configuration Release`, then `dotnet run --project src/Translator.App`. Select English and Turkish, enter a single paragraph of at most 500 UTF-8 bytes, and select **Translate**. Only the `en|tr` direction has a recorded live smoke check. Optional history and speech are not implemented.

## Validation status
Release build and automated tests run locally on Windows with .NET SDK 10.0.402; exact command results are listed in [TESTING.md](TESTING.md). Manual visual/UI verification and screenshots remain outstanding.
