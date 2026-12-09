# MyMemory API Integration

## Verification record

Provider documentation and terms were checked on **2026-12-09**:

- [API specifications](https://mymemory.translated.net/doc/spec.php)
- [Usage limits](https://mymemory.translated.net/doc/usagelimits.php)
- [Terms and conditions / privacy policy](https://mymemory.translated.net/terms-and-conditions)

The official specification documents `GET https://api.mymemory.translated.net/get`, UTF-8 `q` text up to **500 bytes**, and `langpair` values using ISO names or RFC 3066. The official usage page reports 5,000 characters/day for anonymous use and 50,000 characters/day when a valid contact email is supplied. This application does not send an email or API key. These provider limits and terms can change.

No explicit attribution requirement was found in the three reviewed official pages. This is not proof that no additional attribution terms exist elsewhere.

The terms state that submitted segments are collected and stored long-term and may be processed with external partners to improve services. Treat text sent to MyMemory as potentially retained; users must not submit confidential or sensitive content. The terms permit automated API use subject to restrictions, including not sending multiple paragraphs in one request. The service rejects input containing blank-line paragraph separators.

## Contract and verification boundary

The API specification does **not** document a complete response schema or an exhaustive supported-language list. A separate live smoke check on 2026-12-09 sent only the non-sensitive text `Hello` for `en|tr`; it returned HTTP 200, numeric `responseStatus: 200`, and `responseData.translatedText: "Selam."`. This verified that one pair and the minimal fields consumed by this adapter worked at that time. It does not establish broader language support, provider availability, or response stability.

The adapter accepts a configured `LanguageCatalog`, validates requests against it and uses each catalog entry's canonical code. The WinForms composition currently configures only English (`en`) and Turkish (`tr`). The `en|tr` direction alone has been manually verified; reverse direction and other language pairs are not claimed as manually verified. The catalog is a conservative application allow-list, not a claim that the provider supports no other languages.

## Implementation

- `MyMemoryTranslationService` is in `Translator.Infrastructure` and implements Core's `ITranslationService`.
- It reuses an injected `HttpClient`; the composition root must configure a finite timeout.
- It validates text, supported codes, identical languages, the verified 500-byte UTF-8 limit, and the single-paragraph restriction before making a request.
- It encodes `q` and `langpair` once as URI query values and sends no credentials or user data beyond the explicit translation request.
- It parses only the observed `responseStatus` and `responseData.translatedText` fields. Missing, malformed, empty, or non-200 provider responses are not treated as translations. Unrecognized provider fields are ignored.
- The adapter does not log request URIs, source text, translated text, or response bodies.
- `Program` creates one reusable 30-second-timeout `HttpClient` for the application lifetime and injects the adapter into `MainForm`.
- `MainForm` calls the service only in response to an explicit Translate action; language/text edits do not send requests.

## Error mapping

| Condition | `TranslationError` |
|---|---|
| Invalid text, language, size, or paragraph count | `Validation` |
| Caller cancellation | `Cancelled` |
| Finite `HttpClient` timeout | `Timeout` |
| Network or response-stream I/O failure | `Network` |
| HTTP 429 | `RateLimited` |
| Other non-success HTTP status or non-200 provider status | `ProviderRejected` |
| Invalid JSON, absent status/text, or blank translated text | `InvalidResponse` |

No retry is performed. A provider quota response other than HTTP 429 is not classified based on undocumented fields; its details remain unverified.

## Tests

Automated tests use a fake `HttpMessageHandler` and fixed JSON fixtures. They cover query encoding, canonical language codes, validation before network access, HTTP/provider errors, malformed or incomplete JSON, network failure, cancellation, and timeout. They do not call MyMemory. The one live smoke check above is recorded separately from automated test results.
