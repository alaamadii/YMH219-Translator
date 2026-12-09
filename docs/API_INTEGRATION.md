# Translation API Integration Plan

> **Provider is not yet validated from the running app.** MyMemory is a candidate explicitly allowed by the handout; do not assert service limits or live behavior without checking official provider documentation and testing a real request.

## Candidate endpoint
`GET https://api.mymemory.translated.net/get`

Conceptual request: `?q=Hello&langpair=en%7Ctr`; URL-encode parameters with the appropriate .NET URI/query builder. A representative response has `responseData.translatedText` and `responseStatus`, but the actual schema and error semantics must be verified before coding.

## Contract
- Input: source text, source language code, target language code, cancellation token.
- Output: result containing actual translated text, provider attribution where appropriate, and meaningful failure categories.
- Service interface should not expose raw provider JSON to the form.
- Use `HttpClient` re-use through constructor injection.
- Always `await` HTTP and reading operations, with a configured timeout and cancellation token.
- Check both HTTP status and provider-level response status. Reject malformed, empty, ambiguous, or unexpectedly structured payloads.
- Do not transform rate-limit, network, or parse errors into a plausible-looking translation.
- Do not retry repeatedly without checking provider guidance.

## Error matrix
| Condition | Expected handling |
|---|---|
| Offline/DNS failure | Friendly connection error; retain input |
| Timeout | Explain service did not respond; allow retry |
| Cancellation | Show cancelled state, avoid stale text |
| 429 / quota exceeded | Explain rate limit; no immediate retry loop |
| 5xx | Service unavailable message |
| 4xx / bad language pair | Input/provider error message |
| Invalid JSON / missing translation | Invalid provider response message |
| Identical source and target | Validation or explicitly supported behavior, document decision |
| Sensitive text | Explain that input leaves device; never log source text |

## Provider decision checklist
- Official endpoint and permitted use confirmed.
- Supported language codes confirmed with real provider docs.
- Response fields/error contracts verified.
- API usage limits and attribution requirements documented in README.
- Data processing/privacy considerations communicated.
- API key or configuration model documented if provider changes.
- Manual live translation and failure scenarios recorded in TESTING.md.

## Testing
Automated tests must use a fake `HttpMessageHandler` and fixed response fixtures; do not depend on network or provider availability. Perform a clearly marked separate live API smoke test only after implementation.

## Concrete contract
Illustrative request: GET /get?q=Hello%20world&langpair=en%7Ctr. Encode each parameter once. Synthetic fixture: `{"responseData":{"translatedText":"Merhaba dünya"},"responseStatus":200}`. Validate HTTP status, deserialize DTO, validate provider status and translated text. Distinguish cancellation from timeout. Never log request URI because it contains text.

## Verification gate
Consult https://mymemory.translated.net/doc/spec.php before implementation; record checked date, supported pairs, UTF-8 byte limit, quota, attribution, terms and privacy. Do not guess limits. Use non-sensitive input for live smoke test.

## Phase 03 integration boundary
ITranslationService returns Task<TranslationResult> and accepts CancellationToken. Phase 04 must supply verified language codes and UTF-8 byte limit, canonicalize codes before encoding, validate requests before HTTP, and map provider failures to TranslationError. No provider verification or network calls performed in Phase 03.
