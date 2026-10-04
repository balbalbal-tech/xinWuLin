# Fixed base-library registration prefix

This slice performs the first eight actual registrations from the GS base-library table. It begins the ninth registration (`foreach`), retains its real closure and interned string, and stops at the first unsupported node collision. It borrows the same completed `Recovered_ColdStartup` receiver and its actual global context; it does not construct replacement storage or run GS, Lua, registered functions, native allocators, scripts, EH or GC. Full base-library opening and the script VM are not complete.

The fixed decoded ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The accepted Lua-content baseline is `1a452dd8415213dba2c82a8d664ca7ba4ba878ec`; this staged candidate began verification against target HEAD `fdba32d`. HEAD advanced independently to `c17d743` during review; all315 pinned dependencies still matched exactly. This stage did not modify target. Exact dependency bytes, whole before snapshots, bounded disassembly and source/model witnesses accompany the code. Disassembler labels near addresses are not recovered function names.

## Source path and implemented effects

Host `f67f46` calls cold initialization at `f67f5b`, stores the returned receiver at host+0, and, when nonnull, opens the base, IO, string and math libraries in that order (`f96bd0`, `f993bb`, `f9bd8f`, `f99c36`). Only afterward does it construct the host+38 KLua object. This candidate implements a bounded prefix of the first library; it does not advertise a completed host.

`f96bd0` passes the fixed table at `1c1dd80` and count35 to `f9fb53`. All35 record bytes and original NUL-terminated names are verified; the last two GS entries are `usepack` and `curpack`. The managed implementation exposes no arbitrary registration entry, function delegate, native function pointer or Ready flag. Its fixed enum identities represent source addresses as data.

For each reached entry, the prefix allocates and publishes a real zero-upvalue closure on the same +48 chain, charges32 to the same +b0 counter, pushes that held closure to the actual stack, then writes its fixed function identity and kind. Only a normal push proceeds to `f86223`: capture the actual top, intern the exact name and finish any required string resize, perform the actual context lookup and tag dispatch, write the actual global value, pop to captured top−16, and increment the original loop counter.

The completed cold receiver has selection+ d8=0 and auxiliary+ e8=−1. The signed `jle` at `f929fd` skips the auxiliary lookup; **e8 is never rewritten to0**. Context0 is the actual initial table, which differs from the later reference-table allocation root. A nil lookup uses the source-cleared dependency pointer and actual tag1+20 null method. Existing `_ERRORMESSAGE` uses actual function tag5+20. Unknown or nonnull method bytes remain unsupported.

The reached fixed entries and main indices are:

| Index | Name | Function identity | Main index | Result |
|---:|---|---|---:|---|
| 0 | `_ALERT` | f950f4 | 15 | New nil-main insertion |
| 1 | `_ERRORMESSAGE` | f95143 | 6 | Existing-value direct copy |
| 2 | `call` | f95ce0 | 19 | New nil-main insertion |
| 3 | `collectgarbage` | f95a5a | 22 | New nil-main insertion |
| 4 | `copytagmethods` | f956f1 | 13 | New nil-main insertion |
| 5 | `dofile` | f95c7e | 20 | New nil-main insertion |
| 6 | `dostring` | f95bdd | 16 | New nil-main insertion |
| 7 | `error` | f95559 | 24 | New nil-main insertion |
| 8 | `foreach` | f96181 | 22 | Collision stop before f8fa4f |

The `_ERRORMESSAGE` replacement follows the original same-context direct TValue writes at `f92cd4` and `f92cdb`; it does not call the hash setter. The original `f8e328` closure remains held by the same closure owner. Neither unknown node padding nor symbolic pointer bits are invented.

`foreach` collides with the already inserted `collectgarbage`. The candidate stops at `f8fa4f` before any key/value write, pop or loop increment. Firstfree31 and the32-node table remain unchanged. With the default10000 raw stack argument, the retained state is eight completed entries,27 strings,10 closures, stack top1, and source+b0=164607. The library added648 to+b0; the earlier cold threshold+a8 is unchanged. `OriginalLoopReturnedNormally` and `NativeFunctionBodyExecuted` stay false.

## Failure and lifetime boundaries

A resource-budget stop preserves every reached source effect. Closure-budget rejection occurs before allocating that entry. String-budget rejection retains its pushed closure. An actual post-insertion string-growth budget failure retains the inserted string/count/accounting and pending resize receipt, without claiming a normal intern return. Even the direct existing-value path rejects an incomplete same-owner string producer. Node-reference budget and full-stack stops likewise retain their actual prefixes.

The prefix is a NEW one-shot, same-thread exclusive borrowed adapter. Its claim stays attached to the cold receiver after adapter disposal, so disposal cannot permit retry. Detection is not a synchronization guarantee. Trace/receipt capacity is bounded in advance. Managed allocation/argument/ownership exceptions follow an explicitly NEW terminal policy; they are not original allocator, setjmp/longjmp or GC outcomes. Private corrupt-state fixtures in tests exercise guards, and are not source producers.

`Recovered_BaseRegistrationPrefix.Dispose()` drops only adapter receipt references. It never releases or rolls back borrowed strings, closures, stack, nodes, context or source accounting. Actual `Recovered_ColdStartup.Dispose()` owns those resources. Tests verify cold aggregate cleanup after the ninth collision, rejected string growth, actual pending context operations, early table-owner disposal, and early disposal of every exposed resource. Pending operations are released by the accepted aggregate cleanup path, not by a fabricated original unwind.

Collision/firstfree scanning/rehash, entries9..34, `_VERSION` string TValue and the four one-upvalue compatibility closures, later library opening, KLua instance/registry setup, function execution, scripts, original error handling and GC are outside the implemented prefix. This is not VM-ready or full-server acceptance.

## Exact compatibility and bounded verification

Only two existing production files change through five reversible increments: StartupClosure gains nine fixed enum identities and two `partial` declarations; TableNodeStrings gains `partial` and widens its existing identity guard to the proved fixed zero-upvalue identities. The old startup error-reporter producer and existing node-write bodies remain otherwise byte-for-byte unchanged. Three new partial/composition files contain the new behavior. No old test source, project file or historical manifest is rewritten.

Run `tests/GsFoundation.LuaBaseRegistration/run-tests.sh` with `GS_ELF` pointing to the fixed ELF and `GS_FOUNDATION_REPO` to an exact before or reviewed after foundation. `DOTNET` selects the .NET8 executable if needed. The runner uses serial Release builds and disables shared compilation. In the constrained recovery environment, source the official shared tool environment and set `DOTNET_GCHeapHardLimit=0x20000000` and `DOTNET_PROCESSOR_COUNT=2`.

The bounded runner validates315 exact baseline files, reverses both whole shared files, accepts only the pinned after manifest/source/evidence set, and tests rejection of mixed, unknown, missing and extra sources. It rebuilds and executes the new suite, both directly affected original test programs against before/current, and the actual cold startup suite against before/current. Original JSON outputs must be byte-identical. It also executes the new default ProjectReference graph, regenerates the original evidence, runs the independent base source/accounting model, and invokes the accepted cold source/model verifier on its exact prior graph using newly emitted vectors.

Earlier recursive historical build matrices are deliberately not rerun or relabeled as new executions. The final measured results are in `evidence/acceptance-summary.json`. The unchanged old strict aggregate runners still reject unreviewed later source sets; this exact bounded compatibility entry point is the supported review path for this slice.
