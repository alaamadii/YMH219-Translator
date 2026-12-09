# User Interface Plan

> Phase 05 implementation exists in `src/Translator.App/Forms/MainForm.cs` and `MainForm.Designer.cs`. This document records current behavior and remaining manual verification.

## Main window
- Two `ComboBox` controls: source and target language.
- Source `TextBox` for input and read-only target `RichTextBox` for result.
- Translate, swap, clear, and cancel buttons.
- Non-blocking translating status, UTF-8 byte counter (500-byte limit), and feedback text.
- Persistent MyMemory data-retention notice.
- Optional History button and separate HistoryForm.
- Optional TTS control when installed local voice supports the requested language.

## Layout
Header with app/course identity; language selectors across top; side-by-side input and output where window size permits; action and feedback row below. Maintain useful tab order and keyboard navigation.

## States
- Idle: inputs editable, Translate available.
- Validating: messages near relevant controls.
- Translating: show non-blocking progress; Translate disabled; Cancel enabled; inputs remain editable.
- Success: actual provider result displayed.
- Failed: descriptive message; source input preserved; no fake translation.
- Cancelled: progress reset, result not replaced by a late response.

## Localization/Unicode
Allow Unicode input, Arabic text direction RTL, correct character rendering for Turkish characters, and readable labels. UI language is an engineering choice; multilingual text *translation* is required, full UI localization is not.

## Accessibility
Controls labeled, keyboard reachable, errors expressed in text, disabled state obvious, adequate contrast, and predictable focus.

## Screenshots
At least two genuine screenshots required before submission; suggested successful translation and error/offline state. Screenshots cannot be generated from mockups.

## Event contract
| Control | Event | Behavior |
|---|---|---|
| cmbSourceLanguage / cmbTargetLanguage | SelectedIndexChanged | Validate and invalidate stale output |
| txtSourceText | TextChanged | Update UTF-8 byte counter, cancel active request, and invalidate stale output |
| btnTranslate | Click | Snapshot input and await service |
| btnCancel | Click | Cancel active request |
| btnSwapLanguages | Click | Swap languages and clear stale output |
| btnClear | Click | Clear and reset |
| MainForm | FormClosing | Cancel and prevent disposed-control updates |

Implemented with TableLayoutPanel, docking, keyboard-reachable controls, read-only output, and Arabic-script right-to-left direction. The form currently exposes English and Turkish; only `en|tr` has a recorded live smoke check. Visual/responsive manual acceptance and genuine screenshots remain pending.
