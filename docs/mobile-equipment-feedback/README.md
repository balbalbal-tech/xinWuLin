# NEW visible equipment operation result

## Existing state and verified gap

The current mobile bag already separates real storage1 bag items and storage0 equipped slots; an equipped item's action says卸下. Original6 items arrive in the creation inventory, later admitted spear/bow items arrive through their original services. This patch does not add equipment or auto-equip anything.

The actual equip chain already persists on the server before106 inventory swap,99/101 acknowledgment and the current hero's417 equipment reload. The client keepsBusy until the original acknowledgment and full current inventory/visible-equipment match. Previously the panel only changed同步中 back to装备预览; there was no explicit confirmed result or unequipped bag location. A locally unsent action used an ordinary HUD notice that normal updates could overwrite.

## Narrow presentation change

- The existing user click records a UI-only monotonic attempt sequence, exact state owner reference, state/appearance revisions, GUID, serial, type and intended direction after the unchanged RequestEquipment accepted it. No wire request ID or server sequence is invented.
- Waiting continues to use the original disabled controls and同步中 label. No per-frame notice is emitted.
- One foreground notice is emitted only after the same active owner leavesBusy through the unchanged original ACK+417 path, both revisions advance, and the exact instance is in the expected actual storage. Equip additionally checks the complete visible equipment's GUID/serial/slot. Unequip names the actual one-based bag cell, not the old source cell.
- A different owner, retired state, closed/reset panel or late previous-owner result cannot produce success. A completed but mismatching instance location reports unconfirmed, never failure/rollback. A locally rejected send says未提交 and does not erase a previously tracked outstanding result.
- These notices reuse the existing original foreground PromptBubblingBox and its bounded lifetime. No new HUD controls or icon mapping are introduced.

The server's equipment operation has no structured per-request refusal payload; its original fatal/disconnect/recovery behavior is preserved. This patch does not turn disconnect into a confirmed rollback or expose exception paths. It does not alter packet handling,Busy/ACK release, timeout, authorization, item ledger, persistence, damage or retry behavior. Closing the panel discards only its presentation observation; the actual network operation/fence continues unchanged.

## Actual local validation

Base: locally tested `integration/mobile-test-supply-feedback`; tested complete tree: `integration/mobile-equipment-feedback`, preserving its newer two-target lifecycle predecessor. Publication remains paused.

- First focused build: natural exit0,0 warnings,0 errors,9.73s. Full production Networking, including the real equipment state, and the pure feedback observer were compiled.
- First run:19 direct production-state observer assertions, natural exit0. These are synthetic calls into the original106 swap,99/101 ACK and417 CheckVisible paths, not a Host/TCP test. Checks include no premature success at106 or ACK alone, original417-before-ACK rejection, exact equip/unequip destination, armor slot,100 observations without repeat, retired/new owner, late prior-owner result, wrong instance and panel-observer reset.
- First Godot production C# build: natural exit0,0 warnings,0 errors,00:01:29.92. This covers the actual Business and UI bindings; it is not rendered UI or pointer acceptance.
- No production or fixture repair occurred during execution. Earlier source-only draft1 used an array where the actual inventory API takes a List; revision2 corrected it before any SDK run. Revision3 added reset when opening a fresh panel so a generic prior CloseModal cannot revive a stale presentation intent. All prior candidate manifests/patches are preserved.
- Before the first build,1162 broad Shared/Client/fixture source/resource leaves plus1 environment input were locked, then rechecked unchanged after the natural terminal results. This is a broad inventory, not a compiler-minimal dependency trace. Input lock SHA256:fbe2857d6ce28fa8da64793e51009d5a7e9b7bec9f880fa8997dc22463f23137.
- Logs: `integration/validation/mobile-equipment-feedback-build-first.log`, `mobile-equipment-feedback-run-first.log`, `mobile-equipment-feedback-godot-first.log`, each with a natural-exit file. Exact hashes are retained in the validation receipt.

No additional Host, TCP, reward grant, persistence, damage or rendered scene matrix was run. This batch adds visible client-only result feedback over the already existing authoritative state chain.
