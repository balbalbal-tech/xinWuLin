# `_STDERR` and mixed-value global 64→128 static contract

This deliverable statically closes the next bounded normal chain from `f9935c` through the `_STDERR` wrapper's return to `f99380`. It contains no C# change, resource creation, .NET run, original-program execution, or claim that the enclosing library has returned. The baseline is published commit `68b232d0d005c93694255a197a1f18fbc775165a`; the verifier checks exact file bytes rather than requiring a local `.git` or a machine-specific recovery index.

## Reproduce

From this deliverable's root, with Python 3 and an unchanged checkout of the pinned source files:

```sh
python3 tests/GsFoundation.LuaStdioStderrContract/verify-static.py \
  --elf /path/to/SO2GameSvrD.unpacked.elf \
  --foundation /path/to/foundation \
  --output /path/outside/foundation/stderr-static.json

python3 tests/GsFoundation.LuaStdioStderrContract/test-verifier.py \
  --elf /path/to/SO2GameSvrD.unpacked.elf \
  --foundation /path/to/foundation \
  --output /path/outside/foundation/stderr-negative.json
```

The supplied ELF must have SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The standalone reader only reads ELF program/section tables, bytes, relative calls and the `stderr` relocation. It does not load the ELF, libc, Lua, or any other binary. Published predecessor vectors are read directly from their deterministic gzip package and verified against both packed-file pins and the original uncompressed hash/size. No unpacked side copy is required.

Actual static validation: **6,868 checks**, 25 exact dependency pins, 14 instruction ranges/3,616 bytes and 25 relative calls. Six negative inputs were rejected: incorrect ELF, modified production source, substituted old userdata, lost string identity, promoted unknown padding, and wrong firstfree. These are verifier/input-model tests; the planned C# failure/lifecycle suite has not run.

## Source chain and identity

`f9935c` loads GOT slot `1e8b7c8`, whose `R_X86_64_GLOB_DAT` symbol is undefined `stderr`. `f99363` dereferences the imported variable to obtain its current `FILE*`. Neither runtime address is recoverable from the zero-valued undefined symbol. The call at `f9937b` is `f97815(L, originalControlPayload, currentFileIdentity, "_STDERR")`: `L` comes from `[rbp-28]`, the payload view from `[rbp-20]`, and the exact name is `5f53544445525200` at `1580b87`.

The wrapper rereads tag 6 from control payload `+8` at `f97831`. The stack value returned by `f85b60` is a userdata **header**, never the control payload view or the external file identity. The source lookup at `f8efb2` computes `uint32(identity >> 3) & uint32(size-1)`. It reads each actual header payload, compares identity, then reads the tag only for an identity match. Exact tag equality precedes the `-1` wildcard check. A tag-6 hit returns the existing header at `f8f01e`, without allocating, charging, retagging, relinking, or increasing count.

The original process's stderr/stdin/stdout equality is unknown. The proposed executable domain uses a third distinct, explicit NEW temporary-resource owner in the same verified resource group. The static model covers all 256 control/input/output/error residue combinations for that distinct case and 128 possible input/output alias-hit cases. These are symbolic topology cases, not observed native or managed addresses.

For the distinct miss, `f8f047` calls `f8eece(L, 0, externalIdentity)`. The source requests 40 bytes, writes mark 0, next NULL, length 0, tag 0, external payload, then charges **37** at `f8ef69`. `f8ecec` links the new object to the actual prior head, `f8ed0a` publishes the head, and `f8ed1d` changes count 3 to 4. At `f8ed34`, `4 <= 4` takes the no-resize branch. The same four-bucket array and every older object's next field survive. Tag 6 is written only on return to `f8f05d`.

`f85bb4` captured the stack destination before the producer call. `f85bcd` stores the returned header there; a reread of current top receives type 0 at `f85bd8`; the ordinary non-limit path advances top to 2 at `f85c12`. The global setter captures top at `f86237`, interns the new `_STDERR` string, executes the established context-0/e8=-1 and nil-tag dispatch, and calls pure key placement. The prior 82-string corpus is independently reconstructed from all current global names, the 18 exact ELF keyword strings and the real `_VERSION` string value. `_STDERR` is absent. Its length 7 contributes 44 source units; string count becomes 83, below the existing 128-bucket limit.

## The actual rehash trigger and replacement

`_STDERR` hashes to old main slot 58, occupied by `rawgetglobal` in its own main slot. The source takes the established chain branch: free slot 2 receives the old chain tail, slot 58 points to 2, and slot 2 receives both key words. Its value remains nil. Firstfree scans 2, 1, 0 and reaches `f8fb7a` with top 2 and all 64 keys occupied.

`f8f819` counts **non-nil values**, so the count is 63. The real comparison at `f8f8c9` selects growth because `63 >= 64 - 64/4 = 48`; `f8f8e2` passes 128 to `f8f587`. This choice is established by the source branch, not a generic doubling rule.

The same Table object keeps the following observable order:

1. Save old size 64 and the actual old Nodes block
2. Allocate a new 128×40-byte source-shaped block at `f8f5da`
3. Publish the new Nodes pointer at `f8f5e6`, while size is still 64 and firstfree still identifies old slot 0
4. For nodes 0 through 127, write value type 1 at `f8f62f`, copy that DWORD into key type at `f8f639`, then clear next at `f8f65a`; all untouched bytes remain unknown
5. Charge the net `40*(128-64)=2560` at `f8f6a4`, write size 128 at `f8f6b5`, then firstfree=new127 at `f8f6dd`
6. Visit old indices 0 through 63. Skip old slot 2 because its value is nil. For each other slot, place only the old key at `f8f97e`, copy the old value's first eight bytes at `f8f98b`, then copy its payload word at `f8f992`
7. Release the old block at `f8f9b5`, after all 64 visits. Old Node views become invalid here; original key strings, closures and userdata remain held by their existing owners
8. Retry the original local key TValue at `f8fb91`. It must not dereference released old slot 2. The retry places `_STDERR` into new slot 58
9. Only now do `f92d49/f92d50` copy the pending stack userdata's two words once. `f8626f` pops using the previously captured global top once. The wrapper returns to `f99380`

The old values consist of 58 closures, one string (`Lua 4.0`), and four userdata references that alias two actual headers. Reinsert order is fixed. The mixed copies are old7→new70 (`_STDOUT`), old8→new105 (`_STDIN`), old12→new17 (`_OUTPUT`), old44→new108 (`_INPUT`), and old57→new75 (`_VERSION`). The new error header is never used as a replacement value for those old rows.

Three actual node moves occur: `date` 122→117 with predecessor 11 while reinserting old58; `flush` 124→116 with predecessor 105 while reinserting old60; `settagmethod` 125→114 with predecessor 6 while reinserting old61. All three moved values are closures. Their predecessor can contain userdata (`_STDIN` at 105); only its next field is changed. The existing relocation domain suffices. It first repairs the predecessor link, copies five complete eight-byte words with their knownness and actual references, and clears only the old main next. Rehash itself copies two **value** words and must not copy the old node's next into the new chain.

The model preserves distinct abstract old-closure identities even when functions could coincide, preserves the shared input/output header identities, and checks all 128 final nodes and all 5,120 byte classifications. Opaque-byte provenance tokens establish copy relationships only; they do not claim observed pointer bits or initialized padding.

## Prospective implementation scope

The six exact before pins are in `contract.json` and `evidence/baseline-sources.json`. No production files are changed by this contract.

| Existing file | Limited required change |
|---|---|
| `New_TemporaryInputOwner.cs` | Explicit error-role temporary owner in the verified group; an operation-scoped, non-address lifetime proof for mixed rehash. Preserve original public pending-mutation rejection and allocate-before-borrow-count repair |
| `Recovered_StdioUserdata.cs` | Connect a distinct pending error producer's actual owned preparation bytes and cleanup to the existing bucket owner; existing first-input domain unchanged |
| `Recovered_OutputUserdata.cs` | Preserve the real output object at external-owner slot 1 when the owned array grows from two to three entries. Existing three bindings and phases unchanged |
| `Recovered_TableRehash.cs` | Add an internal fixed64→128 mixed mode with real old/new blocks, bounded64 receipts/trace, actual sidecar budgets, typed value copies and the original pending/disposal mechanism; existing public32→64 closure mode retains its domain |
| `Recovered_KeyPlacement.cs` | Pass only the validated new continuation's permission into the first rehash admission; preserve pure key placement and the existing scoped reinsertion path |
| `Recovered_StdioOutputAliases.cs` | Internal same-startup completed-f9935c continuation proof only |

Three new partial/prefix files are proposed for the error producer, mixed-reference copy/admission helpers and bounded wrapper continuation. `FreshTable`, `NodeRelocation`, `ColdStartup`, `ColdStorage`, the old userdata setter, string handling, and old userdata-closure producer can remain byte-identical. No new generic public table/value API is required.

The current resource `Live` method rejects `Tables.NewTagMutationUnavailable`, including a pending rehash. Calling it indiscriminately from mixed reinsertion would reject the first valid userdata row. The proposed internal proof must validate the exact active operation, actual Table and old/new Nodes, bucket owner, same receiver, same resource-group gate and live leases. It checks revocation without exposing an address or enabling public hash access. Global rehash hashes string **keys** and does not require FILE/pin hashes. Host Dispose takes only the shared group gate; it never acquires a receiver lock. Receiver/bucket mutation and aggregate Dispose remain exclusive; host logical revocation can race with bounded source steps under the group gate.

## Accounting and failure retention

The projected source counter is 173,976 only for the published raw10000 fixture: 171,335 + 37 body + 44 string + 2,560 net nodes. Successful state is 83 strings, 60 owned closures, four userdata objects, unchanged four userdata buckets, 128 global nodes with 64 non-nil values, firstfree 112 and top 1. An actual alias-hit source branch omits the body charge/count change; it is not silently treated as a distinct resource.

The NEW tracked global backing grows from 7,424 to 14,848 bytes: raw and knownness, four real reference arrays, and link slots. Holding both blocks costs 22,272 under that explicit budget. The new error header contributes 88 tracked bytes, the external owner array changes 16→24 bytes with a 40-byte simultaneous-array peak, and the name string contributes 88. With the proposed lazy sidecar allocation, receiver net addition is 7,608 and its pre-old-release peak addition is 15,032. Applied to the accepted fixture's 803,912, these are projected final 811,520 and peak 818,944. These figures exclude object headers, diagnostics, runtime overhead and host identity pin storage. They are budget arithmetic, not measured CLR or original GS heap peaks.

Budget checks count both genuinely held blocks. Lazy userdata/string sidecar allocation belongs at the payload-copy boundary after the first source value word was written; a rejected allocation must preserve that word and the still-old/unknown payload. Payload reference publication clears incompatible sidecars exactly at that payload store. Unknown raw padding may move, but knownness never improves. Every source effect reached before failure remains reached: head/count/tag changes, published new Nodes, partially initialized nodes, source net charge, size, firstfree, partial key insertion, old value-word-only writes, and prior completed reinsertions.

Before `f8f9b5`, the owner retains both blocks even on failure. After that release, only the new block remains; a subsequent retry/value/pop failure cannot resurrect the old block. Aggregate owner disposal releases actual backing and borrowed references, including the detached block, without pretending that source GC callbacks, native unlinking, rollback accounting, or original EH ran. Strings and userdata remain in their bucket owner; closures remain in their closure owner. Revoked resource owners retain their physical stream and pin until the final real lease drops. Prefix disposal only drops prefix receipts/borrows.

## Next boundary

The recommended runtime slice stops at `f99380`. The next call, `f99393→f85b35`, requests function identity `f979e5` with one upvalue: the original control userdata at cell 0. Existing nup1 userdata machinery proves the general shape but currently admits only the fixed nine-entry table. Reusing a table index would assign the wrong function identity.

After that, `f993af→f9020f(tag6,"gc")` still requires actual event-name resolution (`f8fd07`), tag validation (`f8ffac`), permission checks (`f8fd96`), publication into the real tag-table row (`f90328`) and the real stack pop (`f90350`). None is claimed complete here. The inner return at `f993ba` and enclosing `f993ec` remain beyond the stop. Registering a future GC method would itself remain distinct from executing its body.

See `acceptance-plan.md` for the bounded runtime test matrix to use only after the next implementation scope is approved.
