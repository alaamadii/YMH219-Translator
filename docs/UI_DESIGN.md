# User Interface Plan

> Visual and interaction specification, not an implemented screen.

## Main window
- Two `ComboBox` controls: source and target language.
- Source `RichTextBox` for input and read-only target `RichTextBox` for result.
- Translate, swap, copy, clear and optionally cancel buttons.
- Loading/progress indicator, character counter, and status/error text.
- Optional History button and separate HistoryForm.
- Optional TTS control when installed local voice supports the requested language.

## Layout
Header with app/course identity; language selectors across top; side-by-side input and output where window size permits; action and feedback row below. Maintain useful tab order and keyboard navigation.

## States
- Idle: inputs editable, Translate available when valid.
- Validating: messages near relevant controls.
- Translating: show non-blocking progress; prevent conflicting requests; Cancel enabled.
- Success: result displayed, Copy enabled.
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
| txtSourceText | TextChanged | Update counter and invalidate stale output |
| btnTranslate | Click | Snapshot input and await service |
| btnCancel | Click | Cancel active request |
| btnSwapLanguages | Click | Swap languages and clear stale output |
| btnCopy | Click | Copy successful output; handle clipboard failure |
| btnClear | Click | Clear and reset |
| MainForm | FormClosing | Cancel and prevent disposed-control updates |

Use TableLayoutPanel, docking, keyboard navigation, read-only output and RTL text direction for Arabic.
