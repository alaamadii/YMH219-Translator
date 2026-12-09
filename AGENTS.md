# Agent Instructions — YMH219 Translator

## Mission
Deliver a C#/.NET Windows Forms multilingual translation assignment with real HTTP API integration and clear, maintainable OOP structure. Read **all relevant** `docs/*.md` before coding. The professor's mandatory requirements in `docs/REQUIREMENTS.md` take precedence over optional enhancements.

## Workflow
- Begin each task with repository/branch/status inspection and related design documents.
- Use one feature branch and Pull Request per phase; do **not** commit directly to `main` after initial repository bootstrap.
- **Never merge PRs, enable auto-merge, force push, or alter other branches without explicit approval.**
- Only implement the authorized phase, then report results and stop.
- Preserve existing work and meaningful commit history; do not present planned implementation as done.

## Architecture
- Keep WinForms in `Translator.App`; logic in `Translator.Core`; web/file integrations in `Translator.Infrastructure`.
- No `HttpClient` or provider JSON parsing in the Form.
- Implement translation behind `ITranslationService`; use async/await and CancellationToken.
- Validate input and provider responses; handle offline, rate limits, invalid JSON and timeouts gracefully.
- No fake translated text when the service is unavailable.
- Keep architecture minimal and understandable to the student.

## Privacy and security
- Never hardcode or commit API keys, local configuration secrets or translation history.
- Explain that translated text is transmitted to the selected external service.
- Do not log submitted text or private inputs.
- Use deterministic mock responses in automated tests, live API only in explicit manual testing.
- Do not misrepresent provider accuracy, availability or limits.

## Documentation
- Technical documents are English Markdown under `docs/`.
- Maintain `docs/DEVELOPMENT.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`, `docs/REQUIREMENTS.md`, `docs/TESTING.md` on every code PR.
- Update README as features become real. Final README needs real app screenshots, setup/run instructions, limitations, author's name and genuine student number.
- Never fabricate test results, implementation status, screenshots or CI success.

## Testing
- Run `dotnet restore`, `dotnet build --configuration Release` and `dotnet test --configuration Release` after STEP 02 creates the solution.
- CI should use a Windows runner, and not depend on provider uptime.
- Document actual commands and results, including blockers.

## Completion report format
Scope; files changed; architecture changes; documentation updates; build/tests actually run; blockers; branch and commit; PR URL; outstanding work. Do not merge.
