# Displaced-node relocation through the first table rehash

The fixed base-registration prefix now completes original records0..30, then stops on record31 (`tinsert`) immediately before the first required table-node rehash at `f8fb7a`. Its actual key and chain link have already been written, but its new closure value has not been copied and the stack has not been popped. This extends the preceding22-completed-record boundary; that intentional change is not presented as unchanged compatibility.

Baseline is published `b9dc434144cd03958d93a9efa5f7dbf60eca6b2c`. The decoded ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All382 dependency files, five whole before sources and their unique reversible blocks are pinned. This stage does not modify target or earlier frozen stages. GS, Lua, registered native functions, scripts, original EH and GC are never executed. Nearby disassembler symbol labels are not recovered function names.

## Original relocation sequence

The existing setter has computed the new key's main node and read actual firstfree. When main>firstfree and the resident key's own hash main differs from its current slot, the newly recovered branch runs on those same held nodes:

1. Start at the resident key's actual hash main. Read predecessor.next at `f8fa9c`; if it is not the occupied node, reread/follow that link at `f8fa90` and repeat. All positions refer to the same actual `Recovered_TableNodes`. Bounded NEW guards reject missing, invalid or cyclic predecessor paths without inventing a normal source return.
2. At `f8faae`, write predecessor.next to the actual free node. This source link repair happens before any moved-node word copy.
3. Copy the five8-byte words from occupied to free in source order: key first word at `f8fabd`, key reference at `f8fac4`, value first word at `f8facc`, value reference at `f8fad4`, and next at `f8fadc`.
4. Clear only occupied.next at `f8fae4`. The occupied node's old value is still present; it is not cleared to nil or changed to the new closure at this point.
5. The existing continuation writes the new key at `f8fb1d`/`f8fb24`, then scans actual firstfree backward using the already recovered source loop. Only normal setter completion rereads the actual stack and copies the new value at `f92d49`/`f92d50`. The caller then performs its captured-top pop and loop increment.

Every word transfer copies the actual owned raw backing and its byte-level knownness together. Corresponding held string, closure and node-link identities move with their pointer words. Unknown padding can retain arbitrary raw backing contents but remains unknown to observers. Symbolic pointer words are never converted into numerical native addresses. Null and unknown stay distinct.

The admitted relocation domain is the actual string-key/closure-value nodes produced by this fixed receiver. Existing closure-chain and string-owner identities are verified before source writes. The already allocated same-node link array is reused. Relocation performs no allocation, adds no source+b0 charge, and does not change cold initialization, cold accounting or disposal order.

## Actual continuous registration path

Only two relocations occur before the next true unsupported call:

| Original record | New key | Resident moved | Predecessor | From→to | Firstfree afterward |
|---:|---|---|---:|---|---:|
| 22 | settag | rawsettable | 0 | 27→25 | 21 |
| 26 | tostring | gcinfo | 16 | 30→18 | 12 |

The original held key/value identities survive at their new positions. Later lookups and existing-value writes follow the repaired chains and use their actual returned slots. Additional tests construct same-branch graphs with a multi-hop predecessor and with a nonnull moved next link; this is not a special case for the two table coordinates above.

The fixed registration mapping now covers the first32 source records. Existing aliases still share their actual original function identities: rawget/rawgettable use f957bc, and rawset/rawsettable use f95807. The new nine identities are the actual settagmethod, tag, tonumber, tostring, type, assert, getn, sort and tinsert addresses from the ELF table. Those function bodies are not executed.

At record31, tinsert hashes to main7, occupied by tonumber. It is inserted at actual firstfree2, producing7→2 and a real tinsert key in node2. Firstfree scans2→1→0, finding all keys occupied, and reaches the unrecovered rehash call at `f8fb7a`. The operation stops there. Node2's value retains its original source-initialized nil type1, and its payload reference remains unknown; no invented null reference or tinsert closure value is stored. Tinsert's closure stays on the actual stack. No pop, loop increment or later record is emitted.

For raw stack argument10000 the stop state is31 completed entries,50 strings,33 closures,64 string buckets,32 keyed table nodes, firstfree0, stack top1 and source+b0=166612. Compared with completed cold startup, the increase is2653:1024 for32 closure allocations,1373 for31 new strings and256 for the earlier actual string-bucket growth. The source threshold and auxiliary+e8=−1 remain unchanged.

## Failure prefixes and ownership

NEW owner/link-budget/source-knownness checks precede the first predecessor write. Rejected admission leaves existing source node bytes and firstfree unchanged. No required allocations occur after predecessor repair; compiled call order verifies the five-word copy and next clear sequence.

A later firstfree failure keeps the already repaired predecessor, moved complete node, cleared old next, new key and every reached firstfree decrement. In particular, the old main's old closure value remains intact until actual final value copying. The tests verify that intermediate state with distinct old and newly pushed closure objects. Such an incomplete write becomes terminal; read-only inspection remains possible, but another write cannot bypass the retained incomplete flag.

Prefix disposal still releases only its receipt references. Actual cold disposal releases table backing, typed key/value/link metadata, strings, closure chain, stack and context. The same128-byte link backing is retained and ultimately released through the accepted cleanup path. Early borrowed-resource disposal and existing failed string growth remain covered. No ColdStartup, ColdStorage, FreshTable, BaseValueCopy or project file changes are needed.

Corrupt-state tests are explicitly private fixtures for NEW guard behavior. Single-thread exclusive access is required; this is not a concurrency guarantee or original native error-recovery emulation.

## Exact shared scope

Five existing production files change:

- NodeChains dispatches the newly recovered relocation branch and propagates its reached-state receipt through later scan/value outcomes
- TableNodeStrings appends explicit relocation outcomes and source-progress fields without changing earlier ordinals
- StartupClosure appends nine fixed symbolic function identities
- BaseClosure maps the first32 original records and admits those identities
- BaseRegistration carries32 receipts, accepts completed relocation and reports the real pending-rehash boundary

A new NodeRelocation partial implements predecessor traversal and all five word copies. Cold initialization, lifetime accounting, source charging and the older public setter's bounded collision contract are unchanged. The remaining table rehash, source records32..34, `_VERSION`, compatibility upvalue closures, later libraries, KLua registry, function bodies, VM execution, original EH and GC remain outside this slice.

## Verification

Run `tests/GsFoundation.LuaNodeRelocation/run-tests.sh` with the fixed `GS_ELF` and an exact before or reviewed after `GS_FOUNDATION_REPO`. `DOTNET` optionally selects .NET8. The recovery environment uses the official shared tool environment, `DOTNET_GCHeapHardLimit=0x20000000`, `DOTNET_PROCESSOR_COUNT=2`, serial Release builds and shared compilation disabled.

The bounded runner executes the new116-scenario suite and its default reference graph; the original startup-closure, table-node and cold-startup suites against before/current; and the preceding22-entry chain suite on its exact before graph. Those three unchanged suites' seven JSON outputs must remain byte-identical. The prior88-scenario result and4,997-check source model are actually rerun as before evidence; they are not claimed as current22-entry behavior.

The independent source model checks71 C# registration vectors against complete32-slot graphs, moved functions/keys/next identities, predecessor repairs, returned destinations, firstfree movement, resource accounting and exact failure prefixes. Two additional word-transfer vectors verify all40 raw bytes, all40 knownness bytes, actual pointer identities and opaque padding. The ELF checks cover2,079 bytes in11 ranges, all35 table records, both actual type3 jump tables,26 exact instructions and7 call targets. Two source-only reverse reconstructions allow the accepted cold source verifier to run on its exact expected graph; recursive historical build matrices are not rerun.

`evidence/acceptance-summary.json` records the measured results:116 scenarios/4,842 managed checks,9,226 independent source/model checks,30 compatibility checks and9 clean Release builds. Full-server, Debug, original native/Lua, complete VM and gameplay acceptance are separate claims and are not made here.
