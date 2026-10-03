# Four consecutive KPlayer prerequisites: +5fa0 through +6058

## Delivered behavior

`New_OwnedPlayer5fa0Cohort.New_ConstructConsecutivePrerequisites()` owns four distinct, independently proved members in the real constructor order. Address-qualified factories also work independently. Borrowed members and retained views obey their owner's lifetime. Disposal preflights all complete members, then releases them in reverse order. No whole KPlayer, pool materialization, player-capacity change, gameplay or database behavior is implied.

The actual state is compact: an unchanged existing KIndexNode representation plus a mutable symbolic vptr, 76 scalar backing bytes with two 64-bit knownness masks, an unchanged existing dual-sentinel list, and two separate payload objects with 896/1,028 backing bytes. The latter have explicit source-knownness flags, symbolic vptrs, and real executed-zero counters. Four native bytes at +6058-relative `[0x79c,0x7a0)` are unwritten and have no backing representation; observations remain unknown. Everything beyond each independently proved extent remains unknown. CLR zero-initialization never supplies source knownness.

A warmed local .NET 8 measurement of construction **and disposal** allocates 3,392 CLR bytes per cohort, excluding one-time static metadata and excluding test snapshots. This is neither retained size, peak memory, native sizeof, nor a full-Player/pool budget. Logical represented extents total 2,116 bytes; actual scalar/payload array elements total 2,000 bytes. Rich per-byte observations are allocated only on explicit diagnostic copy, never retained as the owned representation.

## Original-byte authority and complete normal paths

Authority is the decoder-verified ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `evidence/construction-contract.json` freezes every function's bytes/hash, source caller setup, all reached calls/stores/reads/branches, import/vtable relocation, byte facts, and independent cleanup paths. The bounded analyzer disassembles static bytes; it never executes native instructions. Numbers below count distinct reached functions, dynamic calls, store operations, and input-object reads. A memset counts as one exact-range store operation.

| Player offset | Real call | Normal functions/calls/stores/reads | Proved extent | Known/unknown |
|---|---|---|---|---|
| +5fa0 | `4d91b8 -> 4f3598` | 3 / 2 / 7 / 0 | 0x20 | 32 / 0 |
| +5fd0 | `4d91ca -> 517060` | 2 / 1 / 18 / 0 | 0x4c | 76 / 0 |
| +6028 | `4d91dc -> 4b9cfa` | 2 / 2 / 8 / 0 | 0x30 | 48 / 0 |
| +6058 | `4d91ee -> 4f283c` | 7 / 12 / 8 / 0 | 0x7a8 | 1956 / 4 |

These are footprints, not inferred sizeof values from neighbouring Player offsets. Constructors do not read incoming object fields. None reaches native allocation or free. Imported memset is a separate standard byte-write boundary, described below.

### +5fa0: KIndexEventNode

`4f35ab -> 4f24a4 -> 4b9cc6` constructs the exact already-proved KIndexNode/KNode state: null links at +8/+10, DWORD zeros at +18/+1c, KNode then KIndexNode symbolic virtual types. `4f35b4` loads GOT `1e8cce0`, relocation `_ZTV15KIndexEventNode` at `1c20d20`, then `4f35bf` writes its +16 address point `1c20d30` to offset zero. The name is proven by that original vtable symbol; the constructor API remains address-qualified. The existing KIndexNode factory is reused only after independent byte equality checks, with no shared edit.

Player constructor-unwind call `4da048 -> 4f35c4` proves cleanup. It writes event-node vptr, calls `4f3530` to write index-node vptr, then `4b9c6a` to write KNode vptr. All three deleting-condition flags are literal zero; native free branches are not entered. Cleanup closure: 3 functions / 2 calls / 3 stores / 0 reads. The wrapper's current symbolic vptr is actual mutable state; cleanup records values sampled from its three executed stores, not predicted final metadata. Existing constructor snapshots remain private.

### +5fd0: address-qualified scalar/null profile

`517060` sets RSI to zero before calling `517080` at `517078`. The helper writes that parameter to QWORD +0 and seventeen DWORD constants. Source write order is:

`+0=null; +8=0; +18=0; +20=0; +24=0; +28=0; +2c=0; +30=0; +34=0; +38=0; +40=0; +3c=0x8c9f; +c=0; +10=0; +1c=0xca8; +14=0; +44=0; +48=1`.

The callee can store an arbitrary second parameter without reading through it; this delivery exposes only the proven default-constructor call with RSI=0. No original class name is proven for this profile.

There is **no corresponding +5fd0 destructor in the audited Player constructor-unwind inventory**. This does not establish a trivial destructor or successful no-op. `sourceDestructorRecovered=false`, `freshCleanup=null`, and `CopySourceCleanupWrites()` returns null. Managed disposal is explicitly `NewDropOnlyNativeDestructorUnproved`: it clears and drops the NEW backing, with zero claimed source destructor stores. It does not invoke an initialization/reset helper under a destructor label.

### +6028: existing dual KNode sentinel state

Independent original bytes prove exact `4b9cfa` / `4b9cc6` reuse. Two actual nodes are owned; head.next is tail, tail.previous is head, and outward links are null. The NEW managed list budget is zero insertable nodes for this constructor-only prerequisite; it is unrelated to Player or NPC pool capacity. Raw mutable nodes/list are not publicly exposed.

Player unwind `4da029 -> 4be8c0` invokes `4b9c6a` on tail +18 before head +0. Closure: 2 functions / 2 calls / 2 symbolic-vptr stores / 0 reads. Source links are not cleared. The NEW fresh-state preflight rejects altered/nonfresh links before any cohort release; this intentionally narrower managed scope does not claim general nonfresh list destruction.

### +6058: KLifeSkillList and two owned byte payloads

The vtable relocations independently establish `_ZTV14KLifeSkillList` at `1c20d80`, `_ZTV20tagLifeSkillListInfo` at `1c20dc0`, and `_ZTV17tagRecipeListInfo` at `1c20da0`. Their symbolic address points are `1c20d90`, `1c20dd0`, and `1c20db0`. They are never process pointers or callable delegates.

Complete normal sequence:

1. `4f285a` writes root vptr
2. `4f2868 -> 68458c` at +8 writes life-info vptr at `6845a7`, then `6845b1 -> 6845b8`; its `6845d9 -> memset@44b268` zeros exactly root-relative `[0x10,0x390)`, 0x380 bytes
3. `4f287a -> 4f26e8` at +390 writes recipe-info vptr at `4f2703`, then `4f270d -> 4f2770`; `4f2791 -> memset@44b268` zeros exactly `[0x398,0x79c)`, 0x404 bytes
4. `4f2886 -> 4f27b6 -> 4f27e0` separately calls `6845b8` at +8 and `4f2770` at +390, executing both zero operations again on the same actual payload objects
5. Only after those calls, `4f27d2` stores owner null at +7a0

The constructor jumps over its native unwind block at `4f288b`; those unwind instructions are not part of the normal closure. Managed failures do not claim the original C++ EH routing. The separate public `Recovered_ResetPayloadsAt4f27e0()` executes the two data-only zero operations and preserves owner identity and unwritten padding. It implements the finite source helper, not life-skill gameplay or the later whole-Player reset/owner phase.

The memset PLT/GOT symbol is pinned in the contract. Its native body/provider ABI, native performance/global effects, allocation and exception behavior are not recovered. The adapter is explicitly NEW managed exact-range byte clearing. Repeated calls are executed even if the bytes were already zero. Tests poison both backing arrays between the first defaults and the repeated constructor reset, and again before a separately called reset; skipped clears therefore fail behavior tests.

Player unwind `4da00a -> 4f28d8` writes root vptr, calls recipe cleanup `4f2714` at +390, then life-info cleanup `4f268c` at +8. Closure: 3 functions / 2 calls / 3 stores / 0 reads. All literal deleting flags are zero; no free is reached. The source cleanup does not clear payload bytes or call data reset. Only afterwards does NEW disposal physically clear both managed arrays, set each payload view’s private backing reference to null, and drop the member’s payload-view references. A separate fixed count retains bounded size diagnostics. Retained views reject access and do not retain backing arrays. This releases references owned by this representation; it does not promise immediate CLR garbage collection or deallocation, and an independent reference obtained by a test can still retain the already-cleared array. Source cleanup and NEW backing release are separately reported.

## Failure/lifetime policy and verification

All managed allocation/failure/lifetime behavior is NEW. A CLR failure propagates as an exception and never returns a ready or partial cohort. Thirty-three injected source/publication boundaries are tested eight times each, with exact knownness prefixes, no publication, reverse release of completed predecessor members, and child cleanup only when the child constructor has completed. For a failed event-node construction, only the completed KIndexNode base receives its two-store cleanup. Failed KLifeSkillList construction releases completed recipe then life-info children; it never pretends the incomplete enclosing constructor completed. Backing arrays already obtained are actually cleared and their owning references removed regardless of source constructor completion. Tests retain both complete and partial payload views, then verify the private backing is null after disposal/failure.

Release is idempotent; borrowed members cannot destroy a live cohort; all complete members are preflighted before reverse release. Diagnostic arrays are defensive copies. Symbolic-vptr tests corrupt the actual current state before cleanup and check the actual writes. Partial-knownness tests distinguish CLR allocation from source initialization. No external callback or unknown successful callback is used.

Validation: 227,158 managed assertions; 19 static negative proofs; 8 nonzero incoming-memory patterns; 9 independently compiled behavioral mutants; unchanged CharacterConstruction 395,186 assertions and IntrusiveLists 1,492,014 assertions; serial default-project-reference .NET 8 Release build. The final whitelist-only fresh snapshot contains 36 files. See `evidence/validation.txt` for exact accepted commands/results. Full-server compilation and publication are parent integration checks, not inferred from this module. Bare parallel Restore previously failed with exit 1 and zero diagnostics in parent-reproduced earlier work; no parallel success or cause is claimed here. Builds use the explicitly accepted `-m:1` serialization and never overlap output directories.

## Remaining Player boundary

This cohort adds three previously unresolved initial prerequisites; +6028 was already a locally proved helper. The tracked unresolved initial positions decrease **39 -> 36**, not 39 -> 35. The final previously known helper position is now represented here; the full Player is still uncomposed. The original inventory still has 23 later local-call phases and 100 direct root stores not integrated into a complete Player constructor.

In particular, later `4d9848 -> 4f27b6` and `4d9862 -> 4f2798` at +6058, and `4d99f2 -> 5175f8` at +5fd0, remain separate whole-Player-order/precondition boundaries. A local fresh helper or reset implementation does not establish those later phases. Next real initial call is `4d9200 -> aaa044` at Player +6838. No pool materialization or large native-size CLR root is introduced.

## Reproduce

Set `GAME_DEV_ENV` to the authorized official .NET 8 SDK environment script and `ELF` to the verified static original ELF. Run from this slice root or the integrated repository:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_player_cohort_5fa0/verify_elf.py --elf "$ELF"
python -B tools/gs_player_cohort_5fa0/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerCohort5fa0/GsFoundation.PlayerCohort5fa0.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-cohort-5fa0/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5fa0.Tests.dll
python -B tools/gs_player_cohort_5fa0/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_cohort_5fa0/test_compiled_mutants.py --output runtime/mutants-fresh
python -B tools/gs_player_cohort_5fa0/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/isolated-fresh
```

The two output directories must not exist; neither tool deletes old runs. Static verification uses the pinned reader at `tools/gs_network/verify_elf.py`. Frozen unchanged dependencies are old/new SHA-equal; there are no shared source edits. The strict whitelist rejects extra files in the four delivery scopes. Integration verification should be stored outside those scopes.
