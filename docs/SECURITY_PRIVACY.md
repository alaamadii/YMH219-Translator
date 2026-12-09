# Security and Privacy Plan

## Data flow
The WinForms application sends source text and selected language codes to MyMemory over HTTPS only after the user selects **Translate**. Typing, selecting languages, swapping languages, and clearing do not initiate network requests. Translation content may be personal or sensitive; users must avoid submitting confidential material.

## Threat considerations
- Accidental disclosure through logs, GitHub issues, screenshots or error traces.
- Committed API keys or credentials if provider changes.
- Provider-side processing, rate limiting, outages and policy changes.
- Locally stored history visible to anyone with access to the Windows profile.
- Temporary history write data may remain if the process is interrupted; the repository detects an unfinished write and requires explicit clearing before continuing.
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
- History is opt-in per translation: it is written only after **Save translation**, never automatically. Explain the local storage and provide a confirmed **Clear history** action.
- Store history under the current user's LocalAppData, not in the repository. The JSON file is plaintext and is not encrypted; anyone with access to the profile may read it.
- If existing history is malformed, unsupported, or an interrupted write is detected, report it and do not silently replace it. The user can explicitly clear the unreadable file.
- Text-to-speech uses only locally installed Windows voices and receives translated output only. No speech text is sent to MyMemory or another service.
- No secrets or history are committed to Git.
- Retain data only to support app workflows; no cloud account/backend.

## Limitations
No end-to-end confidentiality or guaranteed translation accuracy is claimed. Provider terms and limits can change. No API key, contact email, automatic history persistence, or telemetry is configured.

## Submission verification
Check `.gitignore`, commit history, screenshots and README for leaked keys, private translation text or false claims.

## Data inventory and review
Source text and pair: sent to MyMemory over HTTPS only on explicit Translate action; never logged. Output: displayed in the current session and not persisted unless the user selects **Save translation**. Saved source and translated text: plaintext JSON under LocalAppData, loaded only when the user opens History, deletable through **Clear history**, and never logged or committed. Speech: local Windows voice only, translated output only, not transmitted. Credentials: none. Diagnostics: typed error categories only, never URI/query/body. The main UI discloses provider transmission and possible retention; the History UI discloses local storage. Manual UI walkthrough remains pending.

## Phase 07 focused review
Production App, Core, and Infrastructure source was searched for logging and credential patterns. No application logging of submitted/translated text, request URIs, or credentials, and no configured credentials were found. The adapter necessarily places the submitted segment in the MyMemory HTTPS request as required by its API; this is transmission to the provider, not application logging. History remains plaintext under LocalAppData after an explicit save. This was a focused source review, not a penetration test or verification of provider-side retention.

## Phase 08 screenshot review
The two author-provided screenshots linked from README were visually reviewed and show only the application with generic sample content; no credentials or identifying details were visible. Keep screenshots free of private translation history and sensitive content.
