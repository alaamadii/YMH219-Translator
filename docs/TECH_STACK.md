# Proposed Technology Stack

> Planning choices; no SDK or NuGet package versions have been verified or installed by this PR.

| Technology | Purpose | Rationale | Verification before use |
|---|---|---|---|
| C# | App logic | Professor requirement | Installed compiler |
| .NET 10 | Runtime/SDK | Current project convention; not imposed by handout | SDK and Windows targeting support |
| Windows Forms | Desktop UI | Professor requirement | Windows build/runtime |
| `HttpClient` | HTTP requests | Built-in and asynchronous | Real provider test |
| `System.Text.Json` | Response/history serialization | Built into .NET | Actual response DTO verification |
| MyMemory API (candidate) | External translation | Teacher-listed keyless example | Provider terms, quotas, languages, schema, privacy and live availability |
| xUnit (proposed) | Unit/integration tests | Deterministic automated checks | NuGet compatibility |
| GitHub Actions (proposed) | Windows CI | Reproducible builds/tests | Available runner and permissions |
| `System.Speech` (optional) | Local TTS | Possible Windows speech voice support | Voice availability and compatibility |

## Alternatives
- LibreTranslate or another authorized provider if MyMemory's terms, rate limits or schema make it unsuitable.
- XML not necessary; JSON response parsing is explicitly taught.
- Database not necessary for minimum scope; optional history can use LocalAppData JSON.
- Full dependency injection frameworks and application servers are unnecessary for the assignment.

## Implementation check
Document verified versions in this file when STEP 02 begins. Pin packages only after compatibility checks, and record changes in DECISIONS.md.

## Dependency policy
Use built-in HTTP and JSON libraries. Pin test packages after successful restore. Record actual SDK version and compatible global.json roll-forward policy. Keep optional System.Speech Windows-specific. References: https://learn.microsoft.com/dotnet/desktop/winforms/ and https://learn.microsoft.com/dotnet/fundamentals/networking/http/httpclient-guidelines . Compatibility remains unverified.

## Phase 02 configuration
SDK baseline 10.0.100 with latestFeature roll-forward; Windows CI installs 10.0.x. Configured packages: Microsoft.NET.Test.Sdk 17.14.1, xunit 2.9.3, xunit.runner.visualstudio 3.1.4. Actions checkout/setup-dotnet/upload-artifact v4. These are selected versions, not locally verified. Local environment lacks dotnet; restore compatibility pending Windows CI.
