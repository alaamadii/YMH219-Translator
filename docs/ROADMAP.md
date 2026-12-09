# Development Roadmap

> Current status: Phases 01–03 are merged. Phase 04 API integration is implemented on its feature branch; the WinForms UI is the next required phase.

| Step | Planned branch | Deliverables | Status |
|---|---|---|---|
| 01 — Planning & Documentation | `docs/project-planning` | Detailed Markdown plans, traceability, architecture | Completed (PR #1 merged) |
| 02 — Initialization | `chore/initialize-project` | Solution, projects, Git conventions, CI/test scaffold | Merged (PR #3) |
| 03 — Core | `feat/core-domain` | Models, interfaces, input validator, language catalog | Merged (PR #4) |
| 04 — API | `feat/translation-api` | Real async HTTP provider integration and fake HTTP tests | PR #5 open; Windows CI passed; review pending |
| 05 — UI | `feat/translator-ui` | WinForms inputs, output, responsiveness, failures | Not started |
| 06 — Optional enhancements | `feat/history-and-enhancements` | JSON history, TTS where supported | Not started |
| 07 — Quality | `fix/quality-and-testing` | Error tests, security review, manual tests | Not started |
| 08 — Submission | `docs/final-submission` | Genuine screenshots, README, evidence and checklist | Not started |

## Dependencies
- STEP 02 requires STEP 01 review and verified SDK.
- STEP 04 requires documented provider contract and terms; exhaustive provider language coverage remains unverified, so only verified codes may be exposed by the UI.
- STEP 05 requires API/Core integration.
- Optional history/TTS must not delay mandatory assignment functionality.
- Submission only after actual test execution and real screenshots.

## Workflow
One feature branch/PR at a time, no direct writes to main after initialization, and no merging without explicit user approval. Update DEVELOPMENT.md, DECISIONS.md, REQUIREMENTS.md and TESTING.md on each phase.

## Phase exit gates
02: Windows build and starter tests, CI configured. 03: models/validation tested. 04: endpoint, limits and terms checked; one live pair smoke-tested; deterministic adapter failures tested. Full provider schema and language coverage remain unverified. 05: responsive UI and offline demonstration. 06: optional features independently verified. 07: actual acceptance evidence. 08: screenshots, author details and README reviewed. Documentation alone cannot complete implementation gates.

## Phase 02 status
Initialization is merged in PR #3. The Phase 04 full restore/build/test results are recorded in [TESTING.md](TESTING.md).

## Phase 03 status
Core implementation is merged in PR #4. Phase 04 verified the documented 500-byte input limit and manually checked only the `en|tr` pair. An exhaustive provider language list remains unavailable in the reviewed official documentation.

## Phase 04 status
The Infrastructure adapter validates input and configured language codes, performs asynchronous HTTP requests, parses the observed response fields, and maps expected provider failures. Automated tests are deterministic. PR #5 is open and its Windows CI passed. The API has not yet been wired into the WinForms UI; no end-to-end UI or offline screenshot evidence exists.
