# Equipment attack source: bounded, offline recovery

Base: private `balbalbal-tech/xinWuLin@964227790559aa82660a1453365a3d5a27629b82`.
Original data: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.
This batch adds a pure module and focused fixtures. It does not change mobile profiles, equipment grants, saved inventory, networking, damage or client display. No original GS code is executed.

## What was missing in the current route

The published iron spear / bow supply is appearance-only. Its whole-state equipment exchange persists actual inventory location and broadcasts existing equipment messages. `StoredMobileIronSpear` and `StoredMobileWeaponSupply` do not persist original item seed, native creation time, generated attack pair, current durability or active-requirement byte. Grant timestamps and GUIDs are not proven substitutes for native item fields. The current practice profile still explicitly sets `Attack=100`, and its profile hash participates in durable receipts. No online attribute mutation is added here.

The older `CombatTestCombatService` computes its own NEW fixed/level damage plus the midpoint of equipment physical endpoints. That isolated test rule is not an original GS equipment producer and must not be reused as proof of the mobile combat formula.

## Proven source chain

All addresses refer to the statically read, hash-pinned ELF in `SOURCE_PINS.json`. Function bounds come from its EH-frame FDEs, not the misleading nearest exported symbol printed by objdump.

1. `78a040` names `\\settings\\item\\weapon.txt`; `78a288` loads its ordinary genre0/detail6 row. Original one-based column10 is parsed by `4b3a3a` into template offset `+bc`; column11 goes to `+c0`. Pair packing is `(maximum << 16) + minimum`; reads use unsigned low16 and arithmetic signed high16. The exact spear tuple is genre0/detail6/particular97, row154, physical `10;30`, magic empty, series0, durability70. The identically named particular10009 row is not substituted. Bow tuple0/4/108 is row168, physical `10;24`, durability50.
2. Creation `77aea6` resolves the tuple through `78c5c2`, records native creation time at item `+628` and seed at `+570`, then calls `77c27e`. The ordinary genre0/detail0..14 path saves global LCG state, seeds from the actual item, consumes series randomness only for template series -1, and ALWAYS consumes a durability draw before pair generation even though it then writes the unchanged template durability. It restores the prior global LCG afterward.
3. `77c27e` processes physical maximum, physical minimum, magic maximum, magic minimum in that order. Zero endpoints skip quality calls. It clamps generated minimum down to maximum and writes physical at item `+7c`, magic at `+80`. Hence the table pair is not necessarily the final instance pair.
4. Endpoint quality `77c6ee` branches on an unsigned creation-time comparison. At or before `0x52221300` it computes `v - trunc(v/20) + LCG(trunc(2*v/20)+1)`. Later items use the exact five weighted rows at `13edac0`: `(50,-10,0),(35,0,4),(10,4,7),(4,7,9),(1,9,10)`. Ordered binary64 operations and both draws are retained. The local LCG is uint32 wrap `seed*3877+29573`, modulo limit; limit0 does not advance. It is not libc `rand`.
5. `OnEquip` (`76eb28`, name proven by its referenced log string) updates the actual equip slot and eligibility byte, then calls `60731c` at `76f139`; `UnEquip` (`76f7cc`) clears its actual slot before the same recalculation call at `76fe67`. Wrapper `60731c` calls `60877c` plus other attribute recalculators.
6. Within `60877c`, the player-kind5 branch resolves inventory equip slot2 and the actual item, then checks current durability `+96 != 0` and active byte `+581 != 0`. Modifier selection is PRIMARY when primary type `attr+28c` is zero or EXACTLY equals `1 << (detail & 31)`; otherwise SECONDARY only for exact `attr+290` equality. It does not accept arbitrary intersecting bitmasks. For each raw endpoint the component is `trunc(int32wrap(endpoint * int32wrap(100+percent))/100) + flat`, with int32 wrap on the final addition. The two modifier pairs are `+dc/+e0` and `+e4/+e8`.
7. `60877c` has further base-stat and modifier stages that this module does not recover. Its final physical outputs go to attr `+78/+7c`, indices `1e/1f`; magic goes to `+80/+84`, indices `20/21`. `ProjectWeaponContribution` returns only the component before those later stages. It neither claims a full actor Attack nor writes an attribute slot.
8. `5c372a` consumes those actor attributes AND separately reads the raw equipped item pair. If the actor minimum+maximum int32 sum is nonpositive, both outputs are zero. Otherwise mode0 samples the actor with external libc-rand-shaped input, then applies the already-resolved override; mode1/2 select actor minimum/maximum; mode3 selects actor midpoint. The separate Weapon value is still sampled in modes1/2. In mode3 it first consumes a raw-weapon draw when endpoints differ, then overwrites with midpoint. The raw-weapon path checks player/index/item presence, but does NOT duplicate durability/active checks. These distinct guards are preserved.
9. Factor `5b5670` deliberately includes both `trunc(X*Attack/100)` and `trunc(F*Weapon/100)` in addition to its attribute/level terms. Thus weapon contribution in actor Attack and the separate Weapon factor term are not an accidental duplicate to delete. Focused tests call the existing recovered `TrainingArithmetic.Factor`; no second production factor implementation is added.

## Bounded API and NEW validation

- `ParseSourceCell` accepts empty or strict unsigned decimal/semicolon cells; empty means zero, singleton occupies low16 only. It rejects quotes, signs, whitespace, malformed or unrepresentable cells instead of emulating native unsafe strcpy/atoi behavior. This rejection is NEW admission.
- `RebuildOrdinaryWeapon` only accepts genre0/detail0..14, durability0..65535, template endpoints0..29700. The endpoint bound is NEW and keeps both quality branches representable in the signed high16 domain. Unsupported item families are rejected, not guessed.
- Creation time and item seed are required explicit inputs. No current-time default, GUID-derived seed, global RNG or implicit persistence exists. `LocalFinalSeed`/draw count are diagnostics of the temporary seeded stream; they are not a global RNG update.
- `ProjectWeaponContribution` preserves native int32 wrap for this exact component. It does not apply later actor range clamps early.
- `SampleAttackAndWeapon` accepts explicit actual actor pairs and resolved mode0 override. The caller supplies nonnegative `rand` values and owns probability decisions. Reversed or int32-unrepresentable spans and unknown modes/types are rejected. This is not a reproduction of the complete libc stream or original probability owner.
- The focused JSON oracle is generated from a separate Python transcription of the pinned instructions. Its trace checks discarded draws and order. It is not a native execution/differential test. No `.bin`, ELF or executable fixture is loaded.

## Persistence and online integration remain open

The original network item serializer `64b422` writes native creation time and conditionally the item seed; that proves transmission of these instance inputs, not DB persistence. Original DB save/reload producer and the complete base-stat part of `60877c` are not yet closed. This batch does not invent a DB schema or declare original persistence parity.

Before online integration: close those producer/read-write chains; then explicitly design a new, default-off combat profile and versioned durable item-instance record carrying real chosen seed/time plus generated pair and source/version pins. Equipment exchange must retain its single whole-state commit and receipt identity, cold load must validate or reject absent/inconsistent instance inputs, and equip/unequip must recompute from authoritative base state rather than repeatedly adding deltas. Existing appearance-only grants cannot silently acquire inferred native seed/time or silently migrate. Full factor use must retain both proven Attack and Weapon inputs where the skill coefficients request them. The current fixed100 profile stays unchanged until that separate scoped integration is agreed and verified.

## Validation status

On 2026-10-17, the exact integrated tree completed the first focused build with 0 warnings / 0 errors and the focused executable naturally exited 0 with **288 checks**. No production/test correction or retry was needed. The fixed 32 reconstruction vectors cover old/new time branches, seed wrapping, physical/magic order, zero endpoints, clamp, series draw and discarded durability draw; remaining checks cover packing/admission, eligibility and exact modifier-type selection, int32 projection, dual-sample draw counts/overrides, the existing Factor's two terms, source table tuple/hash and all bundled native-byte hashes.

Commands: `dotnet build tests/GsEquipmentAttackSource/GsEquipmentAttackSource.csproj --nologo -m:1 /p:UseSharedCompilation=false`, then the resulting `GsEquipmentAttackSource.dll` with the complete integrated repository root argument. Both used the controlled SDK environment. Logs:
- `equipment-attack-source-focused-build-first.log`, SHA256 4d29ff55c75c0723dcf1c34aa999e08ccf7b52a596dbec9f61b80870020b8169
- `equipment-attack-source-focused-first.log`, SHA256 ec9ad28d9f5c179e7fed869f2bbc1de11329d0e91715fdfe6da561a085a958ea

Only the new managed module and focused executable were compiled/run. No Host/Godot compilation, TCP, native execution, visual or online equipment-damage claim is made. Further player-blob persistence research was kept outside this batch's source/fixture boundary.
