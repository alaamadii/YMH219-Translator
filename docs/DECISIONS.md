# Architecture Decision Records

> Decisions listed here are **proposed** in planning and must be validated as implementation progresses.

## ADR-001 — Layered desktop architecture
- **Status:** Proposed
- **Context:** UI must not own API concerns; tests should not require a running window.
- **Options:** all-in-one Form, layered App/Core/Infrastructure, heavy Clean Architecture.
- **Choice:** light three-project boundary with tests.
- **Consequences:** slightly more files but clear OOP separation and deterministic tests.

## ADR-002 — MyMemory as initial provider
- **Status:** Proposed, validation required
- **Context:** professor explicitly permits free/keyless service such as MyMemory.
- **Options:** MyMemory, LibreTranslate, paid provider.
- **Choice:** investigate MyMemory first; switch only if incompatibility or terms require.
- **Consequences:** third-party uptime, quotas, supported languages and data privacy must be verified; document exact provider terms before implementation.

## ADR-003 — Asynchronous HTTP and cancellation
- **Status:** Planned
- **Context:** UI must remain responsive; failures must be recoverable.
- **Options:** synchronous HTTP, `HttpClient` + `async/await`.
- **Choice:** injected `HttpClient` with `CancellationToken`.
- **Consequences:** careful UI state handling and stale-response protection needed.

## ADR-004 — JSON file for optional history
- **Status:** Planned
- **Context:** optional persistent history, no backend required.
- **Options:** no history, JSON, database.
- **Choice:** optional per-user LocalAppData JSON, not automatically enabled without user expectation.
- **Consequences:** corruption, privacy and deletion paths require explicit handling.

## ADR-005 — Windows Forms with .NET 10
- **Status:** Proposed
- **Context:** C# WinForms mandated; team convention is .NET 10.
- **Options:** framework versions supported by environment.
- **Choice:** use .NET 10 if SDK and dependencies check out.
- **Consequences:** Windows-specific UI, Windows CI runner, Windows required at runtime.

## ADR-006 — Documentation truthfulness
- **Status:** Accepted
- **Context:** assignment grading includes README, Git history and ability to explain work.
- **Choice:** keep planned/implemented/verified separate; no fabricated screenshots, metrics or passing tests.
- **Consequences:** documents must be revised on every PR.

## ADR-007 — Request ownership
Proposed: one active request per form with cancellation and generation checks. Concurrent requests rejected for initial UI because stale results complicate behavior.

## ADR-008 — Provider limits
Proposed: verify actual provider limits before defining constants; character count may differ from UTF-8 byte count. Add boundary tests.

## ADR-009 — Initialization configuration
Selected SLNX and .NET 10 baseline with latestFeature roll-forward to allow installed stable 10.0 feature bands. Shared props enable nullable, implicit usings and deterministic builds. Windows targeting enabled for compilation on other hosts; execution remains Windows-only. Windows CI is the verification path because local SDK is unavailable. Package compatibility remains pending. Standard Program/MainForm startup avoids unnecessary DI.

## ADR-010 — Provider-independent validation
Inject supported languages and positive UTF-8 byte limit rather than hardcode unverified provider values. Reject identical languages, malformed Unicode and whitespace-only text. Preserve source text exactly, including whitespace for byte counting. Case-insensitive trimmed code lookup; callers use canonical catalog codes for provider requests. Typed result factories prevent successful blank text and failures carrying translations. Alternative: provider-specific constants in Core; rejected to preserve independence.
