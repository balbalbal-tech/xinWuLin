# GS Lua base opening tail: actual string TValue prefix

This stage continues the same actual cold receiver after the explicit 35-entry registration loop. It pushes the original `Lua 4.0` string, assigns it to `_VERSION`, performs the source captured-top pop, then pushes `foreachvar`. It stops before `f96b99`, which requires a new single-upvalue closure. No original/native/Lua function body is executable in this recovery.

The older default 31-entry boundary and explicit 35-entry API keep their original behavior. The new `Recovered_BaseOpenTailPrefix` borrows the actual startup and its matching completed 35-entry prefix. A completed prefix from another receiver, a disposed prefix, or an incomplete cold/registration owner cannot manufacture admission. Disposal of the tail drops its receipts only; the cold owners retain the actual source effects and release their backing.

## Static source contract

The fixed ELF SHA-256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The witness file includes mapped bytes, disassembly, the original 35 records, the two version literals, and all four compatibility-name records.

1. `f96c02 -> f85aec` receives non-null bytes at `15805a0`: `4c756120342e3000`. `strlen` supplies length 7, then `f85a6a` captures the current top at `f85a83`, calls the actual shared string intern at `f85a98`, writes that captured slot's payload at `f85a9d`, rereads current top and writes tag 3 at `f85aa8`, compares top/limit, and advances top at `f85ae2` only after a normal stack check.
2. `f96c15 -> f86223` captures top at `f86237`, interns the bytes at `15805a8`, `5f56455253494f4e00`, then executes the real same-context lookup and null tag-method checks. Cold `e8=-1` remains -1 and takes the source signed `<=0` branch.
3. `_VERSION` hashes to `0xbee8470f2cb`. In the actual 64-node result of registration, its main slot 11 holds `globals` and firstfree is 57. Pure key placement inserts into slot 57, links `11 -> 57`, and scans firstfree to 56. Positions are actual views into the same owned Nodes array, not invented native addresses.
4. `f92d49` writes the first value word from the actual stack. The following payload read/store at `f92d4c/f92d50` carries the actual interned string object. It clears the previous closure sidecar only at the payload store. If the payload is unavailable or belongs to another owner, the first word remains written and the old payload remains intact. The direct existing-slot branch preserves the corresponding `f92cd4/f92cdb` order.
5. `f8626f` pops once, using the captured top. `f96c21 -> f96b4b` then pushes the first original name `foreachvar` from `158044b`. Execution stops before `f96b99` calls `f85b35(nup=1, fn=f96b0c)`.

The compatibility-name table contains `foreachvar`, `nextvar`, `rawgetglobal`, and `rawsetglobal`. Its unused `+8` old function addresses are evidence, not the new closure targets. This loop always supplies `f96b0c`; its body is not run. Implementing that next call requires 48-byte closure backing, source top-minus-one, the two real upvalue word copies into closure `+20/+28`, stack replacement, and final function/kind stores. This stage does not implement it or claim that the base opener returned. The later host calls to `f993bb`, `f9bd8f`, and `f99c36` remain unreached.

## Actual ownership and bounded memory

Strings continue to belong to the existing bucket owner. Stack string payloads use an actual `Recovered_StringAtF8ed61?[]` of stack Capacity slots. Node string values use a separate actual array of Nodes.Count slots. These preserve object identity and distinguish string values from closure values; no closure placeholder, dictionary reconstruction, numeric pointer token, or native address is used.

The NEW budgets charge stack Capacity × 8 and node Count × 8 bytes for these held reference slots on the supported 64-bit runtime. At raw startup argument 10000, those charges are 80,480 and 512. Shared cell flags and existing table/closure reference arrays keep their existing accounting. New string bodies and byte evidence continue through the existing string owner. The actual cold aggregate includes the new arrays exactly once and reaches zero when disposed, including failed/pending prefixes.

These amounts describe tracked backing and reference-slot budget charges. CLR object/array headers, diagnostic result/trace objects, runtime overhead, and JIT cost are not measured. They are not total CLR allocation peaks or original GS heap sizes. Source `b0` is separate: the three new strings contribute `44 + 45 + 47 = 136`; no source charge is invented for NEW reference arrays.

For raw argument 10000, normal end state is strings 56, closures 36, top 1, size 64, firstfree 56, and `b0=168256`. Node 57 holds the `_VERSION` key and the actual `Lua 4.0` string value. Stack cell 0 holds the actual `foreachvar` string. The original 35 closure identities remain owned and unchanged.

## Boundaries and validation

Tests cover the normal path at raw arguments 0, 1, and 10000; all 64 node positions and prior identities; exact reference budget boundaries; string-count stops before each of the three new interns; real string-bucket growth failures at each of those positions; successful existing intern and bucket growth; string/closure/table payload replacement; source-word copying with unknown padding; failed second-word reads preserving the first-word prefix; full-stack error prefixes; same/foreign owners; borrowed-owner disposal and final aggregate cleanup.

Existing relocation and rehash remain restricted to their proved closure-value domains. A resident string at a displaced node stops before the predecessor store at `f8faae`. A string in an old rehash row stops at `f8f96c`, after the already-reached new-node allocation/publication/initialization/accounting prefix, before placing that row's key. Existing owned string values are never copied through the closure sidecar. The tests exercise both real states and subsequent owner cleanup.

Only the six existing files listed in `shared-plan.json` change. Their complete before bytes live under `baseline/`; the pinned compatibility manifest carries six reversible deltas. `Recovered_StringValue.cs` and `Recovered_BaseOpenTail.cs` are the two new production partial/prefix files. No target or previously frozen stage is modified by this stage.

The bounded acceptance runner rebuilds this new suite and six affected suites on before/current source trees: StackTablePush, StartupClosure, TableNodes, ColdStartup, NodeRelocation, and NodeRehash. It compares the existing emitted JSON bytes, checks the independent ELF/64-node model, regenerates static evidence, verifies exact reversible import, then builds the new suite through default project references. It does not recursively rerun historical matrices or build the whole server. Results in `evidence/acceptance-summary.json` describe the actual run.

Run from the stage root after loading the official environment:

```sh
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_FOUNDATION_REPO="$PWD/../../target"
export GS_ELF="$PWD/../../analysis-inputs/SO2GameSvrD.decoder-verified.elf"
sha256sum -c docs/gs-foundation/lua-base-open-tail/SHA256SUMS
bash tests/GsFoundation.LuaBaseOpenTail/run-tests.sh
```

Final staged acceptance: 41 managed scenarios / 1,352 checks; 7,422 independent source/graph checks; 35 compatibility checks; 14 clean Release builds; six old suites with 15 byte-identical JSON outputs. The previous rehash source model also passed its 20,510 checks against the exact before sources. No Debug or full-server build is claimed by this stage.
