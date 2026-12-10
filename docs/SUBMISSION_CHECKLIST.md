# Final Submission Checklist

Teacher handout: **Çok Dilli Sözlük ve Çeviri Uygulaması (API)**. This remains a final-acceptance checklist; an implemented feature is not checked off until the required acceptance evidence exists.

## Mandatory functionality
- [x] Source and target language selections and source text entry
- [x] Asynchronous real API translation request — one authorized `en|tr` UI request recorded; broader manual acceptance remains limited
- [ ] Actual translated text displayed without blocking UI
- [x] Document selected API service in README
- [ ] Network and service errors handled without exiting
- [x] Translation logic encapsulated in separate service class
- [ ] Offline state demonstrated with clear error message
- [x] Any API key excluded from source control — the selected provider is keyless and no credentials are configured

## Repository delivery
- [x] Public repository visible on GitHub profile — verified through GitHub on 2026-12-10
- [x] Buildable and runnable C# WinForms source code — Release build passed on 2026-12-10; prior UI launch evidence is recorded in TESTING.md
- [x] `.gitignore` excludes `bin/`, `obj/`, `.vs/` and secrets
- [x] README includes purpose, technologies/NuGet, setup, usage, features, limitations
- [x] README contains **at least two genuine app screenshots**
- [ ] README contains student's full name and student number (do not invent number) — name is present; student number omitted at the author's request.
- [x] Meaningful commit history
- [ ] Attempted application setup on another machine
- [ ] GitHub profile URL submitted in Google Classroom
- [ ] Submission occurs before deadline published via official course channel

## Optional functionality
- [ ] Translation history display — implemented; manual UI walkthrough pending
- [ ] File-persisted history — implemented and repository-tested; app restart walkthrough pending
- [x] Predefined language list — implemented for English and Turkish; provider coverage is not exhaustive
- [ ] Spoken translation — local adapter implemented; actual audio playback is pending

## Required evidence record
Link each implemented required feature to a source path, manual/automated test result, and (when relevant) screenshot. See REQUIREMENTS.md.

## Deadline
The attached professor handout leaves `Son Teslim` blank. Confirm via Classroom/course updates; do not assume a date.

## Evidence plan
Map mandatory requirements to source paths and actual test results. Two user-provided screenshots under `docs/images/` are linked from README; they show a sample translation and the ready state. A separate user-authorized live `Hello` / `en|tr` UI check is recorded in TESTING.md; neither item proves offline behavior. Complete the remaining manual acceptance walkthrough, verify README links and a clean checkout build, and confirm the deadline through official announcements. Student number remains omitted at the author's request; supply it only if the course requires it.

## Phase 02 evidence
Public repository visibility and ignore rules were verified. The Release solution builds and its 58 deterministic tests pass. Final acceptance remains incomplete because the responsive/offline UI walkthrough, history restart/corruption walkthrough, speech playback, genuine student number, other-machine setup, Classroom submission, and official deadline confirmation are still outstanding.
