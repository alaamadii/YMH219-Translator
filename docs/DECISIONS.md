# Architecture Decision Records

> Each decision records whether it is proposed, accepted, or implemented; update its status as the project evolves.

## ADR-001 — Layered desktop architecture
- **Status:** Accepted
- **Context:** UI must not own API concerns; tests should not require a running window.
- **Options:** all-in-one Form, layered App/Core/Infrastructure, heavy Clean Architecture.
- **Choice:** light three-project boundary with tests.
- **Consequences:** slightly more files but clear OOP separation and deterministic tests.

## ADR-002 — MyMemory as initial provider
- **Status:** Accepted for the current integration, with privacy caveat
- **Context:** professor explicitly permits free/keyless service such as MyMemory.
- **Options:** MyMemory, LibreTranslate, paid provider.
- **Choice:** implement the teacher-listed, keyless MyMemory API for the current phase.
- **Consequences:** terms warn that submitted segments may be retained long-term and processed with partners. The UI and README must clearly disclose this and warn against sensitive input. Only the `en|tr` pair has been manually verified; no other language is claimed.

## ADR-003 — Asynchronous HTTP and cancellation
- **Status:** Accepted
- **Context:** UI must remain responsive; failures must be recoverable.
- **Options:** synchronous HTTP, `HttpClient` + `async/await`.
- **Choice:** injected `HttpClient` with `CancellationToken`.
- **Consequences:** careful UI state handling and stale-response protection needed.

## ADR-004 — JSON file for optional history
- **Status:** Accepted and implemented
- **Context:** optional persistent history, no backend required.
- **Options:** no history, JSON, database.
- **Choice:** schema-versioned JSON under the current user's LocalAppData. Persist only after the user selects **Save translation**; provide a History window and confirmed **Clear history** action.
- **Consequences:** the file contains plaintext translation content and is accessible to users with access to that Windows profile. Missing files are treated as empty; malformed, unsupported, or interrupted data is reported and never silently overwritten. Clearing is the explicit deletion/recovery path.

## ADR-005 — Windows Forms with .NET 10
- **Status:** Accepted and implemented
- **Context:** C# WinForms mandated; team convention is .NET 10.
- **Options:** framework versions supported by environment.
- **Choice:** use .NET 10 if SDK and dependencies check out.
- **Consequences:** Windows-specific UI, Windows CI runner, Windows required at runtime.

## ADR-006 — Documentation truthfulness
- **Status:** Accepted
- **Context:** assignment grading includes README, Git history and ability to explain work.
- **Choice:** keep planned/implemented/verified separate; no fabricated screenshots, metrics or passing tests.
- **Consequences:** documents must be revised on every PR. Keep README focused on setup, use, architecture, evidence, privacy, and limitations; keep phase/PR bookkeeping in the development documents. Record automated and manual evidence separately: screenshots do not prove a live provider check, and passing unit tests do not close end-to-end acceptance gaps. Omit author details not supplied or explicitly declined; never invent them.

## ADR-007 — Request ownership
- **Status:** Accepted and implemented
- **Choice:** one current request owns the form output. The form disables Translate while it is active, cancels when inputs change or the window closes, and uses a monotonically increasing request version to discard stale completions. Input controls remain editable while waiting; window close is deferred until the cancelled call finishes.
- **Consequences:** an input edit cancels the previous request and permits a newer one while the cancelled operation winds down; only the newest request can update output or status.

## ADR-008 — Provider limits
Accepted: enforce the official 500 UTF-8-byte limit for `q`; do not substitute character count. The official page reports 5,000 characters/day for anonymous usage and 50,000 characters/day with a valid email. No email or retry mechanism is configured. Add boundary tests and recheck terms if provider usage changes.

## ADR-009 — Initialization configuration
Selected SLNX and .NET 10 baseline with latestFeature roll-forward to allow installed stable 10.0 feature bands. Shared props enable nullable, implicit usings and deterministic builds. Windows targeting enabled for compilation on other hosts; execution remains Windows-only. Local Windows validation uses SDK 10.0.402. Standard Program/MainForm startup composes one reusable finite-timeout HttpClient, LanguageCatalog and service without adding a DI framework.

## ADR-010 — Provider-independent validation
Inject supported languages and positive UTF-8 byte limit rather than hardcode unverified provider values. Reject identical languages, malformed Unicode and whitespace-only text. Preserve source text exactly, including whitespace for byte counting. Case-insensitive trimmed code lookup; callers use canonical catalog codes for provider requests. Typed result factories prevent successful blank text and failures carrying translations. Alternative: provider-specific constants in Core; rejected to preserve independence.

## ADR-011 — Provider response evidence
- **Status:** Accepted for the minimal observed contract
- **Context:** The official API page does not specify a complete JSON response schema.
- **Choice:** Parse only `responseStatus` and `responseData.translatedText`, fields observed in a non-sensitive live `en|tr` smoke response on 2026-12-09. Keep DTOs in Infrastructure; reject missing/invalid fields.
- **Consequences:** This verifies only one response and pair. Do not claim a stable or exhaustive schema. Do not infer quota semantics from undocumented response fields; HTTP 429 is mapped to rate limiting.

## ADR-012 — Local Windows text-to-speech
- **Status:** Accepted and implemented; device-level playback is not yet verified
- **Context:** spoken translation is an optional assignment feature. It must not send text to another external service or place Windows-specific dependencies in Core.
- **Verification checked 2026-12-09:**
  - [Microsoft Learn: SpeechSynthesizer](https://learn.microsoft.com/en-us/dotnet/api/system.speech.synthesis.speechsynthesizer?view=net-10.0-pp) documents the .NET speech synthesizer API.
  - [Microsoft Learn: GetInstalledVoices](https://learn.microsoft.com/en-us/dotnet/api/system.speech.synthesis.speechsynthesizer.getinstalledvoices?view=net-10.0-pp) documents enumerating installed voices.
  - [NuGet: System.Speech](https://www.nuget.org/packages/System.Speech) lists version 11.0.1 as Windows-only and compatible with .NET 10. The package page notes it is provided mainly for compatibility and does not accept new features. Restore and Release build succeeded in this repository.
- **Choice:** Keep `ITextToSpeechService` in Core and the `System.Speech` implementation in the Windows Forms App. Select an enabled installed voice matching the translation target's two-letter language code; speak only the successful translated output; report no compatible voice or unavailable speech.
- **Consequences:** Runtime voice availability varies by Windows installation. The current environment enumerated an enabled `en-US` voice and no Turkish voice; this does not verify audible playback. Automated tests use a fake speech service and do not require voices or audio hardware.
