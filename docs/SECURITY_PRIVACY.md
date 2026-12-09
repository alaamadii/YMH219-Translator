# Security and Privacy Plan

## Data flow
The API adapter transmits source text and selected language codes to MyMemory over HTTPS only when `TranslateAsync` is called. The current WinForms UI is not wired to the adapter yet. Translation content may be personal or sensitive; users must avoid submitting confidential material.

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
Source text and pair: HTTPS only on explicit service invocation, never logged by the adapter. Output: returned to the caller; local history is not implemented. Credentials: none. Diagnostics: typed error categories only, never URI/query/body. UI consent/disclosure and confirmation that no request occurs while typing remain Phase 05 acceptance work.
