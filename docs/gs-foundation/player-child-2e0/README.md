# Player+0x2e0 fresh vector-shaped prerequisite

## Closed result

The real Player constructor calls `0x4f4032` at `0x4d9098` with this = Player+`0x2e0`. The complete normal closure is:

`4f4032 -> 4f6478 -> 4f9bac -> 4fcdd6 -> 4fe8c0`

All **5 functions, 4 direct calls and 3 writes** are closed. There are no object-field reads, conditional branches, external calls or allocation calls. The leaf `0x4fe8c0` is fully decoded and writes only its local stack parameter, with no object/global effect or further call. It is a proved no-effect leaf, not a replacement for unknown behavior.

The sole object writes are:

| Site | Relative offset | Width | Raw value |
|---|---:|---:|---:|
| 0x4f9bc8 | 0 | 8 | 0 |
| 0x4f9bd3 | 8 | 8 | 0 |
| 0x4f9bdf | 16 | 8 | 0 |

The bounded write extent is `[0,24)`, corresponding to Player `[0x2e0,0x2f8)`. Everything outside it remains unknown to this component. The distance to the next embedded placement is not an enclosing sizeof. Subsequent Player-root stores at +0x2f8/+0x2fc/+0x300 are not included.

## Concrete managed state and exact reuse

`Recovered_PlayerChild2e0` owns a distinct `Recovered_FreshVectorHeader`. Its three actual typed pointer fields are null. Source-byte observations report only the native zero bits proved by the three stores, without serializing CLR references or fabricating native addresses.

Reuse requires complete effect equality with the independently decoded baseline `0x4f501a` closure: exactly `[(0,8,0),(8,8,0),(16,8,0)]`, no object reads, and no allocation or branch. Only one approved address-qualified factory is added to the existing representation: `Recovered_ConstructAt4f4032`. All older factories and members remain unchanged.

Original source class/value type and method names are not recovered. An objdump nearest-symbol label involving `std::map` is not a valid name for this constructor. API names remain `Recovered_*`.

Negative-offset exceptions, defensive snapshots and managed backing are NEW safeguards. Managed allocation can fail; no constructed instance is returned before its constructor completes. This does not recreate source allocation or exception cleanup. No nonempty vector operations, arbitrary clear, native pointer access, full Player facade or pool readiness is provided.

## The next +0x350 dependency is still open

Immediately afterward, normal Player construction performs:

- `0x4d90a1`: form Player+`0x350`
- `0x4d90a7`: put that address in RDI
- `0x4d90aa`: call PLT `0x44af68`
- The PLT reads GOT `0x1e8e658`, `R_X86_64_JUMP_SLOT`, symbol **`_ZNSsC1Ev`**
- This dynamic symbol is undefined in the GS ELF: address 0, size 0

That is the external `std::string` default-constructor import. The directly established argument is this = Player+0x350; no additional user argument is supplied. The import does not contain the provider's constructor body, allocator effects, representation or failure behavior.

**This slice does not implement that boundary, replace it with an empty-success/no-op callback, or skip ahead because +0x35c is already recovered.** An implementation of +0x350 requires either further static provider evidence or a separately explicit NEW semantic adaptation with its limits recorded. No such adaptation is included or assumed here.

The [contract JSON](evidence/player-child-2e0-contract.json) preserves this unresolved next dependency beside all completed normal paths and hashes. Original source order remains intact.

## Verification and shared overlay

Authority: pinned static GS ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

Only one shared file changes, `server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs`, by the one factory described above:

- Old SHA256: `091f60301ea52dbe284e2a61dee128e966ebf0f9302bb545889e043136f317aa`
- New SHA256: `01e3a7e73e0fa6ab6643de53eb6e7a338f528b0eaf06ae2efb06c75b8f2c9829`

The manifest pins 33 original dependency/test/evidence files. The whitelist checker reconstructs the exact old shared file by removing the one allowed addition. Copied dependency snapshots and runtime output are not delivery files.

Validation is .NET 8 Release using accepted serial `-m:1` with default project references. The new component and unchanged AttributeConstruction, AttributeFreshReset, PlayerChildC0 and PlayerChild1a0 tests run against the additive factory revision. Ten static negative cases reject changed call/placement/null-store/leaf bytes, a wrong next string import binding, or removal of the required no-effect leaf. [Normalized test results](evidence/validation.txt)

The preceding unexplained parallel Restore limitation is not claimed resolved. This slice verifies serial builds; it does not claim an untested bare parallel build succeeds.

## Reproduction

```sh
source "$GAME_DEV_ENV"  # trusted official-SDK environment script supplied by the task
$DOTNET build tests/GsFoundation.PlayerChild2e0/GsFoundation.PlayerChild2e0.Tests.csproj -c Release -m:1
$DOTNET run --project tests/GsFoundation.PlayerChild2e0/GsFoundation.PlayerChild2e0.Tests.csproj -c Release --no-build
python3 -B tools/gs_player_child_2e0/verify_elf.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_2e0/test_static_contract.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_2e0/check_whitelist.py --published-root "$PUBLISHED_ROOT"
```

The static scripts support explicit `--reader` and `--baseline`, defaulting to their pinned local paths. `prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output "$ISOLATED_OUTPUT"` verifies every input before populating a new/empty tree under this slice's runtime directory. The unchanged regression projects in that snapshot can use the same serial commands.

No target edits, Git actions, original GS/native/Lua execution, worlddb/derived data, credentials, real saves, sockets or deployment were used.
