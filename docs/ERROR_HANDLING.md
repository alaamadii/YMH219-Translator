# Error Handling and Feedback Contract

| Scenario | Detection | UI behavior | Recovery |
|---|---|---|---|
| Empty/whitespace text | `TranslationValidator` | “Enter text to translate.”; no request sent | Edit source text |
| Unsupported language code | Validator/provider | Explain unsupported selection | Choose valid languages |
| Offline/DNS/network error | `HttpRequestException` and connection context | Clear no-connection/service error | Restore network and retry |
| Timeout | Timeout/cancellation distinction | Timeout notification | Retry later |
| User cancel | User cancellation token | Cancelled status | Try again |
| HTTP 429 | HTTP response | Rate limit message | Wait per provider guidance |
| HTTP 4xx | HTTP response | Invalid request/service message | Review language/text/config |
| HTTP 5xx | HTTP response | Service temporarily unavailable | Retry later |
| Empty/invalid JSON | Parsing and DTO validation | Invalid provider response | Retry/contact provider |
| Missing required credentials | Config validation | Configuration incomplete | Configure safely |
| Local history missing | Repository file check | Empty history is normal | Continue |
| Local history malformed/unsupported | JSON and schema validation | Report that data was not modified; do not silently overwrite | User may explicitly clear it in History |
| Interrupted history write | Temporary-file check | Report interrupted write; block load/save | User may explicitly clear the history and temporary file |
| Local history I/O/access failure | File operation | Show recoverable local-storage feedback | Check profile permissions/disk availability |
| Missing compatible local TTS voice | Installed-voice enumeration | Report no voice for the selected target language | Install a compatible local voice or skip TTS |
| Local speech unavailable | Speech API/platform failure | Show a recoverable status; no translation is fabricated | Retry later or skip TTS |

## Rules
- Do not crash the entire app for recoverable input/API errors.
- No raw stack trace or API key visible to user.
- Preserve source input after failure.
- Avoid printing translated or source text into diagnostic logs.
- Use cancellation tokens and `try/finally` for UI state reset.
- Do not use fabricated fallback translation.
- Automated error tests should use deterministic fake HTTP responses.
- Local history errors must not include submitted text in diagnostics or replace unreadable data without an explicit user delete action.
- Speech errors must not trigger a network fallback or transmit translated text.

## Exception mapping
Implemented in `MyMemoryTranslationService`: caller cancellation maps to `Cancelled`; a finite `HttpClient` timeout maps to `Timeout`; `HttpRequestException` and response-stream `IOException` map to `Network`; HTTP 429 maps to `RateLimited`; other unsuccessful HTTP responses and non-200 provider statuses map to `ProviderRejected`; malformed JSON and missing/blank translated text map to `InvalidResponse`. Invalid requests map to `Validation` before HTTP is sent. `MainForm` presents human-readable messages for every typed error, preserves the source text on failure, and clears stale output. Manual verification of these messages in the running UI remains pending.

`JsonHistoryRepository` treats a missing file as empty history. It raises `InvalidDataException` for malformed JSON, invalid entries, unsupported schema versions, duplicate IDs, or a leftover interrupted-write file; save does not replace these files. The History window reports the problem and offers explicit, confirmed deletion. File access failures are reported without displaying path contents or translation text. `WindowsTextToSpeechService` reports an unavailable engine or no enabled installed voice matching the target language; the MainForm displays recoverable status feedback. Fake-service tests cover UI behavior, while actual audio playback remains unverified.
