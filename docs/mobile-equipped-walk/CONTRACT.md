# Remote equipped Walk2

Base: `balbalbal-tech/xinWuLin@ac34cbac0411c012342719d9644fb15831621538`.

## Existing equipment network path, retained

The current finite equipment-preview profile already handles C2S98 equip and
C2S100 unequip. After the durable server replacement, the owner receives
S2C106 inventory swap, S2C99/101 acknowledgement, and S2C417 full equipment.
Current same-instance observers with EquipmentPreview and an exact KnownPlayers
reference receive that same 417. They do not receive the owner's inventory swap.
The receiver replaces the current remote player's equipment list and applies
the projection to the same Actor. Initial82 also carries the visible equipment.

Original `GameSessionHandler.HandleItemReloadequip` registers opcode417, reads
ObjGUID, calls `Player.LoadAllEquipItems`, then `ResetAppearce`. The equipment
layout is U16 count followed by repeated U32 slot and `inst_item_prop`, including
its status-controlled tail. `LoadAllEquipItems` clears its 42-slot array first.
Weapon attach11 is slot10; armor attach3 is slot2. The reconstructed codec and
current live-registry consumer already implement this route. This batch does
not add another packet, broadcast, equipment owner or position owner.

## Minimal gap and source rule

Previously `OrdinaryPlayerEquipmentAppearance` explicitly cleared the supported
weapon while a remote player walked, because the finite clip export contained
Run3 and stand curves but omitted equipped Walk2. Idle and run already retained
the same authoritative weapon.

Original `AnimationComponent.EnterState` selects
`bodyType * 10000 + Item.Get3rdClass() * 100 + state`; flags32[22] bit2048 selects
Walk2 instead of Run3. The fixed worlddb's complete `auto_basic_actions` table
was decoded: 896 rows, no duplicate keys and no unread bytes. For Male1011:

| Weapon third class | Walk2 | Existing Run3 |
|---|---|---|
| 0, unarmed | 10002 `z_move_m1`, unchanged | 10003 `k_walk_m1`, unchanged |
| 3, sword | 10302 `d_move_m1` | 10303 `d_walk_m1`, unchanged |
| 4, blade | 10402 `d_move_m1` | 10403 `d_walk_m1`, unchanged |
| 9, staff | 10902 `c_move_m1` | 10903 `c_walk_m1`, unchanged |

The admitted item identities remain 1001, 1010, 2249, 2171 and 2177. Unknown
items remain unmapped. Unsupported body/class Walk selections still reject;
female staff's empty source row is not replaced with a guessed male action.

## Implementation boundary

The shared appearance selector keeps its exact admitted weapon during Walk2.
The existing Actor/socket/appearance identity stays intact across walk/run/idle
changes. The existing locomotion selector adds only the three verified male
weapon classes, and the existing Godot curve loader reads a separate two-clip
bundle. Each original clip has 123 literal transform curves, sample rate30,
legacy loop2 and authored extent0.9333334s. Both sets of path/kind pairs exactly
match their already-admitted respective stand clips. No new mesh, socket,
retarget, position interpolation, damage logic or networking is introduced.

NEW reconstruction detail: the two source Unity curve sets are stored in a
small gzip JSON export and sampled through the existing 30Hz Hermite/handedness
adapter. The export does not pad the legacy clip to a generic one-second tail.
Original source files and their git blob/SHA256 pins are included. This does
not change the already accepted own-player Run3 selection.

## Validation scope

Source-only export and deterministic `--check` completed successfully; both
original git blob hashes, all246 curves, exact action rows and existing target
path sets were verified. On 2026-10-17 the integrated production-linked focused
project built with zero warnings/errors (7.35s), and its actual26 checks exited0.
These cover all five admitted item identities keeping their weapon in Walk2,
exact male Walk2 and unchanged Run3 choices, unarmed/idle/unequip, unknown and
unsupported class/body handling, and the two exported123-track source clips.
The production Godot C# project also built with zero warnings/errors (1m34.17s).
No production or test code changed after that successful first build chain.

The actual logs are `equipped-walk-focused-build-first.log`,
`equipped-walk-focused-first.log` and `equipped-walk-godot-build-first.log`.
No current-batch TCP or rendered visual test is claimed. The earlier417 chain
was audited in source, not replayed in this batch. Final movement/weapon
appearance remains for local user acceptance.

Commands after integration:

```text
python3 tools/equipped-walk/export_clips.py --check
dotnet build tests/MobileEquippedWalk/MobileEquippedWalk.csproj --nologo -m:1 /p:UseSharedCompilation=false
dotnet tests/MobileEquippedWalk/bin/Debug/net8.0/MobileEquippedWalk.dll <absolute-project-root>
dotnet build client/Jianxia2.Client.csproj --nologo -m:1 /p:UseSharedCompilation=false
```

Use the coordinated project SDK environment. Do not infer actual visual or TCP
coverage from a pure selector check or a successful C# build.
