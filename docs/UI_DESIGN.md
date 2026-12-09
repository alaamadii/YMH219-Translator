# User Interface Plan

> Translation and Phase 06 optional controls are implemented in `src/Translator.App/Forms/MainForm.cs`, `MainForm.Designer.cs`, and `HistoryForm.cs`. This document records current behavior and remaining manual verification.

## Main window
- Two `ComboBox` controls: source and target language.
- Source `TextBox` for input and read-only target `RichTextBox` for result.
- Translate, swap, clear, cancel, explicit save, history, read-aloud, and stop-speech buttons.
- Non-blocking translating status, UTF-8 byte counter (500-byte limit), and feedback text.
- Persistent MyMemory data-retention and local-history notice.
- History button and separate `HistoryForm`, with saved-entry details and a confirmed clear action.
- Read-aloud and stop-speech controls; the adapter uses a compatible installed local voice or reports that speech is unavailable.

## Layout
Header with app/course identity; language selectors across top; side-by-side input and output where window size permits; action and feedback row below. Maintain useful tab order and keyboard navigation.

## States
- Idle: inputs editable, Translate available.
- Validating: messages near relevant controls.
- Translating: show non-blocking progress; Translate disabled; Cancel enabled; inputs remain editable.
- Success: actual provider result displayed.
- Optional history: save is available only for a successful current result; no automatic persistence.
- Optional speech: read-aloud is available only for a successful current result; target-language voice selection and failure feedback remain local.
- Failed: descriptive message; source input preserved; no fake translation.
- Cancelled: progress reset, result not replaced by a late response.

## Localization/Unicode
Allow Unicode input, Arabic text direction RTL, correct character rendering for Turkish characters, and readable labels. UI language is an engineering choice; multilingual text *translation* is required, full UI localization is not.

## Accessibility
Controls labeled, keyboard reachable, errors expressed in text, disabled state obvious, adequate contrast, and predictable focus.

## Screenshots
Two author-provided genuine application screenshots are linked from [README](../README.md): a sample translation view and the ready form. They are not mockups and are not treated as fresh live-provider test evidence. An offline/error screenshot remains pending if required for acceptance.

## Event contract
| Control | Event | Behavior |
|---|---|---|
| cmbSourceLanguage / cmbTargetLanguage | SelectedIndexChanged | Validate and invalidate stale output |
| txtSourceText | TextChanged | Update UTF-8 byte counter, cancel active request, and invalidate stale output |
| btnTranslate | Click | Snapshot input and await service |
| btnCancel | Click | Cancel active request |
| btnSwapLanguages | Click | Swap languages and clear stale output |
| btnClear | Click | Clear and reset |
| btnSaveHistory | Click | Explicitly persist the current successful result |
| btnHistory | Click | Open HistoryForm; view saved entries or confirm deletion |
| btnReadAloud | Click | Start local speech for translated output only |
| btnStopSpeech | Click | Cancel current local speech |
| MainForm | FormClosing | Cancel and prevent disposed-control updates |

Implemented with TableLayoutPanel, docking, keyboard-reachable controls, read-only output, and Arabic-script right-to-left direction. The form currently exposes English and Turkish; only `en|tr` has a recorded live smoke check. Voice enumeration found one enabled English (`en-US`) voice and no Turkish voice on the development machine, but actual playback was not tested. Visual/responsive manual acceptance and the history UI walkthrough remain pending; screenshot evidence is linked from README.
