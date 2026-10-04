# Actual string-node chains through the first relocation boundary

The recovered base-registration prefix now completes the first22 actual entries of the35-record GS table. It begins entry22 (`settag`, the23rd record), retains its actual pushed closure and interned key, and stops before the first required displaced-node relocation at `f8fa8a`. This extends the preceding eight-completed-entry boundary; its changed output is intentional and is not described as unchanged compatibility.

Baseline is published commit `27e9320a459b827e42f0acf8f393ad4ba6470b72`. The fixed ELF is SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All346 baseline dependency files are pinned. This staged work does not edit target or the preceding frozen stage. Original GS, Lua, registered native functions, scripts, EH and GC are never executed. Disassembler labels near addresses are not asserted to be recovered names.

## Same owned nodes, actual source order

The receiver, global context0,32-node table, string owner, closure chain and stack are the actual objects produced by the accepted cold initializer. Selection+d8 stays0, auxiliary+e8 stays−1 and the signed `jle` at `f929fd` remains the actual branch. Source+b0 and the earlier threshold remain owned by that receiver. All inserted function identities remain data.

The string lookup reads type at node+0, compares the actual interned string identity at+8, then follows actual+20 links at `f8f32c` until a hit or a source-null tail. It returns the actual found node's value position, which need not be the hash main slot. A bounded NEW corrupt-cycle check returns an explicit unsupported result; it does not manufacture a nil miss.

`Recovered_WriteChainClosureAtF8f9bc` is an internal finite string-key/closure-value setter used by the fixed registration path. The older public bounded setter retains its prior unsupported-collision/firstfree-scan contract. Both that setter's existing-hit write and `Recovered_CopyExistingClosureAtF92cc2` now use the actual lookup-returned slot, verifying the captured position before direct copy.

For an absent key whose main position is occupied:

1. Read actual table+10 firstfree at `f8fa53` and validate the same held node storage. Only positions in that same array may replace source unsigned pointer ordering with index ordering; no native addresses are made up.
2. If main≤firstfree, source `jbe` at `f8fa63` selects inline insertion. If main>firstfree, execute the string branch of `f8f0dc` for the resident key and compare its actual hash main with the current node. A resident in its own main slot also reaches inline insertion. A displaced resident stops before `f8fa8a`; predecessor traversal and relocation writes are not implemented.
3. Front-load the required bounded NEW link metadata, then copy main.next to free.next at `f8fafa` and write the actual free position into main.next at `f8fb06`. The prior tail may be null or an actual same-storage node.
4. Copy the actual key into the chosen destination at `f8fb1d`/`f8fb24`. Node padding remains unknown; reference words remain symbolic held identities.
5. Read firstfree's actual key type AFTER key publication. While occupied, compare with actual node0 and decrement the held firstfree by one40-byte node at `f8fb65`. Stop normally at a nil key. Unknown state stops with preceding writes/decrements retained. Reaching occupied node0 stops before table rehash at `f8fb7a`.
6. Only normal setter completion rereads the actual stack and copies the closure TValue at `f92d49`/`f92d50`. The caller then pops to captured top−16 and increments the original registration counter.

A nil-main insertion uses the same actual post-key firstfree scan. Existing-key copy does not write a key, links or firstfree. Required allocations do not occur after the first link/key source store; compiled IL ordering is checked. Source stack reread is checked separately from NEW pre-admission capture.

## Actual registration frontier

The first six collision insertions are:

| Record index | Name | Main | Destination | Firstfree afterward |
|---:|---|---:|---:|---:|
| 8 | foreach | 22 | 31 | 30 |
| 10 | gcinfo | 16 | 30 | 29 |
| 12 | gettagmethod | 22 | 29 | 28 |
| 14 | newtag | 6 | 28 | 27 |
| 20 | rawsettable | 0 | 27 | 26 |
| 21 | setglobal | 20 | 26 | 25 |

In particular, inserting gettagmethod copies the existing foreach tail: the actual chain becomes22→29→31. Registration lookup traverses those real links before later writes. Entry14 newtag also executes the already recovered string-bucket growth32→64; this is distinct from unimplemented table-node rehash. Growth failure leaves the actual inserted string, count and closure prefix intact and prevents any subsequent node write.

Next, settag hashes to27. Node27 contains rawsettable, whose actual main position is0. Since27>firstfree25, the source recomputes that resident main and reaches the unsupported relocation branch. No link, key, value or firstfree write occurs for settag, and it is neither popped nor counted complete. The next record is not attempted.

With the default raw stack argument10000, the retained state is22 completed entries,41 strings,24 closures, string buckets64, firstfree25, stack top1 and source+b0=165935. The source increase from completed cold startup is1976:736 for23 closures,984 for22 newly interned names and256 for actual bucket growth. Link metadata contributes zero to source+b0. `_ERRORMESSAGE` remains the sole existing-key replacement, and its original error-reporter closure stays held. Rawget/rawgettable share fixed function identity f957bc; rawset/rawsettable share f95807, while each registration owns its own closure object.

## NEW ownership and failure policy

Links use an optional `int[Count]` attached to the actual `Recovered_TableNodes`, plus the existing eight-byte source-knownness field. Each known nonnull observation returns a position in that exact node storage; the integers are not raw address bytes. The32-node global table owns128 additional backing bytes once its first chain is published. Null and unknown remain distinct. A separate finite link budget is checked before the first link store.

The cold aggregate's NEW backing count includes the actual link array. Its established node cleanup releases link backing before borrowed strings and closures. No cold initialization body, original source accounting, original allocation size, or disposal order is changed. Prefix disposal drops only adapter references; the real cold owner retains and eventually releases all actual table, string, closure, stack, context and pending-operation resources. Existing one-shot claims remain after adapter disposal.

Link-budget failure retains the preceding actual push/intern but changes no links. Post-key scan failure retains links, key writes and every reached firstfree decrement without copying a value or popping. A pending string grow continues to block both ordinary and direct existing-value writes. Early disposal and managed exceptions follow the already explicit NEW terminal policy. Same-thread exclusive access is required; corruption tests using reflection are guard fixtures, not claimed source producers or concurrency certification.

The implementation still excludes displaced-node predecessor search/copy, table-node rehash, remaining records23..34, `_VERSION`, compatibility upvalue closures, later libraries, KLua registry/host setup, registered function bodies, original EH and GC. `OriginalLoopReturnedNormally` stays false.

## Shared changes and reproducible verification

Exactly six existing production files change:

- TableNodeStrings: append outcomes/receipts, read actual chains, use the returned existing-hit slot, and hook actual link cleanup
- StartupClosure: append the12 additional unique fixed function identities, preserving earlier ordinals
- BaseClosure: map23 original records, including the two shared-address aliases, and admit those proved identities
- BaseRegistration: fixed23-entry receipt capacity, new finite link budget, new internal writer and terminal relocation result
- BaseValueCopy: verify and copy the actual captured chain-hit slot
- ColdStartup: add actual link backing to its NEW byte count only

One new partial file, NodeChains, implements typed link storage, bounded lookup and the proved setter branch. FreshTable's source code, project references, original startup flow, and historical tests/manifests remain unchanged. Whole before snapshots and a unique reversible changed block for each of the six files are recorded; reversing them must recover each entire pinned file exactly.

Run `tests/GsFoundation.LuaNodeChains/run-tests.sh` with `GS_ELF` and an exact before or reviewed after `GS_FOUNDATION_REPO`. `DOTNET` selects the .NET8 executable. For the constrained recovery environment, source the official shared tool environment and export `DOTNET_GCHeapHardLimit=0x20000000` and `DOTNET_PROCESSOR_COUNT=2`. Builds are serial Release with shared compilation disabled. Runtime source snapshots contain no copied bin/obj trees.

The bounded runner executes the new88-scenario suite and default reference graph; original startup-closure, table-node and cold-startup suites against before/current; and the original eight-entry base suite on the exact before graph. Those three unchanged suites' seven JSON outputs must match byte-for-byte. The old base45-scenario result and its598-check source witness are preserved as executed before evidence, not relabeled as current behavior.

An independent Python source model verifies53 actual C# vectors, all32 node slots, chain edges, function/key identities, returned destinations, firstfree movement, string-bucket growth, source accounting and failure prefixes. It checks2,079 original bytes across11 ranges, both actual type3 jump tables, all35 registration records and the relevant instructions/calls. It executes no original machine code. The accepted cold source/model verifier runs against one exact reconstructed prior graph. Historical recursive build matrices are not rerun.

Measured results are in `evidence/acceptance-summary.json`. These finite managed/static checks do not claim full-server, Debug, native/Lua execution, VM readiness or gameplay acceptance.
