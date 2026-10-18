# Session-scoped combat shortcut layout

This is a NEW usability improvement to the first session-only shortcut implementation. The earlier version deliberately reset on owner/creation changes. It is not described as a violation of the earlier behavior. Now the six skill-ID positions survive death, same-place revival and map recreation for the same connected character.

Preference ownership is the exact mobile client object, connection generation, authentication generation and actual current Hero GUID UID. Changing any of them clears the layout. Connection retirement explicitly clears it before disposing the client. Temporary HUD reset suspends the book: it clears learned availability and UI ownership, advances the epoch and destroys old HUD controls. Only the bounded six-ID permutation is retained. Current accepted learned/profile observations are still required; unknown or removed abilities do not dispatch. UI creation identity and callback epochs remain distinct from the session preference identity. No persistence, new protocol, gameplay rule or skill admission changes.

The short combination review also checked the selected-target panel and MP feedback: selection clear still hides the target panel; new creation requires a new current selection; unknown HP/MaxHP suppresses display; MP status uses the actual nullable current projection. These are source-review findings, not new live lifecycle tests.

## Validation

Local validation completed on 2026-10-17: pure model first build 0 warnings/0 errors, all 8 checks natural exit 0; full Godot C# first build 0 warnings/0 errors in 00:01:31.99. All 909 source/project inputs were SHA-256 checked before and after execution. No source or fixture repair was needed during these runs.

The preceding K-panel layout fix was merged before compilation: its Skills leaf and new QA source are in the actual input list; ShortcutFeedback combines the new session caption with the verified scroll-bounds update. Its tested SHA-256 is 8a175194b4ab889530db3f118ce2ab54951fea920688b58d7acd95747cdafe81, with preceding layout before-image 7c1748beea268ddda1b654b24cf4881fd27f11988267c3c1db86ad09a09d763a. Original candidate manifests and the preliminary 908-input list remain as history.

No rendered UI or live death/transfer acceptance is claimed by this batch. The combination audit also found two separate presentation issues queued independently: shortcut rejection can be overwritten by the routine map-status update, and an already opened Fuhu detail can retain old MP text after a new resource observation. Neither is claimed fixed here. Git and Library publication remain paused.
