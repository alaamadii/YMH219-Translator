# Development Roadmap

> Current status: Phases 01–08 are merged and their Windows CI checks passed. Phase 09 is polishing the submission-facing README and evidence; full manual acceptance remains pending.

| Step | Planned branch | Deliverables | Status |
|---|---|---|---|
| 01 — Planning & Documentation | `docs/project-planning` | Detailed Markdown plans, traceability, architecture | Completed (PR #1 merged) |
| 02 — Initialization | `chore/initialize-project` | Solution, projects, Git conventions, CI/test scaffold | Merged (PR #3) |
| 03 — Core | `feat/core-domain` | Models, interfaces, input validator, language catalog | Merged (PR #4) |
| 04 — API | `feat/translation-api` | Real async HTTP provider integration and fake HTTP tests | Merged (PR #5; `857ef72`) |
| 05 — UI | `feat/translator-ui` | WinForms inputs, output, responsiveness, failures | Merged (PR #6); manual UI acceptance pending |
| 06 — Optional enhancements | `feat/history-and-enhancements` | Explicit local JSON history, Windows TTS where supported | Merged (PR #7); manual UI/voice acceptance pending |
| 07 — Quality | `fix/quality-and-testing` | Error tests, security review, manual tests | Merged (PR #8); Windows CI passed; full manual acceptance pending |
| 08 — Submission | `docs/final-submission` | Genuine screenshots, README, evidence and checklist | Merged (PR #9); Windows CI passed; manual acceptance gaps remain |
| 09 — Documentation polish | `docs/readme-polish` | Submission-facing README, stable screenshot paths, evidence reconciliation | PR #10 open; local validation and Windows CI passed; no application code changes |

## Dependencies
- STEP 02 requires STEP 01 review and verified SDK.
- STEP 04 requires documented provider contract and terms; exhaustive provider language coverage remains unverified, so only verified codes may be exposed by the UI.
- STEP 05 requires API/Core integration.
- Phase 05 exposes the configured English/Turkish codes. Only the English-to-Turkish (`en|tr`) pair has a recorded live smoke check; reverse direction is not claimed as manually verified.
- Optional history/TTS must not delay mandatory assignment functionality.
- Submission only after actual test execution and real screenshots.

## Workflow
One feature branch/PR at a time, no direct writes to main after initialization, and no merging without explicit user approval. Update DEVELOPMENT.md, DECISIONS.md, REQUIREMENTS.md and TESTING.md on each phase.

## Phase exit gates
02: Windows build and starter tests, CI configured. 03: models/validation tested. 04: endpoint, limits and terms checked; one live pair smoke-tested; deterministic adapter failures tested. Full provider schema and language coverage remain unverified. 05: responsive UI and offline demonstration. 06: history repository and UI orchestration tests pass; confirm actual app restart, corrupt-file recovery, and available local voice behavior manually. 07: actual acceptance evidence. 08: screenshots, author details and README reviewed. Documentation alone cannot complete implementation gates.

## Phase 02 status
Initialization is merged in PR #3. The Phase 04 full restore/build/test results are recorded in [TESTING.md](TESTING.md).

## Phase 03 status
Core implementation is merged in PR #4. Phase 04 verified the documented 500-byte input limit and manually checked only the `en|tr` pair. An exhaustive provider language list remains unavailable in the reviewed official documentation.

## Phase 04 status
The Infrastructure adapter validates input and configured language codes, performs asynchronous HTTP requests, parses the observed response fields, and maps expected provider failures. Automated tests are deterministic. PR #5 is merged; its Windows CI passed. The adapter is wired into the Phase 05 WinForms workflow.

## Phase 05 status
The WinForms form provides English/Turkish selectors, text input and output, UTF-8 byte feedback, validation and typed error messages, cancellation, input/close cancellation, stale-response protection, and an external-service privacy notice. A finite-timeout `HttpClient` and `MyMemoryTranslationService` are composed in `Program`. Deterministic App tests cover typing/empty input, network failure, cancellation on input edit/close, and stale-result rejection. PR #6 is merged; manual UI acceptance, live translation through the UI, offline demonstration, and screenshots remain pending.

## Phase 06 status
`feat/history-and-enhancements` adds explicit-only history saves, a LocalAppData versioned JSON repository, history viewing and confirmed deletion, and local Windows speech through the verified `System.Speech` package. Save refuses to overwrite malformed, unsupported, or interrupted history data; clear history is the explicit delete/recovery path. Speech selects an installed voice with the same language code family as the translation target and reports missing/unavailable voices. Deterministic tests use temporary directories and fake services; they do not depend on network, audio hardware, or installed voices. `dotnet restore Translator.slnx` passed, Release build passed with 0 warnings/errors, and Release tests passed 52 tests (21 Core, 22 Infrastructure, 9 App). This environment lists an enabled `en-US` voice and no Turkish voice; audio playback and app-level voice behavior have not been manually tested. [PR #7](https://github.com/alaamadii/YMH219-Translator/pull/7) is merged into `main`; manual UI/history/speech acceptance and screenshots remain outstanding.

## Phase 07 status
The `fix/quality-and-testing` branch adds deterministic coverage for response-body I/O failures mapping to `Network` and for UI feedback for timeout, rate limit, provider rejection, invalid response, and unexpected typed errors. A code review checked production projects for logging of submitted/translated text, request URIs, and credentials; no such logging or credentials were found. Release validation passed with 58 tests (21 Core, 23 Infrastructure, 14 App), 0 failed or skipped, and a build with 0 warnings/errors. A local UI check confirmed empty-input validation without sending a request. [PR #8](https://github.com/alaamadii/YMH219-Translator/pull/8) is merged into `main`; its Windows `build-test` check passed. Live provider, full translation workflow, offline demonstration, history restart/corruption walkthrough, and speech playback remain pending. Screenshots are now present; see [TESTING.md](TESTING.md).

## Phase 08 status
The `docs/final-submission` branch was based on `origin/main` at `1085999`, including merged PR #8. Two user-provided application screenshots in `docs/images/` are linked in README. One user-authorized live UI request using generic `Hello` for `en|tr` displayed a response on 2026-12-09; this does not verify other pairs or repeatability. The author requested that the student number be omitted, so the corresponding checklist item remains unchecked. Offline demonstration, responsiveness/cancellation, history restart/corruption walkthrough, speech playback, and other acceptance checks remain pending. [PR #9](https://github.com/alaamadii/YMH219-Translator/pull/9) is merged into `main` at `5598c61`; its Windows `build-test` check passed in [run 48368487802](https://github.com/alaamadii/YMH219-Translator/actions/runs/48368487802).

## Phase 09 status
The `docs/readme-polish` branch starts from merged Phase 08. It makes README easier to evaluate and use, gives the two screenshots stable ASCII filenames, and reconciles documentation with the actual PR #9 merge/CI result. Application code is unchanged. On 2026-12-10, restore passed, Release build passed with 0 warnings/errors, and all 58 deterministic tests passed; all relative Markdown links resolved and the renamed images retained their original Git blob hashes. [PR #10](https://github.com/alaamadii/YMH219-Translator/pull/10) is open and Windows `build-test` passed for implementation commit `865d74a` in [run 48639704499](https://github.com/alaamadii/YMH219-Translator/actions/runs/48639704499).
