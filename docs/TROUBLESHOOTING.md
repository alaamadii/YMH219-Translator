# Troubleshooting Guide

> Proposed cases; verified resolutions and exact commands will be added as issues are encountered.

| Problem | Likely cause | Suggested diagnostic |
|---|---|---|
| App fails to launch | Windows runtime missing / wrong architecture | Check `dotnet --info` and target framework |
| Build errors | SDK missing or incompatible NuGet packages | Inspect actual build output, restore packages |
| No translation received | Offline network, provider outage, invalid input | Test network and review sanitized status |
| Request takes too long | Provider slow or blocked | Confirm configured timeout and cancellation |
| HTTP 429 | Provider rate limit | Wait; inspect official quota guidance |
| Provider response invalid | JSON schema changed, non-JSON response | Inspect sanitized sample response, update DTO tests |
| Wrong characters | Unicode/display controls | Verify UTF-8 response and font |
| Languages missing | Provider doesn't support requested code | Check official language support |
| History won't load | Missing/corrupt local JSON | Back up file safely; handle error rather than overwrite |
| TTS silent | No voice installed for selected language | Check Windows voices; feature is optional |

## Report an issue
Record Windows and .NET versions, reproducible steps, sanitized errors, expected/actual results and the PR/commit. Never share API keys or private translation text.

## Diagnostic sequence
1. Check Windows and dotnet --info.
2. Restore/build and capture first actionable error.
3. Check network/provider using non-sensitive input.
4. Inspect sanitized response status/schema, not full URI.
5. Reproduce UI issues using delayed fake service.
6. Preserve corrupted history before recovery. These are planned procedures, not verified fixes.

## Phase 02 setup checks
If dotnet is missing, install stable .NET 10 SDK. Check dotnet --list-sdks and global.json roll-forward. For Windows targeting errors inspect EnableWindowsTargeting; GUI execution requires Windows. For NuGet or test discovery failures inspect restore output and test SDK packages. Inspect Windows CI logs before claiming success.
