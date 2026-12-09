# Software Requirements Specification

## Source and status
Derived from the three-page **Çok Dilli Sözlük ve Çeviri Uygulaması (API)** professor handout. Requirements below distinguish **Teacher required** from **Teacher optional** and **Engineering recommendation**. Core, API, and WinForms workflow implementations are present; manual end-to-end UI acceptance is still pending. Phase-specific evidence below must not be read as complete assignment acceptance.

## Functional requirements

| ID | Priority | Requirement | Acceptance criteria | Planned implementation | Verification |
|---|---|---|---|---|---|
| FR-01 | Teacher required | Select source and target languages and enter text | WinForms provides controls and validates submitted request | MainForm + TranslationValidator | UI walkthrough, unit test |
| FR-02 | Teacher required | Translate by asynchronous API request | Real response displayed; UI remains responsive while awaiting | ITranslationService + API client | Manual slow-response check, mocked client test |
| FR-03 | Teacher required | Choose free/keyless or keyed translation API; document choice | README names provider, configuration, limitations | MyMemory; terms and usage limits documented | README and API_INTEGRATION.md |
| FR-04 | Teacher required | Handle network or service failures without application exit | Offline, timeout, service errors show understandable messages; app remains open | Error mapping + UI feedback | Failure simulations |
| FR-05 | Teacher required | Encapsulate translation in independent service class | Form does not perform HTTP and JSON parsing directly | `Translator.Infrastructure.Translation.MyMemoryTranslationService` | Infrastructure tests; App composes the service |
| FR-06 | Teacher scope note | Demonstrate offline error state | Offline attempt produces message and no crash | Translator error states | Manual test and screenshot |
| FR-07 | Teacher scope note | Protect any API key | No key in source control; config ignored or securely supplied | Configuration policy | Secret review |
| FR-08 | Teacher optional | Display translation history | User can view previous successful translations | HistoryForm + model | UI and tests |
| FR-09 | Teacher optional | Save history to file | History remains after restart, and corrupted file handled | JsonHistoryRepository | Persistence test |
| FR-10 | Teacher optional | Offer predefined language list | Supported language names and codes selectable | LanguageCatalog | Unit and UI tests |
| FR-11 | Teacher optional | Read translated text aloud | Audible output when compatible local voice available; error otherwise | Windows TTS adapter | Manual hardware/voice test |
| FR-12 | Engineering | Cancel in-flight requests | Cancel ends request safely, without stale result | Form-owned CancellationTokenSource | Deterministic App test; manual UI check pending |
| FR-13 | Engineering | Validate empty/overlong input | Invalid input blocked with explanation | TranslationValidator | Unit tests |
| FR-14 | Engineering | Avoid concurrent request confusion | Repeated actions do not show an outdated result | Single active form request with cancellation and generation check | Deterministic App test; manual UI check pending |

## Non-functional requirements
- NFR-01: C#/.NET Windows Forms desktop app compatible with Windows; target .NET 10 subject to SDK/runtime verification.
- NFR-02: UI must not block on network calls; no `.Result` or `.Wait()` on UI thread.
- NFR-03: Use `System.Text.Json` and typed provider DTOs; validate provider payload.
- NFR-04: Clear actionable errors for no internet, timeout, rate limits, rejected responses, invalid JSON and misconfiguration.
- NFR-05: Avoid storing/transmitting submitted text beyond explicit translation and optional user-controlled local history.
- NFR-06: Never log API credentials or submitted user text.
- NFR-07: Source, README and at least two authentic screenshots present; meaningful commit history and `.gitignore` excluding `bin/`, `obj/`, `.vs/`.
- NFR-08: Distinguish unit tests (no live service) from manually performed live API tests.
- NFR-09: Design understandable enough for a short oral explanation and modification.

## Traceability policy
Update each row with real source paths, test names, actual results and PR references. Phase 05 automated tests exercise form orchestration with a fake service, but do not verify a live UI session or provider availability.

## Acceptance walkthrough
1. Enter English text; select a supported second language; translate using live provider; verify result is displayed.
2. Use Arabic input and verify Unicode handling and readable UI.
3. Use delayed fake HTTP response; ensure window remains responsive.
4. Disconnect internet; verify clear error and program remains open.
5. Simulate HTTP failures, invalid JSON and timeout.
6. Confirm separate translation service class.
7. Validate README, screenshots, `.gitignore`, commit history, and Classroom submission.

## Delivery caveat
The professor's PDF leaves **Son Teslim** blank; do not invent a date.

## Acceptance and traceability
FR-01/13: blank or invalid input sends zero requests (TC-02/03). FR-02: delayed response allows repaint and displays actual output (TC-01/11). FR-04/06: offline failure preserves input and resets progress (TC-04–08). FR-05: inspect MainForm for absence of HTTP and JSON logic. FR-12/14: cancelled request cannot overwrite newer result (TC-09/10). FR-08/09: enabled history survives restart and deletion persists (TC-13/14). FR-11: missing voice is recoverable (TC-15). Record source path, test ID, actual result and commit for each requirement.

## Phase 02 traceability
Solution, project boundaries, startup shell and CI configuration were added and merged in PR #3. The current Phase 04 full-suite results are recorded in [TESTING.md](TESTING.md).

## Phase 03 traceability
PR #4 merged Core models, `ITranslationService`, typed errors, configurable `LanguageCatalog`, and UTF-8 validation. `DomainTests` covers blank text, unsupported/equal languages, Unicode, byte boundaries, result invariants and request privacy.

## Phase 04 traceability
- FR-03: MyMemory endpoint, usage limits, terms, and privacy caveats recorded in [API_INTEGRATION.md](API_INTEGRATION.md) and README. Official documentation did not provide an exhaustive supported-language list or full response schema.
- FR-05: `src/Translator.Infrastructure/Translation/MyMemoryTranslationService.cs` implements the service boundary; provider JSON DTOs remain in Infrastructure.
- FR-02: asynchronous HTTP parsing was implemented/tested in Phase 04; Phase 05 now connects it to WinForms. Manual live translation through the UI remains pending.
- FR-04/07: typed network, timeout, cancellation, rate-limit, provider, and invalid-response results are implemented; user-facing messages and key management remain outside this phase. The chosen provider currently requires no key.
- Automated infrastructure tests use a fake handler; a separate manual `Hello` / `en|tr` smoke request was made on 2026-12-09. It does not validate any other language pair.
- Phase 04 implementation is merged in [PR #5](https://github.com/alaamadii/YMH219-Translator/pull/5).

## Phase 05 traceability
- FR-01/10/13: `MainForm` exposes English and Turkish selectors, accepts Unicode text, updates a UTF-8 byte count, and uses `TranslationValidator` before calling the service. Only the `en|tr` direction has a recorded live check.
- FR-02/05: `Program` creates one finite-timeout `HttpClient`, `LanguageCatalog`, and `MyMemoryTranslationService`; `MainForm` calls the `ITranslationService` asynchronously. No HTTP or JSON parsing is in the Form.
- FR-04/06: `MainForm` maps typed failures to user-facing status messages and preserves input on failure. Automated App test `NetworkFailurePreservesInputAndShowsActionableFeedback` uses a fixed service result; no manual offline UI demonstration has yet been performed.
- FR-12/14: `MainForm` cancels a request when inputs change and ignores stale completions. `EditedRequestCannotBeOverwrittenByAnOlderResponse` verifies this with a deterministic fake.
- Privacy: a visible notice says translation text is sent to MyMemory and may be retained. No request is sent while typing; only the Translate action invokes the service.
- Phase 05 remains pending manual UI/live-flow acceptance and screenshots. Do not treat automated App tests as provider or visual acceptance evidence.
