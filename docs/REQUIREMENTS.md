# Software Requirements Specification

## Source and status
Derived from the three-page **Çok Dilli Sözlük ve Çeviri Uygulaması (API)** professor handout. Requirements below distinguish **Teacher required** from **Teacher optional** and **Engineering recommendation**. Translation, UI, local history, and speech integrations are implemented on their respective phases. Phase 08 and its screenshot evidence are merged; Phase 09 is polishing the submission-facing documentation. Manual end-to-end UI acceptance remains pending, and phase-specific evidence below must not be read as complete assignment acceptance.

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
| FR-08 | Teacher optional | Display translation history | User can view explicitly saved translations | HistoryForm + `IHistoryRepository` | Repository/UI orchestration tests; manual viewing pending |
| FR-09 | Teacher optional | Save history to file | Explicit save persists; corrupt or unsupported data is not overwritten; user can delete it | Versioned JSON `JsonHistoryRepository` under LocalAppData | Round-trip, corrupt/unsupported-file, and clear tests; app restart walkthrough pending |
| FR-10 | Teacher optional | Offer predefined language list | Supported language names and codes selectable | LanguageCatalog | Unit and UI tests |
| FR-11 | Teacher optional | Read translated text aloud | Uses a compatible installed Windows voice for translated output only; reports missing/unavailable voice | `WindowsTextToSpeechService` using `System.Speech` | Fake-service UI tests; installed voice/audio playback manual check pending |
| FR-12 | Engineering | Cancel in-flight requests | Cancel ends request safely, without stale result | Form-owned CancellationTokenSource | Deterministic App test; manual UI check pending |
| FR-13 | Engineering | Validate empty/overlong input | Invalid input blocked with explanation | TranslationValidator | Unit tests |
| FR-14 | Engineering | Avoid concurrent request confusion | Repeated actions do not show an outdated result | Single active form request with cancellation and generation check | Deterministic App test; manual UI check pending |

## Non-functional requirements
- NFR-01: C#/.NET Windows Forms desktop app compatible with Windows; target .NET 10 subject to SDK/runtime verification.
- NFR-02: UI must not block on network calls; no `.Result` or `.Wait()` on UI thread.
- NFR-03: Use `System.Text.Json` and typed provider DTOs; validate provider payload.
- NFR-04: Clear actionable errors for no internet, timeout, rate limits, rejected responses, invalid JSON and misconfiguration.
- NFR-05: Avoid storing/transmitting submitted text beyond explicit translation and optional user-controlled local history; speech remains local.
- NFR-06: Never log API credentials or submitted user text.
- NFR-07: Source, README and at least two authentic screenshots present; meaningful commit history and `.gitignore` excluding `bin/`, `obj/`, `.vs/`.
- NFR-08: Distinguish unit tests (no live service) from manually performed live API tests.
- NFR-09: Design understandable enough for a short oral explanation and modification.

## Traceability policy
Update each row with real source paths, test names, actual results and PR references. Automated tests exercise form orchestration with fakes, but do not verify a live UI session, provider availability, or audible speech.

## Acceptance walkthrough
1. Enter English text; select a supported second language; translate using live provider; verify result is displayed.
2. Use Arabic input and verify Unicode handling and readable UI.
3. Use delayed fake HTTP response; ensure window remains responsive.
4. Disconnect internet; verify clear error and program remains open.
5. Simulate HTTP failures, invalid JSON and timeout.
6. Confirm separate translation service class.
7. Optionally save, reload, view, and delete history; check recovery from a malformed history file.
8. Optionally read a translated result using a compatible installed voice and verify that no speech text is transmitted.
9. Validate README, screenshots, `.gitignore`, commit history, and Classroom submission.

## Delivery caveat
The professor's PDF leaves **Son Teslim** blank; do not invent a date.

## Acceptance and traceability
FR-01/13: blank or invalid input sends zero requests (TC-02/03). FR-02: delayed response allows repaint and displays actual output (TC-01/11); live UI check pending. FR-04/06: offline failure preserves input and resets progress (TC-04–08); manual demonstration pending. FR-05: inspect MainForm for absence of HTTP and provider JSON logic. FR-12/14: cancelled request cannot overwrite newer result (TC-09/10). FR-08/09: `JsonHistoryRepositoryTests` verifies round-trip persistence, non-overwrite of malformed/unsupported files, and explicit deletion; `MainFormTests.SuccessfulTranslationIsPersistedOnlyAfterExplicitSave` verifies there is no automatic save. Restart and UI walkthrough pending. FR-11: `MainFormTests.ReadAloudUsesOnlyTheSuccessfulTranslationAndTargetLanguage` and `MainFormTests.MissingCompatibleVoiceIsShownAsRecoverableFeedback` use a fake; actual voice playback remains unverified.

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
- PR #6 is merged into `main`. Manual UI/live-flow acceptance and screenshots remain pending. Do not treat automated App tests as provider or visual acceptance evidence.

## Phase 06 traceability
- FR-08/09: `src/Translator.Core/Models/TranslationHistoryItem.cs` and `IHistoryRepository.cs` define the contract; `src/Translator.Infrastructure/Persistence/JsonHistoryRepository.cs` stores schema-versioned JSON at the LocalAppData path composed in `src/Translator.App/Program.cs`. Save is an explicit button action only. `HistoryForm` reads saved records and offers confirmed deletion, including unreadable files.
- History tests use temporary directories and fixed data. Malformed JSON, unsupported schema versions, and interrupted writes are reported; save does not silently replace such data. Missing files are treated as empty history.
- FR-11: `src/Translator.App/Speech/WindowsTextToSpeechService.cs` uses `System.Speech` and filters installed voices by language. The form passes only the successful translated output and selected target language. Speech is local; no API/network integration is used.
- Microsoft Learn and NuGet documentation were checked 2026-12-09; `System.Speech` 11.0.1 restored and built for the Windows-targeted .NET 10 app. This Windows environment enumerated one enabled `en-US` voice and no Turkish voice; audio playback was not performed. See [DECISIONS.md](DECISIONS.md) and [TESTING.md](TESTING.md) for sources and evidence.
- Automated Phase 06 validation: Release build succeeded with 0 warnings/errors; Release tests passed 52 tests (21 Core, 22 Infrastructure, 9 App). [PR #7](https://github.com/alaamadii/YMH219-Translator/pull/7) is merged into `main`. Manual UI, history restart/corruption walkthrough, actual speech playback, and screenshots remain pending.

## Phase 07 traceability
- Error handling: `MyMemoryTranslationServiceTests.TranslateAsync_MapsResponseBodyReadFailure` verifies a response-body `IOException` becomes a typed network failure with no translation. `MainFormTests.TypedProviderErrorsShowActionableFeedback` verifies understandable status for timeout, rate limit, provider rejection, invalid response, and unexpected typed errors.
- Privacy review: production source inspection found no logging of submitted/translated text, request URIs, or credentials. This is a focused code review, not a penetration test or provider audit. Local history remains plaintext and user-controlled.
- Release checks passed: 58 tests (21 Core, 23 Infrastructure, 14 App), 0 failed/skipped; build had 0 warnings/errors.
- Manual UI evidence is limited to empty-input validation; no live provider check was used as Phase 07 validation. Offline behavior, responsive slow/cancel flows, history restart/corruption UI, and audio playback remain pending. Screenshots pending at Phase 07 close were added in Phase 08.
- [PR #8](https://github.com/alaamadii/YMH219-Translator/pull/8) is merged into `main`; its Windows `build-test` check passed.

## Phase 08 traceability
- NFR-07 screenshot evidence: two user-provided application screenshots are stored in `docs/images/` and embedded in README. They show a sample translation and the ready state; they are not treated as fresh live-provider test evidence.
- Author identity: README names Alaa Madi. The student number is omitted at the author's request; the checklist item remains incomplete if required by the course.
- One user-authorized live UI request using generic `Hello` for `en|tr` displayed a response on 2026-12-09. This single check does not verify the reverse direction or repeatability. Offline behavior, responsiveness/cancellation, history restart/corruption, and actual speech playback remain pending.
- Phase 08 local restore passed; an isolated-output Release build passed with 0 warnings/errors; Release tests passed 58 (21 Core, 23 Infrastructure, 14 App), 0 failed/skipped. The standard-output build initially encountered locked files because the app was left open; see TESTING.md.
- [PR #9](https://github.com/alaamadii/YMH219-Translator/pull/9) is merged into `main` at `5598c61`; Windows `build-test` passed in [run 48368487802](https://github.com/alaamadii/YMH219-Translator/actions/runs/48368487802).

## Phase 09 traceability
- NFR-07 documentation: README is reorganized to expose the required purpose, technologies and NuGet package, setup/run steps, features, two genuine screenshots, limitations, and author identity without requiring readers to understand internal phase bookkeeping.
- Screenshot assets retain their original image bytes and are renamed to `docs/images/01-successful-translation.png` and `docs/images/02-ready-state.png` for stable relative links.
- No functional requirement or application code changes in this phase. The student number and remaining manual acceptance items stay explicitly incomplete rather than being fabricated.
- On 2026-12-10, restore passed, Release build passed with 0 warnings/errors, and all 58 tests passed (21 Core, 23 Infrastructure, 14 App). All repository-relative Markdown links resolved, the renamed screenshot Git blob hashes matched their originals, and GitHub reported the repository as public. [PR #10](https://github.com/alaamadii/YMH219-Translator/pull/10) is open; Windows `build-test` passed for implementation commit `865d74a` in [run 48639704499](https://github.com/alaamadii/YMH219-Translator/actions/runs/48639704499).
