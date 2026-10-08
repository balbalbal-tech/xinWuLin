# NPC approach candidate

Independent next slice, based on frozen `candidate-storage-preview-20261008` plus the exact `NPC_DEADLINE_DELTA_MANIFEST.json` SHA-256 `d1338ac4d27db76ca235ee53a72e3692a9852b431dbfcbbbc95dc93013c4f34d`. Neither input directory was edited. This is not part of first-round parallel integration until explicitly selected.

## Playable behavior

Click an implemented distant NPC in 泉州. The existing authoritative movement service receives the same destination intent as normal click-to-move. Only after a saved server arrival, a matching current world/contact snapshot, and a fresh State→Open request does the original retained NPC dialogue appear. The player still chooses every task and service action.

Space or Escape cancels the approach and sends the existing stop request (queued if a movement request is still pending). Ground movement, another accepted NPC destination, explicit window close, actor/generation/session/connection changes, pending foreign gameplay mutations, server movement errors and missing contact revoke the pending auto-dialogue. Background read-only synchronization, stale world contact and unsaved arrival wait; neither proves success. No item/cash authority, balance seed, purchase, protocol opcode, server navigation policy or reward formula is added.

## Original evidence and NEW differences

Pinned `jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `MoveToAction.cs`, Git blob `9de527bc63b6ea2541f76405f606379c3adc196e`: `OnMoveFinished(false)` returns without interacting; `MOVE_TO_LOCATABLE`/`MOVE_TO_SPAWN_POINT` invoke the located NPC's `OnClick` after arrival. This supports the visible approach→interaction shape. The rebuilt client intent, snapshot/sequence ownership and existing GS100↔Unity10025 semantic contact anchors are explicitly NEW implementation policy, not recovered original movement tolerances or original NPC spawn bindings.

## Why no ordinary shop is claimed

The pinned client `NpcStoreForm.cs` requires a store uiType and NPC GUID, plus all three `NpcStoreMainBag`, `NpcStoreSubBag`, and `NpcStoreSellForm` subforms. `NpcShop.cs` names the `auto_npc_shop` stock table; `ShopPrototype.cs` defines further prices, currencies and purchase constraints. The current retained UI manifest has no store form/subforms. No verified stock row→uiType→existing 泉州 merchant binding or complete store UI resource closure has been established. Existing medicine/general-store/clothing/accessory actors prove display/contact locations only.

GS `settings/buysell.txt` is indexed at commit `5988037fa7f800370581c30c23d3b12a37655a9c`, blob `85b2506460c292c902d32d165505a51929683ff5`. This attempt's connector base64 result did not match that Git blob; direct blob read failed with a UTF-8 decode error. Those returned bytes are not included or treated as verified stock. Stock/item/merchant reconciliation and complete original shop UI remain prerequisites for an actual purchase slice. No invented merchant or disguised fake stock is shipped.

## Verification

`QA/NpcApproachProbe.tscn` exercises controller cancellation, late/stale state and real TCP request shape. `QA/NpcApproachLiveAcceptance.tscn` uses fresh registration, ordinary creation, engine-injected mouse/Space, production TCP movement, saved server contact and the original retained dialogue. It then completes original task261–263, equipment and relogin to verify unchanged earned rewards. `QA/run_npc_approach_live.py` requires an explicit display lease and existing verified tools; no imported or seeded character.

Final validation completed on the same final client DLL:

- Client and host builds: 0 warnings, 0 errors.
- NPC approach controller: 44 checks, including real TCP request shape, foreign-operation guards, stale snapshot, cancelled late accepted move and old rejection versus newer intent.
- Existing NPC deadline regression: 32 checks.
- Existing real TCP StarterStoryHost suite: 301 assertions and 157 production movement ticks.
- Final X11 rendered fresh-account run: 391 checks, 129 ground-travel tick observations, 2 distant NPC approaches, 12 captured screenshots. Space cancels before arrival; fresh saved server contact opens the original dialogue; original261–263 yield exactly 30 experience, 50 cash, one equipped source bracer, unchanged after logout/login.
- Source Git blobs and exact-path Windows byte protections verified. No unlisted baseline production edits.

The first graphical attempt correctly exposed an unsolicited story Changed message cancelling a newer movement intent. The fix limits that unowned background revocation to story presentation, and a controller regression now covers it. Failed attempt evidence remains under `validation/npc-approach/live-r1`; final accepted proof is `live-final`. The second pass also revealed stale walking status after arrival; the final binary clears cancellation/arrival messages and was rechecked headlessly and graphically.

`NPC_APPROACH_VALIDATION.json` binds accepted reports, binaries, screenshots and the frozen delta. This is scripted rendered acceptance on an ordinary male source profile, not a human mouse pass, female-specific rendered proof, full original GS parity or a shop implementation. Preserve all files listed by `source/manifest.json` as exact bytes via their explicit `.gitattributes -text` entries, including Windows round-trips.
