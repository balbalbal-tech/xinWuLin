# Context-selection state leaf at 0xf86ce1

This standalone module closes one complete finite source operation on **two actual held DWORD observations**. It selects an index using the receiver fields at+0xd4 and+0xd8 and preserves the original optional-output write order. It does not create a Lua state, context array, tag table, KLua object, registry, script or NPC. A successful selection is only this leaf's original return0; there is no readiness token or integration into existing script/registry/member-loading code.

## Exact function and footprint

The fixed ELF is SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The complete function occupies `0xf86ce1..0xf86d36` inclusive:86 bytes and25 instructions. No exact dynamic symbol names this function. Its implementation therefore retains the address as `Recovered_SelectAtF86ce1`; an objdump nearest-symbol label is not a recovered method name.

Inputs are receiver in RDI, requested signed int32 in ESI, and optional old-selection DWORD output pointer in RDX. The function has no direct or indirect calls, allocation, deallocation, array indexing, hook invocation, lock or script execution.

1. `f86cf0/f86cf4`: compare request with zero and branch on sign. A negative request returns int-1 at `f86d05` **before reading receiver**, count, selection or the output location
2. `f86cfa`: read receiver+0xd4 as DWORD. `f86d00/f86d03` use signed `JG`: admit only count>request. A zero/negative count or request==count returns-1 with no external stores. No overflow arithmetic or unsigned normalization occurs
3. `f86d0c/f86d11`: if output is null, do not read the old selection
4. With nonnull output, `f86d17` reads receiver+0xd8; `f86d21` writes that old DWORD to output
5. `f86d2a`: store requested index into receiver+0xd8, then return0

Only the admitted nonnull-output branch reads the previous selection. The function does not require the old selection to be within the current count. Apart from explicit output aliasing, +0xd4 is unchanged. If output aliases +0xd4, the old selection replaces count **after the bound was checked**, and the source does not check again. If output aliases +0xd8, the first store writes its old value and the second store overwrites it with request. The value written by the first store and the final value of the output location are distinct observations.

The evidence includes every leaf instruction. The Python verifier projects those exact instructions into a finite portable register/condition-code model, including the signed overflow/sign/zero flags for `JG`, then compares its final words, read footprint, stores and program-point results with C# output. This is transparent arithmetic/data modelling; no original machine code is called or mapped executable.

## Actual producer and initialization prerequisites

The original receiver is a larger runtime object. The relevant initialization path is `f8e38b`, with this observed order:

- `f8e3c3` writes capacity+0xdc=0x1400 (5120)
- `f8e3f6 -> f8b008` allocates capacity×24 bytes; `f8e402` stores the array pointer at+0xe0
- `f8e415..f8e4cb` clear the24-byte entries
- `f8e4e8 -> f8f6e8(receiver,16)` creates the first table-like object and stores it in entry0
- **Only then** `f8e4f4` stores count+0xd4=1 and `f8e502` stores current+0xd8=0
- Further stack, table and runtime initialization continues beyond this bounded witness

These two writes are evidence of where1/0 arise, not proof that a caller has executed the preceding or subsequent initialization. The managed module has no `CreateInitializedVm` or1/0 default constructor. All imported words are explicitly observed or explicitly unknown.

The direct context producer `f86a67` reads count+0xd4 and capacity+0xdc. When equal, it grows the24-byte array through `f8b008`, copies prior entries, frees the old backing and publishes the new pointer/capacity. It optionally copies old+0xd8 out, stores old count into+0xd8, increments+0xd4, then calls `f8f6e8` for a new entry and writes entry fields. Its transitive allocator/table/error dependencies remain outside this leaf. No failed producer or unclosed callback is replaced with success.

The proven KLua constructor call sequence is `f650be -> f86a67`, `f650ca -> f8fef3`, then `f650ea -> f86ce1` to restore the locally saved selection with null output. The source does not test the first helper's return before making those subsequent calls. Consequently a successful restore alone must not be used as evidence that context creation or complete KLua construction succeeded.

Two additional bounded caller witnesses show save/select, an intervening real loader call, and restore: `f652c2` calls this leaf at `f65316/f65357` around `f898aa`; `f6536e` calls it at `f653a3/f653e5` around the exact exported `lua_dostring` at `f89940`. Those callers and their script effects are not implemented or invoked here. The scope is not a whole-program caller census.

## Structures kept distinct

- This receiver's context selection is the two DWORDs at+d4/+d8; its context capacity/array are+dc/+e0, with24-byte entries in the observed producer
- The separate tag allocator `f8fef3` reads table pointer+88 and index+90, uses128-byte rows and advances that separate index. The prior registry contract documents its limited correspondence with official Lua4.0.1 source; no exported `lua_newtag` name or ABI equivalence is asserted here
- Registry membership `f6841c` uses a **different host receiver** and a tree at host+8. Neither this tree nor its KLua values are read, created or made valid by context selection

The exact `_ZTV4KLua`, `lua_dostring` and `lua_settraphook` dynamic symbols are checked only as supporting binary facts. This component introduces no claim about a complete Lua version/fork ABI and needs no runtime library or script.

## Managed contract and NEW limits

Namespace: `Jianxia2.Server.GS.LuaContextSelection`. Project: `server/GS/LuaContextSelection/GsFoundation.LuaContextSelection.csproj`.

`Recovered_ContextSelectionFragment.NewFromObservedWords(int? observedD4, int? observedD8)` owns two distinct `New_ObservedContextWord` instances. A nullable value represents unobserved prior bytes, not zero. Import copies scalar observations and never retains a caller byte buffer or aliases another fragment. Each word reports an immutable value/evidence snapshot; caller-supplied prior observations and the two source store sites remain distinguishable.

`Recovered_ContextSelection.Recovered_SelectAtF86ce1(fragment, requestedIndex, outputWord)` mutates those held cells directly. Passing null output follows the original null-output branch. Passing an existing cell explicitly models whole-DWORD aliasing, including either receiver cell or another fragment's cell. The cell objects have managed identity, not native addresses. Unaligned pointers, partial byte overlap, invalid native output memory and races are outside this API. Access must be serialized by the caller; no NEW lock is silently substituted for native concurrency.

Result fields distinguish source return-1/0 from NEW unavailable observations. Missing receiver/count stops immediately before `f86cfa`; a required unknown old selection stops before `f86d17`. These results carry `OriginalReturn=null`, never a fabricated source-1 or success. Negative requests still return source-1 even with null receiver. Valid null-output requests overwrite an unknown old selection without reading it. All unavailable branches precede external writes in this leaf.

`OldSelectionStoreValue` records the value written at `f86d21`; `OldOutputWritten`/`SelectionWritten` report the two writes. Inspect the destination cell separately for its final value. This makes alias-current write history explicit rather than replacing the first output with the final requested index.

The imported logical payload is8 bytes. Nullable knownness, evidence enums, object headers, references, result metadata and CLR overhead are additional managed storage; no claim that total heap use is8 bytes is made. Each fragment owns two scalar cells; an optional separate output owns one more. There are no user-sized buffers or allocation loops. The operation itself allocates no managed objects, as separately checked after warmup. The fragment/import and output factories allocate managed objects under normal CLR ownership; they do not execute original allocation/cleanup or model native out-of-memory unwinding.

## Validation and reproduction

Run from the integrated repository:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
bash tests/GsFoundation.LuaContextSelection/run-tests.sh
```

In isolated staging set `GS_FOUNDATION_REPO` to the read-only repository used for the eight unchanged baseline hashes. The module/test ProjectReference is local and works without dependency overrides. SDK intermediate/output paths are assigned before SDK.props and remain under root `runtime/gs-foundation/lua-context-selection`.

Coverage includes negative-first/null-receiver behavior, signed extrema, equal and outside bounds, unobserved count/current, null-output overwrite, separate output, both receiver aliases, another explicit owned destination, save/restore, independent imported state, repeat calls, provenance, and the absence of per-call managed allocation. The test observations are explicit synthetic branch fixtures, not observations of a running original VM. Byte-storage differential cases cover all four destination modes. An independent Python instruction/condition-code model checks1870 emitted cases, including unknown observations and precise stop points. ELF evidence contains9 bounded ranges/1732 bytes,25 exact leaf instructions and16 direct call targets; two evidence files regenerate identically.

Existing ScriptStartup, FixedNpcEntry, OwnedRegionMember and default Lifecycle sources are pinned as unchanged. The prior static registry contract remains independently testable. No source array, region, actor, script runtime, registry membership or world-ready state is produced. No gameplay, default scheduler, existing producer, test source or shared production file changes are part of this slice.
