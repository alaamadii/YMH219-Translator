# Troubleshooting Guide

> Translation diagnostics, local history recovery feedback, and local speech-unavailable feedback are implemented. Manual UI/history/speech acceptance remains pending.

| Problem | Likely cause | Suggested diagnostic |
|---|---|---|
| App fails to launch | Windows runtime missing / wrong architecture | Check `dotnet --info` and target framework |
| Build errors | SDK missing or incompatible NuGet packages | Inspect actual build output, restore packages |
| No translation received | Offline network, provider outage, invalid input | Test network and review sanitized status |
| Request takes too long | Provider slow or blocked | Confirm configured timeout and cancellation |
| HTTP 429 | Provider rate limit | Wait; inspect official quota guidance |
| Input rejected before request | More than 500 UTF-8 bytes, unsupported configured code, identical languages, or multiple paragraphs | Shorten to one paragraph and select a configured code |
| Daily quota reached | MyMemory anonymous daily usage limit | Wait for provider quota reset; no automatic retry is performed |
| Provider response invalid | JSON schema changed, non-JSON response | Inspect sanitized sample response, update DTO tests |
| Wrong characters | Unicode/display controls | Verify UTF-8 response and font |
| Languages missing | Provider doesn't support requested code | Check official language support |
| History won't load | Malformed/unsupported JSON or interrupted `.tmp` write | History is not silently replaced; use the confirmed **Clear history** action only if deletion is intended |
| Cannot save history | Profile permissions, disk issue, or unreadable history file | Review the status message; clear invalid history explicitly if desired |
| TTS unavailable/silent | No compatible voice, speech engine, or audio output | Check installed Windows voices and output device; actual playback may require manual verification |

## Report an issue
Record Windows and .NET versions, reproducible steps, sanitized errors, expected/actual results and the PR/commit. Never share API keys or private translation text.

## Diagnostic sequence
1. Check Windows and dotnet --info.
2. Restore/build and capture first actionable error.
3. Check network/provider using non-sensitive input.
4. Inspect sanitized response status/schema, not full URI.
5. Reproduce UI issues using delayed fake service.
6. Do not copy or share history files or temporary write files; they may contain translation text. Clear unreadable data only with the user's explicit confirmation.

## Phase 02 setup checks
The current environment has .NET SDK 10.0.402. If another machine lacks the SDK, install a compatible stable .NET 10 SDK and check `dotnet --list-sdks` and `global.json` roll-forward. For Windows targeting errors inspect `EnableWindowsTargeting`; GUI execution requires Windows. For NuGet or test discovery failures inspect restore output and test SDK packages.

## Provider privacy and limits
MyMemory's terms describe long-term storage of submitted segments. Do not use real confidential text to diagnose the service. Its usage page reports 5,000 characters/day for anonymous use; provider limits may change. See [API_INTEGRATION.md](API_INTEGRATION.md) for checked official references.
