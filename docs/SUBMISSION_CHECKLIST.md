# Final Submission Checklist

Teacher handout: **Çok Dilli Sözlük ve Çeviri Uygulaması (API)**. This remains a final-acceptance checklist; an implemented feature is not checked off until the required acceptance evidence exists.

## Mandatory functionality
- [ ] Source and target language selections and source text entry
- [ ] Asynchronous real API translation request
- [ ] Actual translated text displayed without blocking UI
- [ ] Document selected API service in README
- [ ] Network and service errors handled without exiting
- [ ] Translation logic encapsulated in separate service class
- [ ] Offline state demonstrated with clear error message
- [ ] Any API key excluded from source control

## Repository delivery
- [ ] Public repository visible on GitHub profile
- [ ] Buildable and runnable C# WinForms source code
- [ ] `.gitignore` excludes `bin/`, `obj/`, `.vs/` and secrets
- [ ] README includes purpose, technologies/NuGet, setup, usage, features, limitations
- [x] README contains **at least two genuine app screenshots**
- [ ] README contains student's full name and student number (do not invent number) — name is present; student number omitted at the author's request.
- [ ] Meaningful commit history
- [ ] Attempted application setup on another machine
- [ ] GitHub profile URL submitted in Google Classroom
- [ ] Submission occurs before deadline published via official course channel

## Optional functionality
- [ ] Translation history display — implemented; manual UI walkthrough pending
- [ ] File-persisted history — implemented and repository-tested; app restart walkthrough pending
- [ ] Predefined language list — implemented for English and Turkish; provider coverage is not exhaustive
- [ ] Spoken translation — local adapter implemented; actual audio playback is pending

## Required evidence record
Link each implemented required feature to a source path, manual/automated test result, and (when relevant) screenshot. See REQUIREMENTS.md.

## Deadline
The attached professor handout leaves `Son Teslim` blank. Confirm via Classroom/course updates; do not assume a date.

## Evidence plan
Map mandatory requirements to source paths and actual test results. Two user-provided screenshots under `docs/images/` are linked from README; they show a sample translation and the ready state. A separate user-authorized live `Hello` / `en|tr` UI check is recorded in TESTING.md; neither item proves offline behavior. Complete the remaining manual acceptance walkthrough, verify README links and a clean checkout build, and confirm the deadline through official announcements. Student number remains omitted at the author's request; supply it only if the course requires it.

## Phase 02 evidence
Public repository and ignore rules exist; solution and source scaffold added. Buildability, translation functionality, and final submission acceptance remain unchecked pending the remaining manual evidence.
