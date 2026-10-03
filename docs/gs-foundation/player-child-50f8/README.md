# Player +0x50f8: owned fresh tree member

## Functional slice

The real source-order call is `0x4d90e0 -> 0x4f3438`, with Player+0x50f8 in RDI. Its full normal path only constructs a tree header at member-relative +0x18, through variant entry `0x4f40ba`. Seven local functions make six calls and perform nine stores, with no previous object-state reads or native allocation/import calls.

The independently decoded chain is `4f3438 -> 4f40ba -> 4f6558 -> 4f9c5e -> {4fce2a -> 4fe8ca, 4fce44}`. Its nine ordered effects, including the two self-links and repeated zero stores, exactly match the already proved 0x4f3ebe tree representation after placement normalization. `Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe` is reused unchanged; the source-call metadata still records the actual 0x4f40ba variant. No claim is made that the original program called 0x4f3ebe here, or that matching template names alone prove equivalence.

`Recovered_PlayerChild50f8` actually owns this fresh tree/sentinel. It derives observations from typed fields, rather than storing a per-byte state array. Source type/name and native sizeof are unproved. The represented write extent ends at relative 0x48 and is not inferred from the next member's placement.

- 20 scalar bytes are known: color DWORD at +0x20, null root at +0x28, zero count at +0x40
- 16 bytes carry symbolic self-link identities at +0x30 and +0x38, each referring to this header's +0x20; no native pointer bytes are invented
- 36 bytes inside the extent remain unknown, including the member prefix and tree padding
- Relative +0x48, the later owner field, is still unknown and outside this constructor's represented extent

Two instances own distinct headers/sentinels. Observation and source-history arrays are defensive copies generated on demand. Historical summaries are bounded, and no dense native-sized Player buffer is allocated.

## Fresh cleanup and NEW managed lifetime

Cleanup entry 0x4f3456 adds +0x18 and calls 0x4f341e. The complete fresh path reaches eight functions with seven calls, one read (null root at relative +0x28) and no object writes. The chain includes 4f40ee, 4f65f6, 4f658c, 4f40d4, 4f6572 and call-free leaf 4f9cea. The null root bypasses nonempty tree erase; no external resource operation is reached.

The managed `Dispose` validates fresh owned invariants before applying that fresh-only cleanup and dropping its owned reference. Nonfresh state throws before changing lifetime/history. Disposal is idempotent. Live observations and tree acquisition after disposal throw; a previously acquired immutable tree-header object retains construction facts only and is not a lifetime/admission token. Historical source summaries remain available after disposal.

Managed allocation/lifetime is explicitly NEW. Internal deterministic tests fail before tree creation and after the tree completes but before publication; only the completed tree receives fresh cleanup, and no partially initialized object is returned. Failure cleanup is not reported as a recovered native EH route. Callers must serialize use/disposal. Original exception routing and nonfresh cleanup remain unimplemented; there is no successful unknown callback.

## Separate later initializer

Player later calls `0x4d95c6 -> 0x9c1fac` on this member with Player identity as the second argument. The bounded bytes show a 0x14-byte memset, a DWORD zero at +0x14 and the second-argument pointer copied to +0x48. It does not construct the tree. This slice records that boundary but does not initialize those fields or invent a Player owner/default. Its future implementation can be a separate operation on this same owned member after source-order preconditions are established.

The next initial member call is `0x4d90f2 -> 0x54180c`, Player+0x5148.

## Whole-Player frontier, not a readiness percentage

The pinned root inventory has 61 initial base/member calls and 29 later calls, plus 100 direct root stores. `player-frontier.json` records every direct call and verifies all 90 call bytes/targets against the original ELF. Its delivery classifications are local-prerequisite availability, not proof that those effects have already been composed into a complete Player.

After this slice:

- The first ten initial call positions have available local prerequisites: Core, tree +0x70, +0xc0, +0x1a0, +0x268, +0x2e0, NEW string +0x350, +0x35c, +0x3a8 and this +0x50f8. The string uses the explicitly approved NEW semantic profile; its native body remains unresolved
- Among the remaining 51 initial call positions, three have already proved exact helpers available: #20, 0x4f24a4 at +0x5f48 (KIndexNode), and #21/#24, 0x4b9cfa at +0x5f70/+0x6028 (dual-sentinel list). They still need integration at those Player positions
- Therefore 48 initial member positions, each with a distinct target entry, still require closure. This is a concrete remaining frontier, not an estimate of transitive work
- The later phase contains five identified memset footprints, one NEW empty-string assignment, and 23 local call sites whose later-Player effects/preconditions are not yet composed. Some local pieces already exist, such as the fresh +0xc0 reset, but intervening calls mean their required state cannot be assumed
- The 100 direct root stores remain source evidence, not a finished final-state model. Global ordering, failure handling and complete Player composition are still pending

The directly visible external sites comprise default string construction, later string assignment and five memsets. This does not count unknown transitive allocator, standard-library, process-global or resource rules inside the unclosed members. There is no basis to say Player is close to complete merely because several small leaves are done.

### Bounded next plan

A useful next pass can inspect the next three contiguous unseen roots (+0x5148 -> 0x54180c, +0x51c8 -> 0x80133c, +0x52d8 -> 0x868254), identify exact normal helper closures, and combine a small independently proved cohort where effects/resources permit. This is a candidate bound, not a claim they already share semantics. Equal names, template resemblance or adjacent offsets are insufficient; each caller, complete reached path, reads, stores, resource/failure boundaries and cleanup must have independent byte evidence. Previously proved exact helpers should be reused when reached rather than mechanically creating 48 one-member copies/commits.

Later owner/reset operations for already represented members should be kept visible as finite integration gates, rather than hidden behind a fabricated whole-Player ready flag.

### Storage and pool budget before composition

The source array stride 0x92e90 remains logical layout evidence; it is not C# sizeof, retained CLR heap size or permission to allocate 299 complete managed Players in one block.

Future full state should own typed members and compact uniform scalar backing. Knownness can be implicit in a proved member profile or represented by sparse intervals/compact masks; a giant recordstruct array for every source byte would amplify CLR overhead unnecessarily. Symbolic references remain typed identities. Source histories should use bounded per-operation/per-template summaries rather than duplicate long expanded traces for every Player.

Before enabling any pool materialization, measure actual CLR retained/peak allocation for the chosen representation, define an explicit managed object/byte budget, and test bounded failure/cleanup. Logical native bytes, managed backing bytes and object/metadata overhead must be reported separately. Current validated slices remain unchanged; this is the composition design constraint for subsequent work.

## Reproduce

Pinned ELF SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

The static proof reuses the pinned previously published bounded analyzer while independently decoding every new function and comparison baseline. Constructor/cleanup shape, changed write locations/values, symbolic links, unknown/null read preconditions and two incoming-byte patterns are tested. C# tests check actual state/identity, every represented byte, full call/write maps, guards, copies, lifecycle and NEW allocation-boundary failures. The unchanged CharacterConstruction regression is rerun.

Use the already authorized official .NET 8 SDK. Default project references and the agreed explicit serial `-m:1` mode are used; no dependency-root override. Bare parallel build support is not claimed because prior foundation work recorded an unexplained parallel Restore exit 1.

```sh
source "$GAME_DEV_ENV"
"$DOTNET" build tests/GsFoundation.PlayerChild50f8/GsFoundation.PlayerChild50f8.Tests.csproj -c Release -m:1
"$DOTNET" run --project tests/GsFoundation.PlayerChild50f8/GsFoundation.PlayerChild50f8.Tests.csproj -c Release --no-build
"$DOTNET" build tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj -c Release -m:1
"$DOTNET" run --project tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj -c Release --no-build
python -B tools/gs_player_child_50f8/verify_elf.py --elf "$GS_ELF"
python -B tools/gs_player_child_50f8/test_static_contract.py --elf "$GS_ELF"
python -B tools/gs_player_child_50f8/summarize_player_frontier.py --elf "$GS_ELF"
python -B tools/gs_player_child_50f8/check_whitelist.py --published-root "$TARGET"
python -B tools/gs_player_child_50f8/prepare_isolated_validation.py --published-root "$TARGET" --output runtime/a-new-empty-validation-directory
```

Fresh snapshots require a new runtime directory; none is deleted automatically. Integration-verification documents belong outside this strict slice subtree. No original GS/native/Lua execution, database data or shared-file mutation is part of this delivery.
