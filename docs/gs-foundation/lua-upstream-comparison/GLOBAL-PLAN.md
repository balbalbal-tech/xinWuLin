# Next global write: actual prerequisites and bounded implementation plan

Status: plan only, after initial-context publication `dd01b83daf088985bda5fac7cf5e172e42919377`. No production source, existing test or project changes in this report. The next function must use the same held table, context, string, tag, closure and stack objects; no imported global-root substitute.

## Original temporal prerequisite

The original `f8e590` receiver constructor allocates240 bytes, then its field stores include `+e8=-1` at `f8e70d` and `+d8=0` at `f8e71b`. It passes the actual fixed callback address `f8e38b` and stack-size address to `f89b9d` at `f8e737`.

Before that wrapper can invoke the initializer, it:

1. Saves current Cbase `+20`, top `+00`, allowhooks `+d0` and previous recovery-frame pointer `+28`. These reads cannot be replaced by assumed zero values. At cold startup some saved stack positions have no proved initialization; their unknownness must survive until used.
2. Publishes its actual local recovery frame at `+28`, at `f89c15`.
3. Reads `+e8` at `f89c20`. Only a signed-negative value takes the branch that rereads `+d8` and writes it to `+e8` at `f89c3e`; it also sets its own local reset marker.
4. Calls `_setjmp` at `f89c55`. Only the zero-result branch reaches the indirect callback at `f89c79`; its actual callback argument is `f8e38b`. Neither reading the producer stores nor a caller-supplied `true` establishes that this boundary ran.
5. On normal callback return it restores the prior `+28` and, if it set the local marker, writes `+e8=-1` at `f89cd5`. The error branch also restores allowhooks/Cbase/top and calls `f88d78`, which is not closed by the current modules.

Thus `+e8` is0 inside this particular original startup callback and becomes−1 afterward. The current initial-context operation produces real `d4=1/d8=0` and actual slot0, but does not execute this surrounding protected call. Its field value alone is not proof of the wrapper's phase.

A future managed protected adapter needs an actual owned recovery-frame/phase object, preservation of known/unknown saved fields, real same-receiver prior-frame identity, and a fixed implemented startup operation. Native setjmp/longjmp must not execute. A NEW exception/lifetime policy must distinguish managed resource failures from original error codes and preserve prior writes. It must not accept arbitrary success delegates. This policy and the remaining error callee need separate review before claiming protected startup completion. A prefix that ends before `_setjmp` can be useful, but must end there explicitly.

## Actual normal initializer sequence

`f8e38b` produces the real initial context array and slot0 global table, then calls, in this order:

| Call site | Destination | Proved action |
|---|---|---|
| f8e4e8 | f8f6e8(16) | Same owner global table,32 nodes; slot0 assigned f8e4ed |
| f8e518 | f88c20 | Actual stack initialization |
| f8e524 | f8e994 | Actual two bucket objects |
| f8e530 | f9d5c4 | Actual18 interned/marked words |
| f8e53c | f8fe40 | Actual tag allocation and six row clears |
| f8e548 | f861af | Actual separate reference table pushed |
| f8e559 | f86477(1) | Same table saved in record0, then popped |
| f8e571 | f85b35(f8e328,0) | Same owner C closure pushed |
| f8e584 | f86223("_ERRORMESSAGE") | Global write, then pop on normal return |

The reference-table allocation changes `TableOwner.RootAt50`; it does not change context slot0. Both identities must remain distinguishable in a test.

Tag1 method offset`+20` means upstream `TM_SETGLOBAL` (event4 times8) in a128-byte row. Acceptance must inspect `SourceNull` byte evidence from the actual `Recovered_InitializeAtF8fe40` row stores, all eight bytes at row1 offsets32..39. Eight observed zero bytes or an imported array are insufficient. That actual tag initializer already exists; a future surrounding constructor still needs the real null-table producer if claiming full receiver initialization.

## Global/key/node ordering

`f86223` captures old top at `f86237/f8623a`, interns the raw13-byte name via `f8624c -> f8f065 -> f8ed61`, calls `f92c3d` at `f8625e`, and writes **captured** top−16 only at `f8626f`, after normal setter return.

The setter first calls `f929ba -> f9287c -> f8f2c6`. Current context comes from actual `d8`; `e8` is added only if signed-positive and different. On this startup path both are0. Context0's actual `+08` dependency pointer is source-null, so fallback recursion is not traversed. The lookup compares the interned key's actual identity, never only its bytes/hash, and returns the exported nil singleton on miss.

The setter then derives tag1 through `f900d8` and reads actual row1`+20`. A nonnull method takes the unclosed stack/call path `f88cca(3) -> f891e2`; it must stop truthfully, without an insertion or pop. The null path inserts in the actual selected context table or overwrites an already found value belonging to that same context.

`_ERRORMESSAGE` hashes to`0x05d193000f17f906`; its first slot in the real32-node table is6. `f8f9bc` uses `f8f0dc` (main position) and `f8b0c6` (typed equality). On an actual fresh main node with nil key and null next it writes the key as twoQWORD stores at `f8fb1d/f8fb24`, checks actual firstfree node31 still has nil key, and returns the actual value slot at`node+16`. Then `f92d49/f92d50` copy the actual stack closure TValue's twoQWORDs. Padding remains unknown when its source was unknown; pointer bits remain unknown while typed string/closure identities are retained. Only then may the outer pop happen.

A failed intern or required string-bucket resize retains any source-earlier inserted key-string/count/accounting, but does not write a table key/value or pop. A stop after table-key stores must likewise retain them. Collision/relocation, exhausted-firstfree/rehash (`f8f87b`), other key/value types and nonnull tag dispatch need exact unsupported outcomes at their program points until closed.

## Smallest executable prerequisite and exact proposed shared scope

First implement a bounded actual node operation in the existing LuaFreshTable assembly: string-identity lookup (`f8f2c6`), the observed nil-main-position normal branch of `f8f9bc`, and actual closure TValue storage. It works on actual held `Recovered_TableNodes`, so it remains useful while protected startup is pending. It is not itself a global write or a completed startup.

Only proposed existing-file delta:

- `server/GS/LuaFreshTable/Recovered_FreshTable.cs`
- Before SHA256: `862139b36cd0dab5bb2d18cf22a1dd72022a7da05be71df9abbdae73468c91ad`
- Add `partial` to `Recovered_TableNodes` only
- Make its byte observer return no numerical value for `ManagedReference`, as the existing table-header observer already does
- Add a concrete release hook to drop its actual typed key/value references when its backing is released
- Preserve constructors, node initialization, accounting, enums and project file

New partial files would own actual bounded typed key/closure arrays and per-byte provenance. Their additional backing budget must be explicit and separate from the existing raw/evidence-byte budget and original `+b0`; no native allocation/charge occurred for CLR metadata. Allocate required metadata before any native-order node writes, drop it with the same node storage, and never free the borrowed strings/closures during a node overwrite or table release. No arbitrary callback or dictionary-as-authority substitute.

No ContextArrayOwned/StackStorage/TagTable edits are approved or made here. A later global composition can live in a new file in ContextArrayOwned (which already references the actual FreshTable assembly), after its protected-context prerequisite and stack-pop write access are specified. Before changing any additional existing source, record its exact delta and baseline hash. The present baseline candidates are recorded in `evidence/shared-baseline.json` purely for review, not authorization.

## Bounded tests for the next operation

- Fresh32-node actual slot6 miss, actual key identity stored, then lookup hit on the same object; same bytes from a foreign string owner must not become a hit
- Actual global table remains slot0 after a distinct reference table becomes RootAt50
- Same actual startup closure payload and unknown padding/pointer bits copied; no invented numerical addresses
- Repeated same-key write follows existing-value path, no new node or source accounting
- Deliberate hash collision, unknown type/next, nonnil firstfree and capacity boundaries stop before unsupported effects, with exact retained prefix
- Failed string allocation/resize leaves stack and table unchanged while preserving real earlier string effects
- Tag method admission reads actual SourceNull provenance; observed zero, unknown and nonzero entries are rejected explicitly
- Owned metadata allocation budget, stale/foreign sources, table disposal drops references but does not dispose referenced owners
- Later global tests must prove e8/callback phase order and captured-top final pop; no VM/registry completion result

This plan has no global implementation, no native execution, and no claim that the next protected callback or error path is closed.
