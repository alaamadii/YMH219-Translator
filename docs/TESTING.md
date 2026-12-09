# Testing Strategy and Evidence

> **Status: planning only. No tests have been run.** Real results are added on implementation PRs.

## Layers
- Unit tests for request validation, mapping of error states, language catalog, UI-independent logic.
- HTTP contract tests using fake `HttpMessageHandler` and exact sample JSON; never require live API in CI.
- Optional file history tests using temporary directories and corrupted input.
- Manual WinForms acceptance tests on Windows, including responsive UI.
- Clearly separated live API smoke test with provider name, request, date and observed result (without sensitive user input).

## Planned test cases
| ID | Scenario | Expected outcome | Status |
|---|---|---|---|
| TC-01 | Valid provider response | Translated content shown | Planned |
| TC-02 | Empty input | Validation error, no request | Planned |
| TC-03 | Unsupported language | Validation error | Planned |
| TC-04 | Offline/DNS failure | Helpful message; no crash | Planned |
| TC-05 | Timeout | Helpful timeout; retry possible | Planned |
| TC-06 | HTTP 429 | Quota/rate limit message | Planned |
| TC-07 | HTTP 5xx | Service error message | Planned |
| TC-08 | Malformed/missing JSON | Provider response error | Planned |
| TC-09 | User cancels request | Cancelled, no stale result | Planned |
| TC-10 | Repeated click | No duplicate/conflicting result | Planned |
| TC-11 | Slow response | UI remains responsive | Planned |
| TC-12 | Turkish/Arabic Unicode | Input/output correctly handled | Planned |
| TC-13 | History persistence (optional) | After restart previous entry available | Planned |
| TC-14 | Corrupt history (optional) | Safe recovery/error | Planned |
| TC-15 | Missing TTS voice (optional) | Error, no crash | Planned |
| TC-16 | Wrong or missing API key if used | No key leaked; failure clear | Planned |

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

## Test implementation protocol
Use xUnit Arrange/Act/Assert. Fake HttpMessageHandler records URI and returns fixed fixtures; cancellation-aware delayed handler tests cancellation. Assert zero requests for invalid input, Unicode query encoding and typed errors for 429/500/malformed JSON.

## Manual acceptance
On Windows build Release, launch, translate non-sensitive text, resize during delayed response, cancel, retry, disconnect network and retry. Record OS, SDK, date, expected and actual behavior. Capture genuine success and offline screenshots. Reconnect afterward. CI uses Windows runner and no live API dependency. No tests executed yet.

## Phase 02 smoke tests
Two tests per library check assembly identity and absence of forbidden assembly references (four planned executions). These are not translation tests; assembly metadata checks do not replace inspection of project references. Run dotnet restore Translator.slnx, dotnet build Translator.slnx -c Release --no-restore, dotnet test Translator.slnx -c Release --no-build. Actual counts/results pending CI; no local execution.

## Phase 03 tests
DomainTests adds 19 deterministic test cases (including theory rows) for validation, catalog, result invariants and request privacy. Existing four architecture cases remain. Expected total 23; actual discovery and execution pending CI. Phase 02 PR CI succeeded: https://github.com/alaamadii/YMH219-Translator/actions/runs/48240308133. No live API or local dotnet execution.
