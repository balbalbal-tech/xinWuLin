# NEW mobile mouse entry to the existing bag

The mobile profile already supports its actual equipment/inventory panel through I/F4. Its MainWindow arrangement previously hid and disabled the source bag button, leaving no mouse entry. This patch places the existing `$bagBtn` and its original image in the mobile system menu, beside the return/logout/map-guide entries. Click “系统” then “背包”.

Both I/F4 and the mouse event call one current-owner method. It rejects text focus, unrelated modal panels, leaving/logout/exiting, missing or inactive equipment state, wrong phase and disconnected connections. The original HUD callback retains its exact HUD/map identity check. Opening reuses the previous medicine-state read and the same bag view. Existing equipment result observation and ACK fences remain in force. Opening does not equip, claim, reroll or mutate an item.

## Source and scope

Original `MainWindow.cs:OnClick_bagBtn` opens `RoleBagForm`. The production mobile shell creates `MainWindow`, not `LegacyMainWindow`. The exact existing `client/assets/ui/source/MainWindow.json` was recovered read-only: 297772 bytes, Git blob `404f3b6b0736576619c85354a96102299e52c289`, SHA256 `67cbeab7c693046de47eb08d4f896038bc4723b7e340a430aae8d6959bfff8a8`. It contains one `$bagBtn` with an image and a button targeting that image. The source sprite is `16`, rect `(1764,1495,101,101)`, from existing `UI_BG_9edae7ec1a.png` (official blob `ab9e173a7d5b898b86e373e6e1fb0b98f00e07f8`, 2741649 bytes). This patch retains the full bag sprite region and aspect; it does not apply the other menu buttons’ caption crop to the bag.

The PNG is not present in this local validation tree, so its bytes and rendered icon are not claimed verified. Neither existing source asset is added to this four-file patch. This is an entry adaptation using original art, not restoration of every original bag action.

## Actual local validation

Base: sealed Equipment Feedback6. Tested complete tree: `integration/mobile-equipment-entry`, preserving its newer TargetInfo8 predecessor. Publication remains paused.

- First binding check: 13 source/data assertions, natural exit 0. The actual MainWindow JSON was supplied as the explicit second argument. This verifies the actual node, image/button identity and complete source region, binding, caption, whitelist, shared I/F4 method, and the source-level modal/text/current-owner/connection gates.
- First Godot production C# build: natural exit 0, 0 warnings, 0 errors, 00:01:34.82. The two actual Business/UI bindings compile against the full current client.
- Before execution, 1164 broad Shared/Client/source-resource/check leaves plus 3 external inputs (environment, actual MainWindow JSON, recovery proof) were locked and then rechecked unchanged after both natural terminal results. This is a broad inventory, not a compiler-minimal dependency trace. Lock SHA256: `d8bf761466a58d235c5357e9104b8c4d1f0fe09b522d7677b93df55e19ec32f6`.
- No production or fixture repair occurred during execution. The original art component was verified before freezing the four-file candidate. The pre-validation adjustment keeps the bag image uncropped and preserves its aspect.
- Logs: `integration/validation/mobile-equipment-entry-binding-first.log` and `mobile-equipment-entry-godot-first.log`, each with a natural-exit file; exact hashes are in the local validation receipt.

No Host, TCP, grant, equipment-write or renderer test was run. The source/data check is not a simulated Godot pointer or modal interaction. Actual icon layout and pointer acceptance remain user-side visual checks with the full original asset set.
