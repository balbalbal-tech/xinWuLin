# GS Lua base compatibility loop: single string upvalues

This stage completes the four actual compatibility-name registrations in `f96b4b`, using the same cold receiver and real `foreachvar` string already held at the previous `f96b99` boundary. It follows both source returns, `f96bcf` and `f96c27`, and stops before host `f67f8c -> f993bb`. The next library, its eleven-entry table, and its later initialization remain outside this stage. Original GS/native/Lua code is never run, and registered function identities are non-executable data.

Only two existing production files change: `Recovered_StartupClosure.cs` and `Recovered_BaseOpenTail.cs`. Their exact before bytes and SHA values are pinned in `shared-plan.json`, the baseline directory, and the reversible compatibility manifest. Two new sources contain the fixed one-upvalue producer/value-copy layer and the four-entry continuation. The older 31-entry, explicit 35-entry, and string-tail entry points retain their own stop points and behavior. Their original `Capture` remains restricted to zero-upvalue closures.

## Original source order

For every compatibility name, `f96b99` supplies `nup=1` and the fixed function address `f96b0c`. It never loads the unused old function address at record `+8`. The four record names at `1c1dd40` are `foreachvar`, `nextvar`, `rawgetglobal`, and `rawsetglobal`.

`f89ce4(1)` computes `(1 + 2) * 16 = 48` and calls the allocator at `f89d14` with a null old pointer. The recovered object directly allocates 48-byte raw and knownness arrays; it is not a zero-upvalue object padded or resized afterward. The original stores follow in order:

1. `f89d29`: next points to the actual previous owned closure
2. `f89d35`: receiver `+48` publishes the new head
3. `f89d41`: mark points to the new object itself
4. `f89d4e`: upvalue count WORD becomes 1
5. `f89d68`: source `b0` adds 48
6. `f923ef`: actual stack top decreases by one cell
7. The source post-decrement loop changes its local count from 1 to 0 before its single iteration. `f9241e` copies the first actual stack TValue word into closure `+20`; `f92426` copies its actual string reference into closure `+28`
8. `f92445` overwrites the stack payload with the closure, dropping only the old stack string reference; `f92450` writes tag 5
9. After the actual top/limit check, `f9248a` advances top
10. Only after `f923ae` returns normally does `f924c8` set the fixed `f96b0c` identity and `f924cf` set kind 1

The closure's upvalue retains the original owned string identity after the stack slot is overwritten. Unknown padding travels with its raw bytes and remains unknown. A failed payload read at `f92422` retains the published/charged object, decremented top, and already-copied first word. It does not fabricate the second word, stack closure store, normal return, function, or kind. Stack-overflow prefixes likewise preserve their actual stores and leave wrapper fields unknown.

## Four real global assignments

Each completed one-upvalue closure passes through actual name interning, context-0 lookup, the source signed `e8 <= 0` branch, the real null tag-method check, pure key placement, the two global value-word stores, and captured-top pop. The name intern returns the same object held by that closure's upvalue. The first name is reused from the previous completed tail; only the remaining three names are pushed by this continuation.

The independent array model yields these actual placements:

| Name | New value slot | Existing closure moved | Predecessor repair | New firstfree |
| --- | ---: | --- | --- | ---: |
| foreachvar | 61 | settagmethod 61 -> 56 | 6 -> 56 | 53 |
| nextvar | 56 | settagmethod 56 -> 53 | 6 -> 53 | 51 |
| rawgetglobal | 58 | curpack 58 -> 51 | 9 -> 51 | 50 |
| rawsetglobal | 35 | none | none | 50 |

All three moved values are already-supported zero-upvalue closure references. Existing relocation/rehash are not broadened. `_VERSION` remains a real string value at node 57 and is not relocated. Each of the four new closures is a distinct object with the same function identity and a different actual name string upvalue. The fourth loop increment fails the `i <= 3` test, returns at `f96bcf`, and then returns from the base opener at `f96c27`.

## Backing and lifetime

Each new closure owns 48 raw bytes, 48 knownness bytes, and an actual one-slot string-reference array charged at 8 bytes on the supported 64-bit runtime. The NEW tracked charge is therefore 104 per object; the source allocation/accounting remains exactly 48. The owner sums the actual held object backing, including mixed 32-byte and 48-byte objects. Existing zero-upvalue budgets and disposal retain their earlier results.

At startup argument 10000, the completed base state is strings 59, closures 40, top 0, size 64, firstfree 50, and `b0=168590`. From the preceding tail, source accounting grows by `4*48 + 44 + 49 + 49 = 334`. NEW tracked backing grows by `4*104 + 2*(44+49+49) = 700`. These are backing/reference-slot budget charges. Object/array headers, diagnostic receipts/traces, JIT/runtime costs, and total CLR/native heap size are not measured.

Closure-owner disposal releases its raw/knownness/upvalue-reference arrays, without releasing bucket-owned strings. Strings remain live when the stack or closure owner is disposed first. Cold aggregate disposal later releases the actual remaining owners. Prefix disposal only drops its borrowed references and receipts; no source effect is rolled back. Failed allocation, upvalue-copy, lookup, relocation, firstfree-scan, value-copy, and bucket-resize prefixes retain reached effects until real owner cleanup.

## Verification

The new managed tests use the real cold, 35-entry, and string-tail producers. They cover raw arguments 0/1/10000, each held-closure and 104-byte backing budget boundary, per-name string limits, placement budgets, failed upvalue/global second-word reads, unknown raw padding, existing node relocation and scan failures, real pending bucket growth, earlier/later owner disposal, and the unchanged old zero-upvalue Capture rejection.

The independent ELF model checks the fixed allocator arithmetic and stores, the actual call targets, all four original records and strings, all 64 node slots across normal/failure vectors, source accounting, firstfree, loop receipts, and both actual returns. Static evidence regeneration must be byte-identical. Before/current runs cover StartupClosure, TableNodes, ColdStartup, NodeRehash, and BaseOpenTail, with existing JSON outputs compared byte-for-byte. No recursive historic matrices, Debug run, or full-server build is claimed by this stage.

From the stage root:

```sh
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_FOUNDATION_REPO="$PWD/../../target"
export GS_ELF="$PWD/../../analysis-inputs/SO2GameSvrD.decoder-verified.elf"
sha256sum -c docs/gs-foundation/lua-base-compatibility-loop/SHA256SUMS
bash tests/GsFoundation.LuaBaseCompatibility/run-tests.sh
```

Final staged acceptance: 45 managed scenarios / 383 checks; 11,552 independent source/graph checks; 23 exact compatibility checks; 12 clean Release builds; five affected before/current suites with 12 byte-identical JSON outputs. The prior string-tail source model also passed 7,422 checks against the exact before sources.
