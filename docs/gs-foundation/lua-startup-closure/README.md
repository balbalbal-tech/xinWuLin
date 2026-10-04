# Actual startup zero-upvalue closure

This slice completes the bounded normal source operation `f85b35(receiver, f8e328, 0)` using a real owned closure, the already held stack and the same TableOwner accounting. The exact startup function identity is stored as data. There is no executable delegate, callback invocation, script execution or VM-ready state.

## Source correction and finite boundary

`f85b35` is **not** a protected callback executor. Its complete43-byte body calls `f92498`, which calls `f923ae`, then stores the supplied function identity and WORD1 into the returned closure. The passed `f8e328` body reads argument1, uses `(no message)` when necessary, and calls the diagnostic output function with `error: %s\n`; this slice never executes it.

The real protected initializer is the different outer call at `f8e737 -> f89b9d(receiver, f8e38b, &size)`. The protected body calls `_setjmp`, invokes its actual supplied function only on the zero return branch, and preserves/restores recovery state in the original order. These instructions are included solely to establish the correct boundary. Protected execution, error transfer, exceptional cleanup and receiver completion are not implemented here.

All machine code is read from the fixed decoded ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The evidence contains11 bounded ranges/1,335 code bytes,38 literal bytes, and40 separately checked instructions. Exact symbol-table entries do not name the functions at f85b35/f92498/f923ae/f89ce4/f8e328/f89b9d. Nearby disassembler labels are not adopted as names.

## Actual objects and source order

`Recovered_StartupClosureOwner.NewUninitialized(stack)` borrows the actual StackStorage and its actual TableOwner. Its +48 fragment starts unknown. `Recovered_InitializeAtF8e648()` performs the actual source QWORD-null root store. It does not import a claim that a full receiver was initialized.

The zero-upvalue operation `Recovered_PushErrorReporterAtF85b35()` has no function or count argument. It admits only the fixed startup function identity and n=0. Its normal path performs:

1. `f89d14`: allocate the actual32-byte closure requested by `(signextend(n)+2)*16`
2. `f89d29`: next+8 becomes the old +48 head; `f89d35`: publish this exact object as head
3. `f89d41`: mark+10 becomes this object; `f89d4e`: WORD+1a becomes0
4. `f89d68`: add32 to the same TableOwner's uint64 accounting, retaining wraparound
5. `f923d3/f923ef`: re-read top and perform the real top-minus-zero store; the original descending capture loop executes zero iterations
6. `f92445/f92450`: re-read the actual top for each store, write the same closure payload and DWORD type5
7. Compare actual top/limit; on normal continuation, re-read top and advance16 at `f9248a`
8. Only after the stack helper returns normally, write fixed function identity at `f924c8`, then WORD+18=1 at `f924cf`

The closure owns actual32-byte backing plus32 evidence bytes. Padding+1c..1f remains unknown. Pointer fields contain actual typed identities; their numerical native pointer bytes remain unknown. The first next pointer is a proved null. The function field is a fixed symbolic source identity and never a fabricated CLR address or callable stub. Stack padding+4..7 stays unknown. One actual closure is shared by the head chain and stack slot, and reusing a symbolic identity never collapses distinct allocated objects.

## Normal and stopped results

Results separate completed source writes from managed outcome. `OriginalPointerReturn` stays null because no original native pointer was observed. A full stack preserves the published closure, next/self/count writes, source charge32, top-minus-zero store and slot payload/type. Its first `f88cca(1)` error prefix writes limit+40 and then stops before unimplemented `f89a38`. Top is not advanced; function/+18 are still unknown. The already advanced-limit branch stops at `f89a75` before a further limit write. Neither path means successful stack capacity growth.

The stopped operation blocks replay and the earlier table-to-stack producer on that stack. An earlier unresolved table-push error likewise prevents this operation from bypassing its boundary. Unknown stack state or stale borrowed owners produces explicit NEW unavailable outcomes. No missing input becomes zero or a valid native return.

NEW count/backing/metadata admission runs before allocation or source writes. Allocation failure before publication cannot forge the original `f8b008` error return; original allocator/error transfer remains unimplemented. Metadata successfully front-loaded before a later failed object allocation may remain owned by the stack and is released with it. There is no test that forces real process OOM; bounded allocation rejection, exact boundaries and the source error-call boundary are tested.

## Ownership and budgets

The profile requires single-thread exclusive use of the shared fragments. A claim prevents duplicate closure owners on the same actual TableOwner; observed state-drift checks are NEW admission rather than a concurrency/security guarantee. An incomplete fresh table excludes another accounting mutation. All required allocations in the reviewed implementation occur before original-order head publication and charge. Source review covers that interval and the helpers. Compiled IL separately checks the post-charge caller region, the direct stack-operation body and repeated top reads; it is not a transitive allocation proof.

Closure count and actual raw/evidence backing are bounded separately from source accounting: native request/charge32 versus64 bytes of managed raw/evidence storage per closure. Stack reference metadata totals `capacity * (2 * IntPtr.Size + 1)` for table references, closure references and write flags. Native stack backing remains separately owned. CLR object headers, per-owner fields and bookkeeping overhead are not included in these exact backing totals; object counts are capped independently.

`Stack.Dispose` actually drops the stack's closure references and backing but does not dispose the independent closure owner. `StartupClosureOwner.Dispose` actually releases its entire owned closure chain, including an unfinished full-stack object, but does not free TableOwner tables, clear stack slots, undo historical b0 accounting or claim original GC/destructor semantics. The caller must dispose each owned resource. Remaining stack references may truthfully identify already released closure objects until the stack is disposed or overwritten. Borrowed Stack/TableOwner early disposal rejects initialization/new pushes; own closure cleanup still works. CLR retention is not restored collector behavior.

The two actual typed-slot replacements are tested: a closure overwrites the old popped table slot reference without releasing the table retained by reference record0, and a later table write drops an actual old closure slot reference without releasing the closure chain. The second direction uses a labeled private observed-position fixture because this slice does not add a general pop/set-top producer.

## Exact shared change and compatibility

Only `server/GS/LuaFreshTable/Recovered_StackTablePush.cs` changes. Before SHA256:
`7a393bfddbcf1a791cc603e8df740e7aa72597d366a5806cec883ff86dc6fc54`

After SHA256:
`d29398c00debcbe1015c6b026d28122e7a9c05a68e8f86386bcd48011d225e71`

The complete before snapshot and a three-part exact reversible delta are supplied:

- Pointer-byte observation accepts the extra closure-reference flag
- Existing table payload write clears an actual old closure reference first
- Existing stack-reference release also drops the actual closure-reference array

All added implementation lives in `Recovered_StartupClosure.cs`. Project files, stack initialization, old source checkers, original manifests and old C# assertion sources remain unchanged. No public arbitrary charge setter or executable function parameter is introduced.

Run after loading the existing .NET8 environment:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/path/to/foundation-repository \
bash tests/GsFoundation.LuaStartupClosure/run-tests.sh
```

All outputs are under this repository's ignored runtime directory. The aggregate validates the exact reviewed before/after variants, reconstructs221 historical files byte-for-byte, runs the unchanged previous reference-record aggregate on that exact source-only historical snapshot, and separately runs all12 unchanged prior C# suites against the current assembly. It compares31 old behavioral JSON outputs, runs strict compatibility rejection tests and a default project-reference build, and regenerates bounded ELF evidence. Old strict runners deliberately reject the new assembly source set; they have not been weakened. Historical proof and integrated behavior are reported separately. No original packages, assets or ELF copies are made.

The direct suite covers180 independent modeled events, actual table -> reference0 -> pop -> closure identity, byte knownness, accounting wrap, first/full-stack failure ordering, budgets, stale lifetimes and real disposal. Private fixtures are labeled and do not claim a restored producer. Full server integration/build is a separate parent acceptance step.

## Next actual boundary

The next startup call is `f86223(receiver, "_ERRORMESSAGE")`. It interns the real string through `f8f065`, then calls `f92c3d` for the actual global-table write and only afterward pops the stack at `f8626f`. Table lookup/insertion and possible tag-function dispatch in that path remain separate prerequisites. No global, error handler, script registry or VM is marked ready by this slice.
