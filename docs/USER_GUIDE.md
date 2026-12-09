# User Guide (Planned)

> Not yet executable. Replace this guide with verified instructions/screenshots after implementation.

## Prerequisites
Windows machine, compatible installed .NET runtime (target .NET 10 pending confirmation), and network access to the configured translation service.

## Expected workflow
1. Open the Translator desktop application.
2. Choose source language.
3. Choose target language.
4. Type the text to translate.
5. Press **Translate**.
6. Read the translated result or friendly error message.
7. Optionally copy output, reverse languages, or view history when features exist.

## Offline behavior
The application must not crash. It should explain the network/service problem and retain user text.

## Optional history
When implemented, history should be user-controlled, stored locally and have deletion behavior. Do not mistake history for a professor-mandated feature.

## Privacy
Texts submitted for translation are sent to a third-party provider. Avoid entering confidential or identifying information.

## Installation, screenshots and troubleshooting
Precise build/start steps and authentic screenshots will be added in implementation PRs. Consult [TROUBLESHOOTING.md](TROUBLESHOOTING.md) once verified.

## Planned setup and example
After initialization clone repository, check dotnet --info, restore/build, then run `dotnet run --project src/Translator.App`. These commands are not verified yet. Select English/Turkish, enter Hello, Translate, then Copy. Cancel slow requests; reconnect and retry offline errors. Optional history and speech instructions become final after implementation.

## Phase 02 setup
On Windows with stable .NET 10 SDK, clone repository and run dotnet restore Translator.slnx, dotnet build Translator.slnx -c Release, dotnet test Translator.slnx -c Release, and dotnet run --project src/Translator.App. Only initialization shell is expected. Commands and GUI launch remain unverified locally.
