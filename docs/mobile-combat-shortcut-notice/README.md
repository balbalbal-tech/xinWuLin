# One-shot shortcut rejection notice

The blocked shortcut branch previously wrote only SetMobileBootstrapNotice. The same frame ends in UpdateMobileBootstrapWorld, which writes routine map status; system announcements also take precedence in the chat label. As a result the requested rejection reason could disappear before the user could read it.

This changes one call in HandleMobileCombatShortcut to the existing SetAdventureNotice(message, prominent: true). That path uses the already retained PromptBubblingBox and its existing eight-second display. The ordinary frame status does not dismiss the foreground notice. The old call is replaced, not followed by a second notification. Both mouse and number-key input continue through the same handler. Only a resolved, currently learned/profile-supported blocked shortcut reaches this branch. Allowed actions still emit one existing cast intent; inert input does nothing. No rejection code, resource, target, distance, cooldown or admission rule is recomputed.

The existing current-creation/epoch gates, session caption and K-panel scroll-bounds update are unchanged. No asset or protocol is added.

## Validation

Local validation completed on 2026-10-17. The existing focused routing model was rebuilt from the current source: first build 0 warnings/0 errors and all 8 checks natural exit 0. The full Godot C# first build completed with 0 warnings/0 errors in 00:01:40.64. All 914 source/project inputs and both candidate files matched their locked SHA-256 values before and after execution. No source or fixture changes were needed during the run.

A separate static source-route check verifies the single prominent call and absence of the old routine-only call in the actual handler. The pure routing checks cover one blocked notice versus one allowed cast, unknown/unlearned inputs, exact existing reasons and the current slot mapping; they do not execute the popup renderer. No rendered popup or live server rejection test is claimed. External Git and Library publication remain paused.
