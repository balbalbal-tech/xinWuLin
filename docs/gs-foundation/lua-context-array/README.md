# Context-array producer: held-word prerequisites and source contract

This checkpoint closes **two finite held-word blocks inside `f86a67`**, with actual mutations on the existing ContextSelection instance. It also records the full producer's normal order and remaining array composition requirements. It does not implement the full owned context array, invoke a table producer, create a Lua VM or supply a registry-ready result. The independent blocks are frozen first so the next array module can reuse a published interface.

Production changes are minimal: append four provenance enum members to `Recovered_ContextSelection.cs`, and add `Recovered_ContextProducerWords.cs` in that same assembly. The entire prior source, including `Recovered_SelectAtF86ce1`, is recoverable byte-for-byte by reversing the single enum insertion. FreshTable production and both prior C# test programs are unchanged. Only its byte verifier gets an explicit narrowly pinned compatibility branch, described below.

## Executable held-word blocks

Namespace: `Jianxia2.Server.GS.LuaContextSelection`. Class: `Recovered_ContextProducerWords`. These names identify source addresses; the blocks are not asserted to be separately named original C++ functions or independent native entry points.

`Recovered_PublishAtF86ba4(fragment, oldOutput?)` restores `f86ba4..f86bdb`:

1. If oldOutput is nonnull, read current at+d8 (`f86baf`), then write that value to oldOutput (`f86bb9`)
2. **After that write**, read count at+d4 (`f86bbf`)
3. Write that count to current+d8 (`f86bc9`)
4. Write count+1 to count+d4 using DWORD wrapping (`f86bd6`)
5. Report the source program point `ReachedF86bdc`, not completion of the whole producer

The old output can alias count. In that case its first store changes the value which the subsequent count read must observe; caching the entry count would be wrong. It can also alias current, in which case the old-output history and the final current value differ. A null output does not read prior current. Negative and extreme int32 values retain the source arithmetic; this block does not validate an array index or capacity.

`Recovered_OutputAtF86caa(fragment, newOutput?)` restores the final optional output:

- null newOutput branches to the literal return0 point without reading receiver/current
- otherwise read current+d8 at `f86cb5`, then write it to newOutput at `f86cbf`
- report `ReachedReturnZeroAtF86cc1`; this program-point result is not a claim that the intervening array allocation, table creation or slot writes ran

Both methods mutate the same `New_ObservedContextWord` objects used by the published f86ce1 selector. There is no generic raw-field writer, copied counter/current projection, runtime token or caller callback which can declare success.

Result fields preserve the value of each output store and the actual source-earlier writes. A missing receiver or unknown required word produces a NEW unavailable program point with no fabricated zero or original error code. Notably, when current is known, count unknown and oldOutput is an independent slot, the old output is written before the NEW stop at `f86bbf`; that write remains. When oldOutput instead aliases count, that same first store makes count known and the source block proceeds.

All prior evidence enum values remain0..3; the four new values are appended. Whole-word aliasing uses actual managed cell identity. Unaligned/partial native-pointer overlap, capacity/array aliases and native fault handling are not represented by these scalar-cell APIs. Callers serialize access as in ContextSelection. Test states are explicit synthetic observations, not observations of a running original VM.

## Complete f86a67 normal sequence, not yet composed

The fixed ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `f86a67..f86ccc` takes receiver in RDI, optional new-index output in RSI and optional old-selection output in RDX. The relevant receiver fields are signed DWORD count+d4, current+d8 and capacity+dc, with the24-byte-entry array pointer at+e0. Its three normal calls are:

- `f86ae1 -> f8b008` for new array allocation, only on the equal-count/capacity branch
- `f86b83 -> f8b008` with the old pointer and size0, for old array release
- `f86c11 -> f8f6e8(receiver,16)` for the new context's table

The source grows **only when count==capacity** (`f86a92`), not when count>=capacity. The new capacity is computed in DWORD arithmetic as `cap + trunc(cap/2) + 1`, including original32-bit wrapping. The signed new capacity is then extended to64 bits and multiplied by24 for allocation. Negative/inconsistent/overflowing observations will require explicit NEW managed admission in the future array module; they are not converted into source-valid indices by this checkpoint.

If the growing allocator actually returns null, `f86af1` returns int-1 before the subsequent copy/release/field/output writes. This is a specific observed-return branch, not permission to label a CLR budget refusal or an unclosed original error transfer as source-1.

For a nonnull allocation the loop copies exactly count entries, each as three QWORD loads/stores. It does not clear unused new-capacity slots. It then **releases the old array before** publishing the new pointer+e0 at `f86b90`, followed by capacity+dc at `f86b9e`. After this comes the first executable held-word block above.

The source computes and saves the selected slot's +0 address before the table call (`f86c01`). After the fresh table returns it stores the returned pointer there (`f86c16`). Subsequent stores re-read current/e0 and clear selected-slot DWORD+14, DWORD+10, then QWORD+8 at `f86c42/f86c72/f86ca2`. The final output block follows. Only then does the full producer reach its normal int0 return.

The existing FreshTable normal implementation changes its one table-root/accounting state and table objects; it does not change count/current. A future exclusive composition can therefore prove that the captured first slot and the later recomputed slots agree. It must still keep those source program points explicit instead of assuming arbitrary callbacks preserve selection.

There is **no direct b0 load/store in f86a67**, and normal array allocate/free does not add array bytes to that source counter. Only the actual fresh-table call updates the same receiver's+50 root and+b0 accounting. NEW managed array budgets must remain separate; adding24×capacity into original b0 would be an invented correction.

## Actual initialization and distinct fresh/grow behavior

The initializer at `f8e3bf` stores capacity+dc=0x1400 (5120), allocates24×capacity at `f8e3f6`, publishes+e0, and clears all24 bytes of every entry. It then creates the first table with16, puts it at entry0, stores count+d4=1 at `f8e4f4`, and stores current+d8=0 at `f8e502`.

There is also an **earlier current=0 write at `f8e71b`** in the outer state-allocation path, before calling the protected initializer at `f8e737`. The sub-initializer's `f8e502` is another write, not the only source initialization of current. None of these observations allows the managed fragment importer to presume that full allocation/protected initialization has run.

Fresh initialization clears every capacity slot. Growth only copies the old count slots and leaves new spare slots uninitialized. A future byte-backed array must preserve this difference and propagate unknown bytes/reference observations rather than expose CLR zeros as source data.

The direct KLua constructor caller proves separate outputs: `f650a9` derives new-index output from object+118, while `f650b0` points old-selection output at a stack local. It calls `f86a67` at `f650be`, a separate tag allocator at `f650ca`, then restores selection through `f86ce1` at `f650ea`. It does not inspect the producer return before those later calls. This checkpoint neither executes nor declares that larger constructor complete.

## Next bounded owned-array composition

The next module should hold one actual ContextSelection instance, one actual TableOwner instance and one owned array/capacity. It must not create an independent copy of b0 or manufacture pointer addresses. Existing table references at slot+0 must be unknown/null observations or actual objects owned by that same TableOwner; opaque raw bytes remain data and cannot establish a registered runtime object.

The first complete adapter can explicitly admit only separate scalar output locations as proved by the KLua caller, excluding aliases to its own count/current and inaccessible array/capacity storage. The old/new external outputs may be the same scalar slot; the original order then overwrites the saved old value with the new index. That restriction will be NEW admission, not general equivalence for every possible native pointer alias. The two blocks in this checkpoint retain the broader representable scalar aliases independently.

Grow must allocate/copy actual backing and knowledge, release the old backing, publish e0/dc, then use these held-word operations. New spare bytes remain unknown. The same TableOwner must perform table allocation, so the root, b0 and table identity stay connected. If a later table allocation stops, prior growth/count/current writes remain; because old backing was already freed, the adapter cannot claim a whole-function untouched-state rollback. Original allocation error transfer, f8997e/f89a75, logging, GC and library registration remain unimplemented. No placeholder callback may turn those boundaries into runtime/registry readiness.

## Exact old-verifier compatibility

The ContextSelection source before hash is `ad51150b86649b030cf291114f38d252248a5bc02981a03bcb14186b490ac978`; its enum-only after hash is `030f8afeed2e2ec421e8938e5eabe3a309592f7a57e5070f91191534c3d42821`.

`context-selection-compatibility.json` contains the exact before/after hashes and exact reversible byte fragments. Its own SHA256 is pinned in the updated LuaFreshTable verifier. The verifier accepts either the original unchanged source hash or this one after hash, only after verifying the exact manifest and reversing the single insertion to recover the **entire** before hash. Unknown source variants, a changed old function, a changed new enum member, a changed manifest or a missing manifest for the after version remain rejected. No arbitrary ignore-hash switch is added.

`shared-changes.json` separately records exact before/after hashes for the changed verifier and a reversible minimal patch. Reversing it restores the complete prior verifier, proving all its original byte and semantic checks remain. Historical frozen manifests and their original baseline JSON are not rewritten. Both existing C# test programs remain byte-identical and run against the updated assembly/known compatibility version.

The compatibility tests use disposable runtime copies. They check original-before and exact-after acceptance; modifications to the old function, new enum, manifest and unknown source text are rejected at the dependency check. The original-before source also remains accepted without any new manifest.

## Reproduction and scope

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
bash tests/GsFoundation.LuaContextArray/run-tests.sh
```

In isolated staging supply `GS_FOUNDATION_REPO=/path/to/read-only/target`. The runner copies only hashed dependencies under root runtime, overlays the two reviewed changes and the new class, runs the new held-word suite and both unchanged prior C# suites, executes their byte/model verifiers, and tests compatibility rejection. Builds and generated data stay under `runtime/gs-foundation/lua-context-array`; copied dependency projects also emit only within that runtime tree.

The new tests cover exact read/write order, unknown inputs, source-earlier partial writes, count/current/output aliases, null branches, signed32 wrapping, actual word identity, reuse by f86ce1 and portable independent models. The ELF witness is six bounded ranges/1406 bytes with source pointers/call operands and initialization evidence. The full array and its runtime lifecycle are explicitly not implemented in this checkpoint. No original code, Lua scripts, worlddb, host file adapter or world scheduler runs.
