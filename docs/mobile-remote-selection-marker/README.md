# Selected remote player: original ground marker

## Confirmed gap and limited repair

The existing remote-player selection flow refreshed the original information UI but never bound a ground marker. NPC and combat-target selection already use `OriginalTargetSelection`; their resources and geometry are not placeholders. This patch connects the same component for the currently selected remote player.

Only `BusinessMain.MobileRemotePlayerSelection.cs` changes an existing production leaf. A new `AdventureView.MobileRemotePlayerMarker.cs` creates one reusable marker below the current remote actor adapter. Existing owner, scope, GUID, creation, death identity and range admission stay intact. Rendering additionally requires the exact current remote scope, a non-Hero player and its current live rendered actor. Explicit clear, invalid selection, death, zero known HP, map/owner replacement and actor retirement clear the visual. The original information UI still refreshes. The already-present NPC/combat/remote selection takeover paths call the same clear method; no new selection or attack protocol is introduced.

## Source and presentation boundaries

Fixed jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8`, PlayerController.ShowChoosedEffect lines 665–767: the original `sfx_ty1003` is attached to the selected LocatableController root at local position zero and identity rotation. Its UnitController branch includes players, and SecondHeadForm is shown for a non-Hero target. ResetTargetNew and hiding clear selection. This is not a creature-only effect.

The exact recovered prefab has root position zero, identity rotation and unit scale. Its sole MonoBehaviour has EffectInstance fields; no ChoosedRingSFX `_goRing`/quan texture binding exists in that prefab. The separate ChoosedRingSFX class does contain collider-radius scaling and alternate quan textures, but this is insufficient evidence to apply those branches to `sfx_ty1003`. No new camp tint, red/green relation logic or radius scaling is invented here.

Existing `OriginalTargetSelection` keeps the original 72-vertex/96-index mesh, the original white_01/aureole_01 PNGs, two layer transforms, source size curves and Unlit/Transparent tint/blend/depth behavior. Its previously documented NEW deterministic particle scheduling remains unchanged. All three runtime source files are byte-identical. Exact source and resource hashes are in SOURCE_PINS.json.

## Focused validation plan

`tests/MobileRemoteSelectionMarker` compiles the complete production BusinessMain selection partial and new AdventureView marker partial, with small engine/registry/actor/marker doubles. The old selection file can be substituted using `SelectionSource` to reproduce the missing call before the fix. The fixture checks valid binding, single-instance reuse, clear, zero HP/death/death identity, same-GUID new creation, missing actor, owner/scope/range retirement, Hero/NPC rejection, original resource hashes and existing takeover source hooks. It does not simulate rendering pixels or claim the original marker's full engine test has been repeated.

Actual 2026-10-17 validation: baseline consumer reproduced the missing marker in 4 checks; fixed consumer passed 30 checks. Both focused builds and the full Godot C# client build completed with 0 warnings / 0 errors and natural exit 0. Runtime/build input hashes were stable throughout. One test-only nullable annotation was corrected by static review before any build; no production or test source changed during execution. The two complete production partials were linked directly; registry/actor/engine/marker objects were test doubles. Existing cross-selection takeover calls were checked as source assertions, not a new input or visual playtest. Three original runtime resources remain byte-identical. No GUI/visual acceptance is claimed.
