# Proposed Technology Stack

> Phase 06 status: the provider contract remains partially verified as documented in [API_INTEGRATION.md](API_INTEGRATION.md). Local JSON history and the Windows speech package are implemented; manual feature acceptance remains pending.

| Technology | Purpose | Rationale | Verification before use |
|---|---|---|---|
| C# | App logic | Professor requirement | Installed compiler |
| .NET 10 | Runtime/SDK | Current project convention; not imposed by handout | Verified locally with SDK 10.0.402 |
| Windows Forms | Desktop UI | Professor requirement | Windows build/runtime |
| `HttpClient` | HTTP requests | Built-in and asynchronous | Real provider test |
| `System.Text.Json` | Response/history serialization | Built into .NET | Actual response DTO verification |
| MyMemory API | External translation | Teacher-listed keyless service | Endpoint, byte limit, usage terms and one `en|tr` response checked; see API_INTEGRATION.md |
| xUnit | Unit/integration tests | Deterministic automated checks | Infrastructure tests run locally; full-suite results are recorded in TESTING.md |
| GitHub Actions | Windows CI | Reproducible builds/tests | Existing workflow; provider is not called by tests |
| `System.Speech` 11.0.1 | Local TTS | Windows-only installed-voice synthesis; avoids transmitting speech text | Microsoft Learn/NuGet docs checked 2026-12-09; restore and Release build passed; device playback not tested |

## Alternatives
- LibreTranslate or another authorized provider if MyMemory's terms, rate limits or schema make it unsuitable.
- XML not necessary; JSON response parsing is explicitly taught.
- Database not necessary for minimum scope; optional history uses versioned LocalAppData JSON.
- Full dependency injection frameworks and application servers are unnecessary for the assignment.

## Implementation check
Project target frameworks and package versions are declared in the solution and project files. Restore/build/test results must be recorded from actual command runs.

## Dependency policy
Use built-in HTTP and JSON libraries. Keep `System.Speech` Windows-specific in Translator.App. Microsoft Learn and NuGet source links are recorded in [DECISIONS.md](DECISIONS.md). References: https://learn.microsoft.com/dotnet/desktop/winforms/ and https://learn.microsoft.com/dotnet/fundamentals/networking/http/httpclient-guidelines .

## Phase 02 configuration
SDK baseline 10.0.100 with latestFeature roll-forward; Windows CI installs 10.0.x. Configured test packages: Microsoft.NET.Test.Sdk 17.14.1, xunit 2.9.3, and xunit.runner.visualstudio 3.1.4. These restored successfully in the local environment during Phase 04.
