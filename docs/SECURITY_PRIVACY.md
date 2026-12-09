# Security and Privacy Plan

## Data flow
The WinForms application sends source text and selected language codes to MyMemory over HTTPS only after the user selects **Translate**. Typing, selecting languages, swapping languages, and clearing do not initiate network requests. Translation content may be personal or sensitive; users must avoid submitting confidential material.

## Threat considerations
- Accidental disclosure through logs, GitHub issues, screenshots or error traces.
- Committed API keys or credentials if provider changes.
- Provider-side processing, rate limiting, outages and policy changes.
- Locally stored history visible to anyone with access to the Windows profile.
- Unexpected formatting in provider output.

## Provider-specific privacy notice
MyMemory's [terms and conditions](https://mymemory.translated.net/terms-and-conditions), checked 2026-12-09, state that submitted segments are collected and stored long-term. They also describe use of data to improve services and possible external-partner processing. Treat every submitted translation as potentially retained by the provider. The provider makes no guarantee of uninterrupted service or translation accuracy.

## Controls
- Use the HTTPS endpoint documented by the selected provider.
- Do not include source text in logs and telemetry; the adapter does not log URIs or response bodies.
- Display a persistent UI notice that submitted text is sent to MyMemory and may be retained; do not submit sensitive content.
- Keep API credentials out of source code, `.gitignore` and screenshots; use environment or untracked local config when required.
- Treat provider response strictly as data; display text safely, no execution or arbitrary file paths.
- Bound input size; avoid endless retries.
- Ask before enabling or clearly disclose optional local history; provide deletion.
- Prefer storage under user's LocalAppData. No secrets or history in Git.
- Retain data only to support app workflows; no cloud account/backend.

## Limitations
No end-to-end confidentiality or guaranteed translation accuracy is claimed. Provider terms and limits can change. No API key, contact email, translation history, or telemetry is configured in this phase.

## Submission verification
Check `.gitignore`, commit history, screenshots and README for leaked keys, private translation text or false claims.

## Data inventory and review
Source text and pair: HTTPS only on explicit Translate action, never logged by the adapter or UI. Output: displayed in the current form session and not persisted. Credentials: none. Diagnostics: typed error categories only, never URI/query/body. A visible notice discloses provider transmission and possible retention. Manual inspection of the full UI flow remains pending.
