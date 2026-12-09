# Project Overview

## Assignment
**YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması (API)**, an educational multilingual desktop translator for the Fırat University Object-Oriented Programming course.

## Purpose
Demonstrate HTTP web API consumption from C# with `HttpClient`, responsive asynchronous WinForms programming via `async/await`, JSON response processing, OOP encapsulation, and recoverable error reporting.

## Users and workflow
A user selects source and target languages, enters text, clicks Translate, and reads the translated response. The app reports progress and does not freeze while the request is running. Offline and service failures produce clear messages instead of crashes.

## In scope
- Required: two language selectors; text input; a real translation web API; asynchronous operation; displayed translation; a separate translation service; clear network/service error messages.
- Optional: explicitly saved local translation history, predefined language list, and local speech for translated text.
- Engineering additions: robust validation, cancellation, timeout, privacy information, tests, documentation.

## Out of scope
Offline translation, production-grade machine translation accuracy guarantees, account registration, cloud storage, dictionary definitions not supported by the provider, and unattended transmission of content.

## Success
Each teacher-mandated requirement in [REQUIREMENTS.md](REQUIREMENTS.md) has actual implementation and verification evidence at completion. Planning is not implementation.

## Delivery
Public GitHub repository and a GitHub profile URL submitted through Google Classroom. The supplied assignment sheet does not specify a due date. README must contain genuine screenshots, build/run instructions, limitations and student identification.

## Release scenarios
Translate a short Turkish sentence into English, copy the result, and repeat. Offline users retain input and receive a recoverable error. Cancelled requests cannot replace newer output. Mandatory translation functionality precedes optional history and speech. History and speech integrations are now implemented; manual acceptance of the UI, persistence across app restarts, and actual speech playback remains pending.
