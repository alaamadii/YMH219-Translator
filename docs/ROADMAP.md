# Development Roadmap

> Status at planning PR: STEP 01 documentation prepared for review; no implementation stages started.

| Step | Planned branch | Deliverables | Status |
|---|---|---|---|
| 01 — Planning & Documentation | `docs/project-planning` | Detailed Markdown plans, traceability, architecture | Completed (PR #1 merged) |
| 02 — Initialization | `chore/initialize-project` | Solution, projects, Git conventions, CI/test scaffold | Merged; PR CI passed |
| 03 — Core | `feat/core-domain` | Models, interfaces, input validator, language catalog | In review; CI pending |
| 04 — API | `feat/translation-api` | Real async HTTP provider integration and fake HTTP tests | Not started |
| 05 — UI | `feat/translator-ui` | WinForms inputs, output, responsiveness, failures | Not started |
| 06 — Optional enhancements | `feat/history-and-enhancements` | JSON history, TTS where supported | Not started |
| 07 — Quality | `fix/quality-and-testing` | Error tests, security review, manual tests | Not started |
| 08 — Submission | `docs/final-submission` | Genuine screenshots, README, evidence and checklist | Not started |

## Dependencies
- STEP 02 requires STEP 01 review and verified SDK.
- STEP 04 requires validated provider API contract, language support and service terms.
- STEP 05 requires API/Core integration.
- Optional history/TTS must not delay mandatory assignment functionality.
- Submission only after actual test execution and real screenshots.

## Workflow
One feature branch/PR at a time, no direct writes to main after initialization, and no merging without explicit user approval. Update DEVELOPMENT.md, DECISIONS.md, REQUIREMENTS.md and TESTING.md on each phase.

## Phase exit gates
02: Windows build and starter tests, CI configured. 03: models/validation tested. 04: provider verified, live smoke test and deterministic failures tested. 05: responsive UI and offline demonstration. 06: optional features independently verified. 07: actual acceptance evidence. 08: screenshots, author details and README reviewed. Documentation alone cannot complete implementation gates.

## Phase 02 status
Scaffold prepared on feature branch; verification pending Windows CI. Phase 03 and later not started. Do not mark Phase 02 fully complete until restore, build and tests pass.

## Phase 03 status
Phase 02 merged and PR CI successful. Phase 03 core implementation on feature branch, awaiting CI and review. Phase 04 must verify provider languages and byte limit before configuring catalog/validator.
