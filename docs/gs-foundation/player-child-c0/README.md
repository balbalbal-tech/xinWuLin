# Player +0xc0 fresh construction prerequisite

## Result and boundary

The entire normal closure of `0x63016c` is finite: **25 internal functions, 25 direct calls including one memset, 15 ordered writes, and four reads whose values are established by preceding stores**. It performs no source allocation. The maintained component owns two concrete typed vector-shaped headers plus bounded source-byte observations. It represents `[0,0x6c)`, with **100 proved-zero bytes and eight unknown prefix bytes**.

This closes one construction prerequisite at KPlayer+`0xc0`, not the full KPlayer constructor. No Player-ready facade, pool materialization, identity, task/inventory defaults, associated NPC, heartbeat, dispatch, native allocator/hook equivalence, or external state is introduced.

## Exact source mapping

Authority is the static ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The [previous Player audit](../player-construction/README.md) establishes the real segmented pool constructor. At `0x4d9051`, normal Player construction forms `this+0xc0`; callsite `0x4d905a` directly calls `0x63016c`. Later `0x4d989b` calls its reset helper `0x4f29fc` on that same placement; arbitrary later resets are not exposed by this slice.

There is no exact original constructor symbol at `0x63016c`. Its enclosing type and sizeof remain unproved. `Recovered_PlayerChildC0` and its metadata are intentionally address-qualified. Objdump nearest-symbol comments are not names.

Normal source order:

1. `0x630186 -> 0x6379d0` constructs relative +8
2. `0x630196 -> 0x6379ea` constructs relative +0x30
3. `0x6301a2 -> 0x4f29fc` performs the closed reset
4. `0x6301a7` jumps over exception cleanup to epilogue `0x6301e9`, returning at `0x6301f1`

[Normal closure](NORMAL_CLOSURE.md) lists every recursive call and write. [Contract JSON](evidence/player-child-c0-contract.json) preserves byte-checked normal instruction paths, reads with prior-store provenance, complete bounded range hashes, excluded unwind instructions, typed-shape equivalence, and exact footprint/knownness.

## Two typed vector-shaped headers

Relative +8 and +0x30 each receive exactly three null QWORDs. The corresponding constructor closures are:

- `0x6379d0 -> 0x637da2 -> 0x6385e4 -> 0x638b36 -> 0x638e0e`
- `0x6379ea -> 0x637dbc -> 0x638622 -> 0x638b50 -> 0x638e18`

Both final allocator-template leaves are fully decoded and have no object/global stores or further calls. Their lack of effect is proved, not a substitute for unknown behavior. Each enclosing constructor then writes null to relative 0, 8 and 16.

The previously proved `Recovered_FreshVectorHeader` representation is reused only after comparing complete static effects against the independently decoded `0x4f501a` baseline closure. The comparison requires exactly `[(0,8,0),(8,8,0),(16,8,0)]`, no object reads and no allocation. Only two additive public factories were introduced in `Recovered_FreshAttributeParts.cs`, preserving distinct actual source entries `0x6379d0` and `0x6379ea`. Existing fields, constructors, factories and behavior are unchanged.

## Reset reads and concrete effects

`0x4f29fc -> 0x4f2a5e` clears the first and second vector-shaped members in order. Four object reads occur:

| Read site | Component offset | Established by |
|---|---:|---|
| 0x4f38f2 | +0x08, QWORD | 0x638600 |
| 0x4f5a6f | +0x10, QWORD | 0x63860b |
| 0x4f3916 | +0x30, QWORD | 0x63863e |
| 0x4f5ab3 | +0x38, QWORD | 0x638649 |

The destructor-template paths end in `0x4fcd8e` and `0x4fcdc8`, both decoded call-free leaves with no object/global writes. Each enclosing helper writes its begin pointer (proved null here) back to its end at component +0x10 or +0x38. The immutable shared header retains the same owned instance and actual null values; those repeated source writes remain in the ordered source-write record. A NEW internal guard requires those internally constructed null facts. There is no caller-supplied freshness token or mutable nonempty reset API.

Afterward, the source writes QWORD zeros at +0x20/+0x28, zeros `[0x49,0x69)` through verified memset, repeats byte +0x49, writes byte +0x69, WORD +0x6a, and finally byte +0x48. The prefix `[0,8)` is neither read nor written. Unknown-seed checks establish that giving those bytes different concrete prior patterns cannot alter known effects and that the prefix remains untouched.

The resulting known range is `[8,0x6c)`. The exact observed write limit is not a claim of enclosing sizeof. Byte observations reflect original zero pointer words, not the encoding of CLR references. Queries outside the represented window return unknown without allocating surrounding Player storage. Negative-query exceptions, managed backing, read-only shape, and defensive copies are NEW safeguards.

## Failure and lifecycle limits

No source allocator or fallible external initialization call appears in this normal closure, apart from the bounded memset import. The source's exception cleanup remains separately documented; it is not implemented as an arbitrary destruction API. Managed backing allocations can still fail normally. Construction publishes no component instance until its constructor returns; this is a managed ownership property, not equivalence to native allocation or exception-unwind behavior. No externally observable constructor hook or post-construction mutation window is inserted.

## Shared overlay and validation

Exactly one shared source file changes, with only the two approved factory additions:

- Before: `6c0aaf0813bbb61c9401fbfed29acfd0945882332450125809b9560d80278aa0`
- After: `166dc52ad88fcd07d6c561d2e2e9bc95c8cf509bdea2ebda13f2b59d6d076240`

The source manifest pins 23 original dependency/test/evidence files. The whitelist checker verifies the overlay equals the original bytes plus exactly those additions. Copied dependency snapshots and runtime outputs are not new delivery files.

Passed with .NET 8 Release, serial `-m:1`, default project references, no custom dependency-root property:

- New component: 831 assertions, including exact stores, repeated-write order, all known/unknown bytes, typed header provenance, same-instance retention, independent ownership, copied-output mutation isolation and bounds guards
- Unchanged AttributeConstruction tests: 713,693 assertions
- Unchanged AttributeFreshReset tests: 697,234 assertions
- Full static normal-closure verifier and exact vector comparison
- 15 negative checks: missing write preconditions, concrete prior values without provenance, forbidden prefix reads, unclosed calls/branches, and altered source bytes

**Build limitation:** the ordinary parallel build exits 1 during Restore with `Build FAILED`, zero warnings and zero errors. Before a controlled reproduction, no dotnet/MSBuild command line referencing this staging directory was observed. No cause was established; no resource or compiler diagnosis is inferred. The identical default reference graph passes serially. This is not a claim of working parallel builds. [Exact short diagnostic](evidence/parallel-build-limitation.txt)

## Reproduction

From an integrated tree, or this populated isolated tree:

```sh
source "$GAME_DEV_ENV"  # trusted official-SDK environment script supplied by the task
$DOTNET build tests/GsFoundation.PlayerChildC0/GsFoundation.PlayerChildC0.Tests.csproj -c Release -m:1
$DOTNET run --project tests/GsFoundation.PlayerChildC0/GsFoundation.PlayerChildC0.Tests.csproj -c Release --no-build
python3 -B tools/gs_player_child_c0/verify_elf.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_c0/test_static_contract.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_c0/check_whitelist.py --published-root "$PUBLISHED_ROOT"
```

Both static scripts default to the pinned local ELF reader and baseline evidence paths. Explicit `--reader` and `--baseline` options are supported. To reproduce against a fresh runtime-local dependency snapshot, use `prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output "$ISOLATED_OUTPUT"`; output must be new/empty and under this slice's `runtime` directory. It validates all input hashes before writing. The unchanged AttributeConstruction/AttributeFreshReset test projects in that snapshot can be built with the same serial command.

Only files declared in the delivery whitelist, plus the whitelist itself and the one declared shared overlay, belong to this slice. No target edits, Git actions, original GS/native/Lua execution, worlddb/derived data, credentials, real saves, networking or deployment were used.
