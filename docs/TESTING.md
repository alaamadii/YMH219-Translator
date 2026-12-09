# Testing Strategy and Evidence

> **Phase 07 status:** Release build and all 58 deterministic Core, Infrastructure, and App tests pass locally. A limited empty-input UI check passed; full WinForms, history, live UI/provider, and actual speech playback acceptance remain pending.

## Layers
- Unit tests for request validation, mapping of error states, language catalog, UI-independent logic.
- HTTP contract tests using fake `HttpMessageHandler` and exact sample JSON; never require live API in CI.
- Optional file history tests using temporary directories and corrupted input.
- Manual WinForms acceptance tests on Windows, including responsive UI.
- Clearly separated live API smoke test with provider name, request, date and observed result (without sensitive user input).

## Planned test cases
| ID | Scenario | Expected outcome | Status |
|---|---|---|---|
| TC-01 | Valid provider response | Translated content shown | Adapter fixture test passed; App fake-service flow tested; live UI pending |
| TC-02 | Empty input | Validation error, no request | Core validation and App no-service-call test passed |
| TC-03 | Unsupported language | Validation error | Adapter rejects before HTTP |
| TC-04 | Offline/DNS failure | Helpful message; no crash | Adapter maps network error; App fake-result feedback test passed; manual offline UI pending |
| TC-05 | Timeout | Helpful timeout; retry possible | Adapter maps simulated timeout; UI message implemented; manual UI check pending |
| TC-06 | HTTP 429 | Quota/rate limit message | Adapter maps to `RateLimited`; UI message implemented; manual UI check pending |
| TC-07 | HTTP 5xx | Service error message | Adapter maps unsuccessful HTTP status; UI message implemented; manual UI check pending |
| TC-08 | Malformed/missing JSON | Provider response error | Adapter returns `InvalidResponse`; UI message implemented; manual UI check pending |
| TC-09 | User cancels request | Cancelled, no stale result | Adapter cancellation test passed; App verifies input-edit and close cancellation/stale rejection; Cancel button manual test pending |
| TC-10 | Repeated click | No duplicate/conflicting result | Translate is disabled while active; manual interaction test pending |
| TC-11 | Slow response | UI remains responsive | Async path implemented; manual window responsiveness test pending |
| TC-12 | Turkish/Arabic Unicode | Input/output correctly handled | UTF-8 query encoding tested; Arabic RTL behavior implemented; rendered UI check pending |
| TC-13 | History persistence (optional) | Explicitly saved item survives reload | Repository round-trip test passed; actual app restart walkthrough pending |
| TC-14 | Corrupt history (optional) | Error without silent overwrite; user can delete | Malformed/unsupported/interrupted-write refusal and clear tests passed; History UI walkthrough pending |
| TC-15 | Missing TTS voice (optional) | Recoverable feedback; no crash | App fake-service test passed; installed voices vary and app audio was not tested |
| TC-16 | Wrong or missing API key if used | No key leaked; failure clear | Not applicable to current keyless provider |

## Release validation commands
```powershell
dotnet restore Translator.slnx
dotnet build Translator.slnx --configuration Release --no-restore
dotnet test Translator.slnx --configuration Release --no-build
```

## Evidence template
- Test ID:
- Source implementation:
- Automated/manual:
- Windows/runtime version:
- Steps / sample input (non-sensitive):
- Expected:
- Actual:
- Pass/Fail/Blocked:
- Date:
- Issue/PR:

## Exit criteria
Mandatory functional scenarios completed, actual test evidence recorded, two genuine application screenshots and a usable README. History restart/corruption UI checks, hardware/voice playback and live network tests must not be falsely described as CI coverage.

## Phase 04 automated tests
`MyMemoryTranslationServiceTests` uses a fake `HttpMessageHandler` and fixed JSON fixtures. It covers encoded Unicode/query delimiters, canonical codes, invalid input without a request, HTTP/provider rejection, malformed/incomplete responses, network errors, caller cancellation, and configured timeout. No automated test contacts MyMemory.

## Manual API smoke check
On 2026-12-09, one non-sensitive `Hello` request for `en|tr` returned HTTP 200 and a non-empty `responseData.translatedText`. This was a separate live provider check, not an automated test. It does not verify other language pairs, long-term availability, quota-error behavior, or UI integration.

## Manual UI acceptance
Still pending: build and launch the integrated WinForms app, test responsiveness/cancellation/offline behavior, record OS/SDK/date and actual results, and capture genuine success/error screenshots. CI and automated tests must remain independent of provider uptime.

## Phase 02 smoke tests
The Core and Infrastructure architecture suites include four assembly identity/reference checks. They run as part of the full Release test commands above and passed in the Phase 05 run. These are not translation tests; assembly metadata checks do not replace inspection of project references.

## Phase 03 tests
`DomainTests` contains deterministic validation, catalog, result invariant and request privacy tests; architecture tests verify assembly boundaries.

## Phase 04 command evidence
Environment: Windows x64, .NET SDK 10.0.402.

- `dotnet restore Translator.slnx` — passed; all projects up to date.
- `dotnet build Translator.slnx --configuration Release --no-restore` — passed; 0 warnings, 0 errors.
- `dotnet test Translator.slnx --configuration Release --no-build` — passed; 37 tests total (21 Core, 16 Infrastructure), 0 failed, 0 skipped.
- Targeted `dotnet test tests\Translator.Infrastructure.Tests\Translator.Infrastructure.Tests.csproj --configuration Release` — passed 16 Infrastructure tests.
- Windows .NET CI passed for implementation commit `5b9f512`: [run 48246688432](https://github.com/alaamadii/YMH219-Translator/actions/runs/48246688432).

## Phase 05 automated tests
`MainFormTests` uses deterministic fake `ITranslationService` implementations and never calls MyMemory. It verifies that typing and empty input cause no service call, network failures preserve source text and show actionable feedback, and editing/closing cancels active tokens while preventing late results from updating the form.

## Phase 05 command evidence
Environment: Windows x64, .NET SDK 10.0.402.

- `dotnet restore Translator.slnx` — passed.
- `dotnet build Translator.slnx --configuration Release --no-restore` — passed; 0 warnings, 0 errors.
- `dotnet test Translator.slnx --configuration Release --no-build` — passed; 42 tests total (21 Core, 16 Infrastructure, 5 App), 0 failed, 0 skipped.
- Manual WinForms launch, live UI translation, visual responsiveness, offline demonstration, and screenshots — not performed; remain acceptance work.
- PR #6 Windows `build-test` passed for implementation commit `be8e25c`: [run 48270473857](https://github.com/alaamadii/YMH219-Translator/actions/runs/48270473857).

## Phase 06 automated tests
`JsonHistoryRepositoryTests` uses fixed records and an isolated temporary directory. It verifies missing-file behavior, JSON round-trip, refusal to replace malformed, unsupported-version, or interrupted-write data, and explicit deletion of unreadable history and interrupted-write files. `MainFormTests` uses fake history and speech services to verify that translations are not saved automatically, explicit save content, visible corrupt-history feedback, translated-output-only speech input, target language selection, and recoverable missing-voice feedback. No test calls MyMemory or uses an actual speech engine/audio device.

## Phase 06 provider/dependency and voice evidence
On 2026-12-09, the Microsoft Learn `SpeechSynthesizer` and `GetInstalledVoices` API pages and NuGet `System.Speech` package page were checked; see [DECISIONS.md](DECISIONS.md) for links and compatibility details. `dotnet restore` and the Windows-targeted Release build verified package integration. Windows voice enumeration on this machine found one enabled English (`en-US`) voice and no Turkish voice. This was an availability check, not an audio playback test; actual app speech playback remains pending.

## Phase 06 command evidence
Environment: Windows x64, .NET SDK 10.0.402.

- `dotnet restore Translator.slnx` — passed; the App test project restored and the remaining projects were up to date.
- `dotnet build Translator.slnx --configuration Release --no-restore` — passed; 0 warnings, 0 errors.
- `dotnet test Translator.slnx --configuration Release --no-build` — passed; 52 tests total (21 Core, 22 Infrastructure, 9 App), 0 failed, 0 skipped.
- Live MyMemory requests, WinForms UI acceptance, history across app restarts, manual corrupt-file recovery, actual speech playback, and screenshots — not performed.

## Phase 07 automated tests
The Infrastructure suite adds `MyMemoryTranslationServiceTests.TranslateAsync_MapsResponseBodyReadFailure`, which uses a fake `HttpContent` that throws `IOException` while the response body is read. It verifies the adapter returns `Network` without translation text. `MainFormTests.TypedProviderErrorsShowActionableFeedback` uses fixed typed failures to verify user-facing messages for timeout, rate limiting, provider rejection, invalid response, and unexpected errors. These tests are deterministic and do not call MyMemory.

## Phase 07 command evidence
Environment: Windows x64, .NET SDK 10.0.402.

- `dotnet restore Translator.slnx` — passed; all projects up to date.
- `dotnet build Translator.slnx --configuration Release --no-restore` — passed; 0 warnings, 0 errors.
- `dotnet test Translator.slnx --configuration Release --no-build` — passed; 58 tests total (21 Core, 23 Infrastructure, 14 App), 0 failed, 0 skipped.
- `dotnet test tests\Translator.Infrastructure.Tests\Translator.Infrastructure.Tests.csproj --configuration Release` — passed; 23 Infrastructure tests.
- `dotnet test tests\Translator.App.Tests\Translator.App.Tests.csproj --configuration Release` — passed; 14 App tests.

## Phase 07 manual checks and review
The Release WinForms app was launched locally. Clicking Translate with empty input displayed the validation message; this input was rejected before the translation service call. No live provider check was conducted for Phase 07. Remaining manual checks include live UI translation, offline behavior, responsiveness/cancellation, history restart and corrupt-file recovery, actual speech playback, and screenshots. A focused source review found no production logging of translation text, request URIs, or credentials; it does not replace end-to-end acceptance or a formal security audit. PR #8 is open against `main`; CI status was not checked.
