# Development Journal

## 2026-12-08 — STEP 01: Project Planning
- **Branch:** `docs/project-planning`
- **Purpose:** establish complete, actionable design documentation before building an application.
- **Work:** requirements matrix, architecture diagrams, proposed technology/API/UI/data contracts, quality/privacy plans, road map and submission guidance.
- **Implementation status:** no C# application, API client, tests, or native UI created by STEP 01.
- **Validation:** documentation consistency can be reviewed; no `dotnet build` or `dotnet test` available/applicable until STEP 02 scaffolds a solution.
- **Risks:** provider capabilities/terms still to verify; no deadline specified by assignment; student number must be supplied before submission.
- **Next:** STEP 02 project initialization on a separate branch after STEP 01 review.
- **PR:** link to be entered after the planning PR is opened.

## Future entry template
### YYYY-MM-DD — STEP NN: Title
- Branch / PR:
- Scope:
- Files:
- Commands actually run:
- Build result:
- Test result:
- Issues and fixes:
- Decision records:
- Known limitations:
- Next:

## 2026-12-09 — Planning refinement
PR #1 merged. Follow-up expands technical contracts, acceptance rules, UI events, provider verification, tests and submission gates. No code or tests introduced. Provider verification and Windows build remain pending.

## Phase 02 — Initialization
Branch `chore/initialize-project`; PR #3 merged. Added five projects, SLNX, shared settings, SDK selection, minimal WinForms shell, four architecture smoke tests and Windows CI. At the time, the local environment lacked the .NET SDK; .NET SDK 10.0.402 is available and verified during Phase 04.

## Phase 03 — Core domain
PR #4 merged. Added immutable request/language models, typed result/error, async service interface, injected language catalog and UTF-8 validator, plus deterministic domain tests. No HTTP adapter, UI integration or history was included in that phase.

## 2026-12-09 — Phase 04: Translation API integration
- **Branch:** `feat/translation-api`
- **Scope:** MyMemory adapter in Infrastructure, provider DTOs, deterministic HTTP-handler tests, and directly related documentation.
- **Provider verification:** Official API specification, usage limits and terms/privacy pages checked on 2026-12-09. One separate live request used only `Hello` with `en|tr`; HTTP 200 returned a non-empty translation. Only this pair and the observed response fields are verified. The terms describe long-term storage of submitted segments; see API_INTEGRATION.md and SECURITY_PRIVACY.md.
- **Validation:** `dotnet restore Translator.slnx` passed; `dotnet build Translator.slnx --configuration Release --no-restore` passed with 0 warnings/errors; `dotnet test Translator.slnx --configuration Release --no-build` passed 37 tests (21 Core, 16 Infrastructure). The targeted Infrastructure test command passed 16 tests. See TESTING.md.
- **Privacy:** No credentials, source text, translated text, request URI or response body are logged. Automated tests do not contact MyMemory.
- **Commit:** `5b9f512`
- **PR:** [#5](https://github.com/alaamadii/YMH219-Translator/pull/5) — merged into `main` (`857ef72`).
- **CI:** Windows .NET CI passed for commit `5b9f512`: [run 48246688432](https://github.com/alaamadii/YMH219-Translator/actions/runs/48246688432).
- **Next:** Phase 05 wires the service into WinForms; only configured English/Turkish codes are exposed, with just `en|tr` manually smoke-tested.

## 2026-12-09 — Phase 05: WinForms translation workflow
- **Branch:** `feat/translator-ui`
- **Base:** latest fetched `origin/main`, including merged PR #5 (`857ef72`).
- **Scope:** compose the existing `ITranslationService` in `Program`, configure only English/Turkish, implement the WinForms translation workflow, and test UI orchestration with a fake service.
- **Files:** `src/Translator.App/Program.cs`, `src/Translator.App/Forms/MainForm.cs`, `MainForm.Designer.cs`, App test project, `Translator.slnx`, and phase/UI documentation.
- **Behavior:** explicit translate action, request validation, UTF-8 byte counter, persistent MyMemory retention notice, async progress, cancel, input-change cancellation, and generation checks that discard stale results. HTTP and JSON remain in Infrastructure.
- **Privacy:** no network call on typing; no request content, output, or request URI is logged or persisted. The privacy notice explains potential provider retention.
- **Validation:** `dotnet restore Translator.slnx` passed; `dotnet build Translator.slnx --configuration Release --no-restore` passed with 0 warnings/errors; `dotnet test Translator.slnx --configuration Release --no-build` passed 42 tests (21 Core, 16 Infrastructure, 5 App), 0 failed/skipped. Manual UI/live-provider acceptance has not been performed.
- **Limitations:** only `en|tr` has a recorded live smoke check; the UI also allows selecting the reverse direction, which has not been manually verified. Screenshots remain pending.
- **Commit:** `be8e25c` (implementation and phase documentation).
- **PR:** [#6](https://github.com/alaamadii/YMH219-Translator/pull/6) — merged into `main` (`7f5a486`).
- **CI:** Windows `build-test` passed for implementation commit `be8e25c`: [run 48270473857](https://github.com/alaamadii/YMH219-Translator/actions/runs/48270473857).

## 2026-12-09 — Phase 06: Optional history and local speech
- **Branch:** `feat/history-and-enhancements`
- **Base:** latest fetched `origin/main`, including merged PR #6 (`7f5a486`).
- **Scope:** explicit local translation history and local Windows text-to-speech only; Phase 07 quality/acceptance and Phase 08 submission work remain out of scope.
- **Implementation:** Core history/speech contracts; Infrastructure versioned JSON repository; LocalAppData composition; explicit save, view, and confirmed delete UI; `System.Speech` adapter using matching installed voice language; fake service orchestration tests and temporary-directory persistence tests.
- **Provider/API verification:** Microsoft Learn `SpeechSynthesizer` and `GetInstalledVoices` documentation and NuGet `System.Speech` page checked on 2026-12-09. NuGet `System.Speech` 11.0.1 restored and the Windows-targeted .NET 10 app built. The package is Windows-only and relies on locally installed voices; no speech text is sent externally.
- **Local voice check:** Windows speech voice enumeration found one enabled English (`en-US`) voice and no Turkish voice. This checked voice availability only; audio playback and the WinForms speech button were not manually exercised.
- **Validation:** `dotnet restore Translator.slnx` passed; `dotnet build Translator.slnx --configuration Release --no-restore` passed with 0 warnings/errors; `dotnet test Translator.slnx --configuration Release --no-build` passed 52 tests (21 Core, 22 Infrastructure, 9 App), 0 failed/skipped. No live translation API calls were made.
- **Privacy:** Translation history is written only after explicit user action under LocalAppData. Malformed, unsupported, or interrupted history data is not silently replaced; confirmed Clear history deletes it. Neither source nor translated text is logged. Speech receives translated output only and stays local.
- **Manual acceptance pending:** App launch and feature walkthrough; history across app restarts and corrupt-file recovery; actual speech playback for an available voice; offline UI test; screenshots.
- **Commit:** `66e1e91` (implementation and phase documentation).
- **PR:** [#7](https://github.com/alaamadii/YMH219-Translator/pull/7) — merged into `main` (`564a7b8`).

## Phase 07 — Quality and acceptance
- **Branch:** `fix/quality-and-testing`
- **Base:** `origin/main` at `564a7b8`, including merged PR #7.
- **Scope:** focused deterministic error-path tests, privacy review, and limited manual UI validation. Phase 08 submission work remains out of scope.
- **Gaps addressed:** added a fake response-content failure test for the adapter's `IOException` to `Network` mapping; added App tests for typed timeout, rate-limit, provider-rejection, invalid-response, and unexpected-error feedback.
- **Privacy review:** searched production App/Core/Infrastructure source for logging, URI/content logging, and credentials. No logging of submitted or translated text, request URIs, or credentials was found. History remains opt-in plaintext under LocalAppData; speech remains local.
- **Validation:** `dotnet restore Translator.slnx` passed; `dotnet build Translator.slnx --configuration Release --no-restore` passed with 0 warnings/errors; `dotnet test Translator.slnx --configuration Release --no-build` passed 58 tests (21 Core, 23 Infrastructure, 14 App), 0 failed/skipped. Targeted Infrastructure and App test commands also passed 23 and 14 tests.
- **Manual UI:** launched the Release app and verified that Translate with empty input shows the validation message without sending a request. No phase live-provider test was performed. At Phase 07 close, full live translation, offline behavior, UI responsiveness/cancellation, history restart/corruption, speech playback, and screenshots remained pending; screenshots were added in Phase 08.
- **CI:** Windows `.NET CI` `build-test` passed for PR #8, run [48343339890](https://github.com/alaamadii/YMH219-Translator/actions/runs/48343339890).
- **PR:** [#8](https://github.com/alaamadii/YMH219-Translator/pull/8) — merged into `main` (`1085999`).

## Phase 08 — Final submission preparation
- **Branch:** `docs/final-submission`
- **Base:** latest fetched `origin/main` at `1085999`, including merged PR #8.
- **Scope:** final submission documentation and author-provided screenshots only; no application code changes.
- **Screenshots:** two user-provided images in `docs/images/` show a sample translation and the ready form. They were reviewed for visible credentials or identifying data and are linked from README. They are not recorded as Phase 08 live-provider evidence.
- **Author details:** the author requested omission of the student number; README includes the author's name only and the checklist requirement remains pending.
- **Manual acceptance:** one user-authorized live UI request using generic `Hello` for `en|tr` displayed a response on 2026-12-09. This single check does not verify other pairs. Offline behavior, responsiveness/cancellation, history restart/corruption, and speech playback remain unverified.
- **Validation:** `dotnet restore Translator.slnx` passed. The normal-output Release build was blocked because the already-open Translator.App held output assemblies; without closing it, an isolated-output Release build passed with 0 warnings/errors. `dotnet test Translator.slnx --configuration Release --no-build` and the test run against isolated outputs both passed 58 tests (21 Core, 23 Infrastructure, 14 App), 0 failed/skipped. Exact commands are in TESTING.md.
- **CI:** Windows `.NET CI` `build-test` passed for PR #9, run [48368487802](https://github.com/alaamadii/YMH219-Translator/actions/runs/48368487802).
- **PR:** [#9](https://github.com/alaamadii/YMH219-Translator/pull/9) — merged into `main` (`5598c61`).

## Phase 09 — README and submission polish
- **Branch:** `docs/readme-polish`
- **Base:** `origin/main` at `5598c61`, including merged PR #9.
- **Scope:** submission-facing README and directly related documentation only; no application code or behavior changes.
- **Documentation:** reorganized README around assignment-facing features, screenshots, technologies/NuGet, setup, use, architecture, tests, privacy, and limitations; renamed screenshot files to stable ASCII paths; reconciled Phase 08 merge and CI status.
- **Author details:** the author's name remains present and the student number remains omitted at the author's request; the teacher-required checklist item stays incomplete.
- **Validation:** on 2026-12-10, `dotnet restore Translator.slnx` passed; Release build passed with 0 warnings/errors; all 58 tests passed (21 Core, 23 Infrastructure, 14 App), 0 failed/skipped. `git diff --check` passed, all repository-relative Markdown links resolved, and Git blob hashes confirmed that the screenshot renames did not alter image content. GitHub reported the repository as public with `main` as its default branch.
- **CI:** Windows `.NET CI` `build-test` passed for implementation commit `865d74a` in [run 48639704499](https://github.com/alaamadii/YMH219-Translator/actions/runs/48639704499). GitHub emitted a non-blocking Node.js 20 deprecation annotation for the workflow's `actions/*@v4` dependencies.
- **PR:** [#10](https://github.com/alaamadii/YMH219-Translator/pull/10) — open against `main`; do not merge without explicit approval.
