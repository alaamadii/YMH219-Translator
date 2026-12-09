# Testing Strategy and Evidence

> **Phase 04 status:** deterministic API-adapter tests and the full local test suite have been run as recorded below. WinForms acceptance tests remain pending.

## Layers
- Unit tests for request validation, mapping of error states, language catalog, UI-independent logic.
- HTTP contract tests using fake `HttpMessageHandler` and exact sample JSON; never require live API in CI.
- Optional file history tests using temporary directories and corrupted input.
- Manual WinForms acceptance tests on Windows, including responsive UI.
- Clearly separated live API smoke test with provider name, request, date and observed result (without sensitive user input).

## Planned test cases
| ID | Scenario | Expected outcome | Status |
|---|---|---|---|
| TC-01 | Valid provider response | Translated content shown | Adapter fixture test passed; UI display pending |
| TC-02 | Empty input | Validation error, no request | Core validation tested; adapter rejects invalid requests |
| TC-03 | Unsupported language | Validation error | Adapter rejects before HTTP |
| TC-04 | Offline/DNS failure | Helpful message; no crash | Fake handler network failure maps to `Network`; UI message pending |
| TC-05 | Timeout | Helpful timeout; retry possible | Simulated `HttpClient` timeout maps to `Timeout`; UI message pending |
| TC-06 | HTTP 429 | Quota/rate limit message | Adapter maps to `RateLimited` |
| TC-07 | HTTP 5xx | Service error message | Adapter maps unsuccessful HTTP status to `ProviderRejected` |
| TC-08 | Malformed/missing JSON | Provider response error | Adapter returns `InvalidResponse` |
| TC-09 | User cancels request | Cancelled, no stale result | Adapter cancellation test passed; stale UI response handling pending |
| TC-10 | Repeated click | No duplicate/conflicting result | Planned |
| TC-11 | Slow response | UI remains responsive | Planned |
| TC-12 | Turkish/Arabic Unicode | Input/output correctly handled | UTF-8 query encoding tested; rendered UI output pending |
| TC-13 | History persistence (optional) | After restart previous entry available | Planned |
| TC-14 | Corrupt history (optional) | Safe recovery/error | Planned |
| TC-15 | Missing TTS voice (optional) | Error, no crash | Planned |
| TC-16 | Wrong or missing API key if used | No key leaked; failure clear | Not applicable to current keyless provider |

## Commands to run after initialization
```powershell
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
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
Mandatory functional scenarios completed, actual test evidence recorded, two genuine application screenshots and a usable README. Hardware/voice and live network tests must not be falsely described as CI coverage.

## Phase 04 automated tests
`MyMemoryTranslationServiceTests` uses a fake `HttpMessageHandler` and fixed JSON fixtures. It covers encoded Unicode/query delimiters, canonical codes, invalid input without a request, HTTP/provider rejection, malformed/incomplete responses, network errors, caller cancellation, and configured timeout. No automated test contacts MyMemory.

## Manual API smoke check
On 2026-12-09, one non-sensitive `Hello` request for `en|tr` returned HTTP 200 and a non-empty `responseData.translatedText`. This was a separate live provider check, not an automated test. It does not verify other language pairs, long-term availability, quota-error behavior, or UI integration.

## Manual UI acceptance
Still pending: build and launch the integrated WinForms app, test responsiveness/cancellation/offline behavior, record OS/SDK/date and actual results, and capture genuine success/error screenshots. CI and automated tests must remain independent of provider uptime.

## Phase 02 smoke tests
Two tests per library check assembly identity and absence of forbidden assembly references (four planned executions). These are not translation tests; assembly metadata checks do not replace inspection of project references. Run dotnet restore Translator.slnx, dotnet build Translator.slnx -c Release --no-restore, dotnet test Translator.slnx -c Release --no-build. Actual counts/results pending CI; no local execution.

## Phase 03 tests
`DomainTests` contains deterministic validation, catalog, result invariant and request privacy tests; architecture tests verify assembly boundaries.

## Phase 04 command evidence
Environment: Windows x64, .NET SDK 10.0.402.

- `dotnet restore Translator.slnx` — passed; all projects up to date.
- `dotnet build Translator.slnx --configuration Release --no-restore` — passed; 0 warnings, 0 errors.
- `dotnet test Translator.slnx --configuration Release --no-build` — passed; 37 tests total (21 Core, 16 Infrastructure), 0 failed, 0 skipped.
- Targeted `dotnet test tests\Translator.Infrastructure.Tests\Translator.Infrastructure.Tests.csproj --configuration Release` — passed 16 Infrastructure tests.
- Windows .NET CI passed for implementation commit `5b9f512`: [run 48246688432](https://github.com/alaamadii/YMH219-Translator/actions/runs/48246688432).
