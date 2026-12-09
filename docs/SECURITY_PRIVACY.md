# Security and Privacy Plan

## Data flow
User-entered source text and selected language codes will be transmitted to an external translation API **only when the user requests translation**. Translation content may be personal or sensitive; users should avoid submitting confidential material.

## Threat considerations
- Accidental disclosure through logs, GitHub issues, screenshots or error traces.
- Committed API keys or credentials if provider changes.
- Provider-side processing, rate limiting, outages and policy changes.
- Locally stored history visible to anyone with access to the Windows profile.
- Unexpected formatting in provider output.

## Controls
- Use HTTPS endpoint verified for selected provider.
- Do not include source text in logs and telemetry.
- Keep API credentials out of source code, `.gitignore` and screenshots; use environment or untracked local config when required.
- Treat provider response strictly as data; display text safely, no execution or arbitrary file paths.
- Bound input size; avoid endless retries.
- Ask before enabling or clearly disclose optional local history; provide deletion.
- Prefer storage under user's LocalAppData. No secrets or history in Git.
- Retain data only to support app workflows; no cloud account/backend.

## Limitations
A third-party translation service may receive and retain submitted text according to its own policy. Do not claim end-to-end confidentiality or guaranteed accuracy. Provider privacy and terms must be reviewed and linked before implementation.

## Submission verification
Check `.gitignore`, commit history, screenshots and README for leaked keys, private translation text or false claims.

## Data inventory and review
Source text and pair: HTTPS only on Translate, never logged. Output: local display; optional history with clear preference. Credentials: environment or ignored config. Diagnostics: category/status only, never URI/query/body. Inspect diff for secrets, verify no requests on typing, verify history deletion and disabled-history behavior. Provider privacy terms remain pending.
