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
| Local history corrupted | JSON parsing | Inform user, don't silently erase data | Allow recovery/export if possible |
| Missing local TTS voice | Windows speech API | Voice unavailable | Install/select voice or skip TTS |

## Rules
- Do not crash the entire app for recoverable input/API errors.
- No raw stack trace or API key visible to user.
- Preserve source input after failure.
- Avoid printing translated or source text into diagnostic logs.
- Use cancellation tokens and `try/finally` for UI state reset.
- Do not use fabricated fallback translation.
- Automated error tests should use deterministic fake HTTP responses.

## Exception mapping
Implemented in `MyMemoryTranslationService`: caller cancellation maps to `Cancelled`; a finite `HttpClient` timeout maps to `Timeout`; `HttpRequestException` and response-stream `IOException` map to `Network`; HTTP 429 maps to `RateLimited`; other unsuccessful HTTP responses and non-200 provider statuses map to `ProviderRejected`; malformed JSON and missing/blank translated text map to `InvalidResponse`. Invalid requests map to `Validation` before HTTP is sent. `MainForm` presents human-readable messages for every typed error, preserves the source text on failure, and clears stale output. Manual verification of these messages in the running UI remains pending.
