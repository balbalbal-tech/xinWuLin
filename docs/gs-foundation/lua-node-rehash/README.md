# Fixed table growth and complete35-record registration loop

A new explicit `Recovered_BaseRegistrationPrefix.NewWithFixedNodeRehash(...)` entry point completes the35 actual registration records, including the first table-node rehash and the pending tinsert continuation. It stops before the caller's next string-TValue push at `f96c02`. The existing constructor preserves its31-completed-record stop before rehash. Completing this registration loop is not completion of the base-library wrapper, VM, later libraries or KLua registry.

Baseline is published `81a288a6bb7af6432bc393a9adc8ed365c3fcbd9`. The fixed ELF is SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. This stage pins418 baseline files and ten whole before sources. Target and previous frozen stages are not modified. No original GS, Lua, registered native body, native allocator/free, EH or GC is executed. Nearby disassembler labels are not asserted to be original function names.

## Source capacity and publication order

The source `f8f819` counts old nodes whose VALUE type at+10 is not1; it does not count occupied keys. At the actual tinsert boundary there are32 keys but31 nonnil values. Old slot2 contains the pending tinsert key and its original nil value. Since32−32/4=24≤31, `f8f8e2` passes the exact count64 to `f8f587`.

The source also contains same-capacity and shrink choices, but this candidate admits only the proved32→64 growth domain. It does not use fresh-table strict-upward rounding: `NewBeginFresh(64)` would create another Table with128 nodes and would be wrong here.

The actual sequence is:

1. Preserve the same Table header, actual old32-node object and old size
2. Allocate separate64-node backing for source `f8f5da`, whose native requested size is64×40=2560 bytes
3. Publish the new actual `Table.Nodes` at `f8f5e6`; header size is still32 and firstfree still points into the old nodes
4. Initialize each new node in original order: value.type=1, key.type=1, next=null; untouched payload/padding remains unknown
5. At `f8f6a4`, add only40×(64−32)=1280 to the same source+b0 counter
6. Write header size64 at `f8f6b5`, then the actual new firstfree63 at `f8f6dd`

The operation exposes these real intermediate source states through a NEW owner-held staged receipt. It does not publish a replacement Table, reset the global context or change the allocation root/table count.

## Two call layers, two value sources

`PlaceKeyAtF8f9bc` is the finite key-placement layer. It reads actual keys/links, performs proved nil-main insertion, chain insertion, relocation and firstfree scanning, and returns the actual value position. It does not read a stack TValue, write the incoming value or pop. Its key view carries the actual first-word backing/knownness and interned string identity; old-key padding is preserved.

Rehash visits old node indices0→31 in source order. It skips only value=nil, so it skips old slot2. For every other old row it:

- Places that old row's key into the current new array at `f8f97e`
- Copies the actual old value's first8 bytes and knownness at `f8f98b`
- Copies the actual old value reference word, knownness and held closure identity at `f8f992`
- Advances the source old-index counter only after that row is complete

The old next word is not copied into the new array. New links follow actual64-slot key placement. Each old closure retains its own identity; the pending stack closure is never substituted for the31 old values.

After all32 old slots have been visited, `f8f9b5` releases the actual old node block. Old node positions/views then become invalid. Their diagnostic shape and release flag remain readable, but byte/position operations reject them. Held string and closure objects survive in their respective owners and in the new table. Historical entry receipts are not silently retargeted to new positions.

On return to the outer setter, `f8fb91` retries the original caller's still-live key. Tinsert lands in new slot59. Only after this key-placement return does the global wrapper reread the same stack, perform the single `f92d49`/`f92d50` copy of the pending closure, and allow the captured-top pop. This is separate from old-value reinsertion. No arbitrary Ready token or callback bypasses the owner-held scope.

After records32..34 (tremove, usepack, curpack), the final default10000 state is35 registered keys/values in64 nodes, firstfree57,53 strings,36 closures, top0 and source+b0=168120. Auxiliary+e8 remains−1 and the earlier cold threshold is unchanged. The next original wrapper action pushes the literal `Lua 4.0` and later assigns `_VERSION`; that string-TValue path remains unimplemented.

## Actual held buffers and NEW budgets

The old and new node blocks coexist until source old-block release. Source net+1280 is not the allocation budget.

The normal peak budget charge is10080 bytes for the explicitly counted Table header/raw/knownness arrays and key/value-reference/link slots:8160 for held header/raw/knownness backing across the old/new global arrays and the existing reference table, plus640 old metadata and1280 new metadata. This is a NEW tracked-backing charge, not measured total CLR allocation peak or original GS heap size. Diagnostic receipt/trace buffers, object/array headers, JIT and other runtime costs are outside this figure. Receipt/trace capacities are fixed and front-loaded; unmeasured runtime costs remain unknown.

The existing raw/knownness owner budget checks both blocks, and the new rehash peak limit checks counted raw backing plus live metadata as allocations occur. Existing separate reference/link limits remain active. The constructor's historical limits and behavior stay unchanged; only the new explicit factory accepts the additional peak limit.

The owner retains detached old-node metadata in its live accounting while the Table points to new nodes. New cold accounting adds that actual detached metadata; it does not change cold source stores or source+b0 charges. At successful source release, old raw backing and old metadata actually disappear. On an incomplete operation, both live blocks remain owner-held until NEW disposal.

## Failure prefixes and gates

- Node-count, raw-backing or initial peak rejection leaves the old32-node Table and the already written tinsert key prefix intact
- A reference budget can fail after new pointer publication, initialization, net1280 source charge, size64 and firstfree63, before any old key is reinserted
- A new-link budget or peak limit one byte below10080 can fail after17 old values were copied, retaining both old and partial new arrays
- Unknown later old value type retains earlier copied rows
- A released/unavailable old value reference can stop after the real new key and first value word were written, before the reference word; no closure or nil payload is invented

An owner-held stopped receipt is terminal. It blocks ordinary owner-dependent mutation paths. Internal reinsertion requires that exact pending receipt, the same current Table/new Nodes, and the actual current old-row key view. Same-capacity, shrink and nested rehash are explicit unsupported boundaries.

Two narrowly reviewed public gates close otherwise reachable interleavings: `Recovered_GlobalPopAtF8626f` rejects pending rehash before its top store; `Recovered_ContextArrayOwner.NewBeginAtF86a67` rejects before publishing an array or changing selection/count. Tests verify unchanged stack, context-array identity, current context, d8/d4/e8, table count, strings and source counter on these rejected calls. Existing public table push, closure push, fresh-table creation, intern and node-setter gates use the same owner pending state. This is a bounded single-thread ownership rule, not synchronization or a claim that every unrelated fragment API is globally locked.

NEW owner disposal releases any detached old/new block, then its ordinary table list releases the current published block. Repeated aggregate cleanup is safe. It never rolls back source+b0 or falsely marks the original old-block free as reached. Borrowed strings, closures, stack and context retain their existing aggregate cleanup order. Prefix disposal only drops adapter references; it cannot erase the owner-held pending operation.

## Fixed shared scope and verification

Eight planned shared files cover the allocator owner hook, owner pending gate, new global wrapper, outcomes, fixed35 function mapping, explicit new prefix entry and detached-metadata accounting. Two additional approved single-condition changes cover the public pop and context-admission gates. The exact ten paths and before hashes are in `shared-plan.json`; complete before snapshots and unique reversible changed blocks are retained. Two new partials implement key placement and owner-held rehash. The old global setter, relocation primitive, project files and historical tests remain unchanged.

Run `tests/GsFoundation.LuaNodeRehash/run-tests.sh` with fixed `GS_ELF`, an exact before or reviewed after `GS_FOUNDATION_REPO`, and optionally `DOTNET`. In the recovery environment, source the official shared tool environment and set `DOTNET_GCHeapHardLimit=0x20000000` and `DOTNET_PROCESSOR_COUNT=2`. Builds are serial Release and disable shared compilation.

The bounded runner executes the new suite/default reference graph and relevant original before/current suites, including the preserved31-entry API. Their original JSON outputs must remain byte-identical. It runs an independent complete32/64-slot model with actual closure ordinals, source-count arithmetic, capacity choice, old-index reinsertion, field publication and old-view lifetime. Source evidence is regenerated exactly. Historical recursive matrices and copied bin/obj trees are not used.

Final measured coverage in `evidence/acceptance-summary.json` is143 scenarios/7027 managed checks,20510 independent source/model checks,47 compatibility checks and14 clean Release builds. Six original suites produce15 byte-identical before/current JSON files, including the unchanged116-scenario31-entry API suite. Native/Lua execution, complete base-library opening, full-server, Debug and gameplay acceptance are separate claims and are not inferred from these tests.
