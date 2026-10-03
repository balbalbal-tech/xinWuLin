# KPlayer normal-construction audit and one finite prerequisite

## Result

The real segmented pool block creator `0x4bbbaa` calls `0x4d9010` at `0x4bbc36`. The normal constructor is the straight-line range `[0x4d9010,0x4d9c5a)`: **90 direct calls, 100 direct stores, no conditional branch**. Its constructor unwind region `[0x4d9c5a,0x4da29c)` has **53 additional calls**, separately recorded and not implemented.

A finite, closed prerequisite is implemented in independent .NET 8 source: `Recovered_PlayerChild35c.Recovered_ConstructAt4f2ce2`. It owns **32 actual bytes**, established by eight explicit DWORD stores. This is neither a constructed KPlayer nor a substitute callback that reports unknown work succeeded. No pool, heartbeat, task processing, inventory, association, identity, world or protocol integration is enabled.

## Source and type proof

- Original authority: pinned static ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Pool `0x4bbbaa` computes first published index `block * stride + 1`, allocates `stride - 1` objects, and advances `0x92e90` bytes after each constructor call
- Allocation expression is `count * 0x92e90 + 8` including the array cookie. `0x92e90` is the **proven native array stride**, not a validated C# sizeof or authorization to materialize giant arrays
- Normal entry `0x4d9010` directly calls Core entry `0x4f3376` at `0x4d9026`
- `0x4d902f` loads relocation `0x1e8d9e0`: `R_X86_64_GLOB_DAT`, `_ZTV7KPlayer`, value `0x1c20ce0`, size 48. `0x4d9036` adds 16 and `0x4d903a` stores the address point `0x1c20cf0`
- The vtable's RTTI is `0x1c20e00`, the name is `7KPlayer` at `0x1365b50`, and its single-base RTTI points to `0x1c20c70` (`11KCoreObject`). Both RTTI kinds are checked against the exact ABI vtable symbols
- **There is no exact original method symbol at `0x4d9010` or `0x4f2ce2`.** The nearest objdump annotation involving KNpcTemplate or KPlayerRestrictions is not a method/type identification. Maintained API names remain `Recovered_*`
- KPlayer derives from KCoreObject. Its NPC relationship is an association, not inheritance

Player dimensions remain 1800/300 and reserve the first slot of each of six blocks, yielding 1794 usable indices. This existing pool fact does not mean any Player was constructed by this slice.

## Full direct dependency and footprint inventory

[DIRECT_INVENTORY.md](DIRECT_INVENTORY.md) lists every normal call in order, all callsite-to-callee bindings, the first argument's exact Player-relative placement, known second arguments, and explicit footprint status. [evidence/player-construction-contract.json](evidence/player-construction-contract.json) additionally includes all 100 direct stores (site, width, offset, value kind/value), all 53 unwind calls, entire decoded instruction witnesses, four bounded range hashes, vtable/type proof, and pool arithmetic checks.

The first phase has 61 calls: one base call plus 60 distinct embedded placements. The later phase has 29 calls, including five direct memset operations. The first phase and later operations are preserved separately. The constructor has no direct Player-field reads; this says nothing about reads or effects in its callees.

**This is the complete direct inventory, not the complete transitive Player write footprint.** Unknown child footprints remain explicitly unclosed. The distance to the next embedded placement is recorded only as an observed placement boundary, never as a child sizeof or safe write extent. No unknown call is run, replaced by a no-op, or assumed to leave any Player byte untouched.

The previously recovered Core, fresh header at `+0x70`, and KIndexNode at `+0x5f48` can be recognized as prerequisites, without executing a composed Player constructor. The earliest remaining call whose entire normal closure is not covered here is `0x4d905a -> 0x63016c` on Player+`0xc0`: it directly constructs children at relative +8/+0x30 and calls `0x4f29fc`. That is a bounded next audit target; this slice makes no claim that its descendants already close.

## Implemented leaf at Player+0x35c

`0x4d90bc` calls `0x4f2ce2` on `this+0x35c`. The entire leaf is `[0x4f2ce2,0x4f2d43)`, ending with `ret`. It has no calls, jumps, global reads, allocation, or input-dependent loads. Eight stores close its full memory-write set:

| Site | Relative byte offset | Width | Raw DWORD value |
|---|---:|---:|---:|
| 0x4f2cee | 0x00 | 4 | 0xffffffff |
| 0x4f2cf8 | 0x04 | 4 | 0xffffffff |
| 0x4f2d03 | 0x08 | 4 | 0 |
| 0x4f2d0e | 0x0c | 4 | 0 |
| 0x4f2d19 | 0x10 | 4 | 100 |
| 0x4f2d24 | 0x14 | 4 | 0 |
| 0x4f2d2f | 0x18 | 4 | 0 |
| 0x4f2d3a | 0x1c | 4 | 0 |

All 32 represented bytes are known because an explicit store establishes each one. Neither allocation zeros nor generic default values establish this state. Both `0xffffffff` values remain raw unsigned bits; interpreting either as signed DWORD yields -1.

`Recovered_ObserveRelativeByte` returns null outside the leaf's proved write extent. `Recovered_ObservePlayerRelativeByte` exposes only its known placement `[0x35c,0x37c)` and returns null for all other nonnegative offsets. Null means **unknown to this isolated operation**, not proof that native memory is unwritten or that the later full constructor retains a value. In particular `+0x37c` is written later at `0x4d96ba`, and that later write is intentionally outside the leaf's state.

The API allocates only the 32-byte leaf result and its eight-write source map. It does not allocate a 0x92e90-byte pseudo-Player. Bounds/alignment exceptions, read-only observations, and copy ownership are NEW managed safeguards. Output copies and source-mapping copies are isolated from held state. No arbitrary reset, whole-Player creation, or arbitrary native-memory API is exposed.

## Verification

Run from this slice/repository root after sourcing the approved tool environment:

```sh
source "$GAME_DEV_ENV"  # trusted official-SDK environment script supplied by the task
$DOTNET build tests/GsFoundation.PlayerConstructionPrerequisites/GsFoundation.PlayerConstructionPrerequisites.Tests.csproj -c Release
$DOTNET run --project tests/GsFoundation.PlayerConstructionPrerequisites/GsFoundation.PlayerConstructionPrerequisites.Tests.csproj -c Release --no-build
python3 -B tools/gs_player_construction/verify_elf.py --elf "$GS_ELF" --reader "$PUBLISHED_ROOT/tools/gs_network/verify_elf.py"
python3 -B tools/gs_player_construction/test_static_contract.py --elf "$GS_ELF" --reader "$PUBLISHED_ROOT/tools/gs_network/verify_elf.py"
python3 -B tools/gs_player_construction/check_whitelist.py --published-root "$PUBLISHED_ROOT"
```

After integration into the published tree, **only `verify_elf.py`** permits omitting `--reader`, because it defaults to `tools/gs_network/verify_elf.py`. `test_static_contract.py` still requires the explicit `--reader` argument shown above. The project build needs no project-property override or nonstandard references. Intermediate/output directories are established before SDK.props and remain outside `server/**`.

Validation: Release build, zero warnings/errors; **601,896 managed assertions**, including all source stores, independent expected DWORD values, every known byte, unknown Player identity/index/NPC/task/inventory/neighbor observations, exhaustive placement-knownness across the source stride, copy-mutation isolation, instance isolation, alignment/bounds guards, and separated normal/unwind counts. The stride-domain test performs observations only, not a giant object allocation. Eight static negative cases reject modified leaf constants, wrong real call/stride, changed RTTI/name/base, changed vtable binding, and an unclosed call.

[Source manifest](evidence/source-manifest.json) pins seven read-only source dependencies and old/new hashes for four shared files; all four are unchanged. The frozen delivery whitelist declares exact new artifacts. The target repository was not edited. No Git action, original GS/native/Lua execution, worlddb/derived data, credentials, saves, socket or deployment was used.
