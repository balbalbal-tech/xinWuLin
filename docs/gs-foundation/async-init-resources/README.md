# Actual Async Init/UnInit resource functions

This slice implements internal resource operations for the existing actual managed `KG_AsyncSocketStream` and tests them in explicitly isolated own-loopback fixtures. It does not add a production accept-success facade. The formal accept path still requires construction, real epoll ADD, Init and ownership transfer in that order. The fixture executes the independent Init/UnInit functions without claiming that outer accept path, event registration, callback execution, receive compatibility or readiness.

The fixture uses the existing native accept and real fixed mode0 setup. Candidate access proves that exact candidate's successful setup and stores its actual native 16-byte peer, original acceptor receive/send parameters and mode0/identify2 selectors. It copies both setup outputs from the candidate's real committed fields. The body is obtained through a new ownership session on the existing unpublished arena, never through `NewBodyForTest`. No production operation calls test getters, reflection, payload-copy substitutes or supplied callbacks.

## Fixed ownership interfaces

All new entry points are internal. Candidate public methods remain copied endpoints and Dispose. The core is `NewLinuxAsyncResourceCore.Recovered_Init(session, access)` and `Recovered_UnInit(session, access)`. `NewUnpublishedAsyncArena.NewBorrowForResources(realOwner)` and `NewLinuxAcceptedCandidate.NewBorrowForAsyncResources()` create sealed, thread-affine sessions/accesses with private constructors. The lock order is candidate, arena, buffer allocator. They are synchronous and require disposal on their creating thread.

A stream records the actual candidate object participating in its first admitted attempt. The candidate likewise records the actual body. Foreign UnInit, repeated Init and the same candidate offered to another fresh body reject before source writes, allocation or Release. Admission errors leave the prior state intact. Once Init begins, a failure consumes that body's one NEW attempt, preserves the actual field prefix and leaves the fd with its caller. Full UnInit is not used for a failed Init.

Monitor is reentrant. Public candidate Dispose, unpublished-owner Dispose and arena Dispose therefore explicitly reject while the corresponding access/session is active; no owner is dropped by the refusal. Internal UnInit closes only through its matching active access. If the caller retired that same candidate between sessions, matched cleanup can still release the buffer and retire the source fd field. It uses the same already-retired SafeHandle and never re-closes the old integer. This is a NEW managed ownership safeguard, not proof of a second original close call. Public fresh inspection refuses a resource-bearing body so it cannot become an initialized-fd exposure API.

Sessions retain ownership context, not source references. The arena privately owns one real `Recovered_KgBufferAllocator`, created on its first resource session. Its NEW bounds are at most the arena's 1..32 objects in buffers and references, payload at most 65,536 bytes, and total backing at most 2 MiB. Every body includes eight backing headroom bytes. Thus 31 maximum payloads occupy 2,031,864 bytes and fit; 32 would occupy 2,097,408 bytes and do not fit. The allocator performs actual allocations/releases; no resource success is inferred from a flag. Arena shutdown occurs only after source resource fields and actual buffer ownership are empty.

## Actual source order

`0x4ab6d8→0x4aa2ca` supplies this, fd, actual peer, receive bytes, send bytes, Outgoing, then stack Incoming/mode/identify. A further supplied zero slot is not read by the complete Init function; no role is invented for it. The closed profile already proves a live non-invalid fd, non-null 16-byte peer and positive source sizes. The source's invalid-fd/null-peer/zero-size branches are known statically but cannot be fabricated through these ownership-validated interfaces.

1. Write both peer QWORDs at +0x40/+0x48, -1 sentinels at +0x30/+0x38, zero cursors, and actual outgoing/incoming states at +0x78/+0x7c and +0x18/+0x1c
2. Run real `fcntl(fd, F_GETFL=3, 0)`, OR0x800, then real `fcntl(fd, F_SETFL=4, flags)`. The first failure does not short circuit the second call; only second result0 produces helper1
3. Actually allocate the receive buffer, store its owned reference at +0x58, call actual GetSize and store +0x60, obtain its real DataIdentity and store +0x68
4. Store fixed non-callable Encode/Decode symbol identities and identify2's null outgoing/Verify incoming identities. This selector behavior does not invoke the functions
5. Run real `setsockopt(fd, SOL_SOCKET=1, SO_SNDBUF=7, &actualSendBytes, 4)`. Only after a result other than -1 write the real descriptor at +0x28 and zero at +0x98

Private fcntl/setsockopt bindings use the existing process-held pinned system libc and its resolver. DangerousAddRef spans only each actual syscall helper and is released before caller cleanup or field reset. The same blocking accepted Socket wrapper is retained; actual F_GETFL, rather than a cached framework property, proves the nonblocking change. SO_SNDBUF readback is observed without assuming that the kernel equals the requested value.

A source helper/native failure produces Init0. NEW admission, budget, allocation and injected exceptions remain exceptions. Actual factory-null and rare fcntl/setsockopt/close errors are not manufactured or claimed as runtime observations. Pure error-predicate/fd0 cases are explicitly models.

## Failure and UnInit

Init failure at `0x4aa4b4..0x4aa509` Releases only the buffer reference actually obtained. Its +0x58=null store is conditional on that Release; +0x60=0 and +0x68=null are then written. It does not clear committed states/symbols, undo nonblocking, write +0x98 or close the caller fd. The fixture verifies the body can then undergo direct destruction before the caller closes the candidate.

Full UnInit follows `0x4aa50e`: clear transform and identify states/symbols, actual buffer Release, conditional +0x58=null, then clear size/data/cursors. If source fd is not -1, close through the matching actual owner, then write -1. Finally write +0x98=0. A NEW mid-cleanup failure preserves the reached prefix and actual remaining ownership. A later matching UnInit resumes safely: a released buffer is not released again, and a retired Socket owner is not re-closed. A deliberately active real data borrow demonstrates that a rejected Release retains the exact buffer and socket until the borrow ends.

The existing candidate's normal-domain linger(1,0)/Socket/SafeSocketHandle disposal remains the actual close adapter. Native rare close/linger errors are not observable as a reliable raw close result through that framework interface. Managed retirement and actual normal F_GETFD closure are reported separately; there is no raw integer close retry. Finalizer behavior is not claimed as a runtime observation in this suite.

## Scalar, managed and symbol observations

`NewSourceStoreWitness` now distinguishes RawScalar, ManagedBinding and OriginalSymbol. Legacy constructor, fresh cleanup, destructor and literal null stores retain their numerical values and masks. Non-null +0x58/+0x68 writes bind the real owned buffer/data objects; they have no invented native numerical address. Non-null callback fields store verified, immutable original symbol identities, never CLR/native executable pointers or delegates.

For managed and symbol bindings, witness Value is null and the corresponding old raw-null knownness bits are cleared. A later actual null store restores numerical zero and raw knownness. The normal path therefore measures 144 raw-known bytes after construction, 108 after Init and 148 after UnInit. Binding identity is observed separately from raw numeric byte knowledge. The existing fixed-capacity observer remains nonthrowing on saturation. Actual allocation, getters, native calls, Release and close are still executed; richer observations do not replace those steps.

## Type identity and evidence migration

AsyncStream references only TransportBuffer. SetupSend references AsyncStream, SetupPayload and SocketStartup. Main excludes AsyncStream source alongside the four existing excluded directories, so all consumers use one actual Async DLL identity; main unsafe remains disabled. Seven existing production files are the exact shared scope recorded in `baseline.json`.

One additional approved test-file delta replaces only the old Async scope assertion that required no project reference/buffer support. Its before hash, complete reversible old/new function and current hash are in `evidence/test-scope-migration.json`. The other six original static tests remain textually unchanged. The original seven run against the untouched before graph; the current seven retain native/Ready exclusions and check the exact new XML reference/Compile lists. No old frozen report was rewritten.

## Validation

Use the approved SDK environment, `DOTNET_GCHeapHardLimit=0x20000000` and `DOTNET_PROCESSOR_COUNT=2`, then:

```
bash tests/GsFoundation.AsyncInitResources/run-tests.sh
```

The new executable suite uses owned loopback only. It covers normal resources, all admitted Init injection prefixes, retry admission, foreign and duplicate pairing, same-thread disposal refusal, wrong-thread access, actual partial UnInit, retained-buffer refusal, aggregate backing budgets, and natural descriptor reuse without closing stdin or unrelated resources. The actual source hierarchy/reference count remains intact. Static proofs read the pinned original ELF as bytes only. Original GS/vendor/Lua, world-derived inputs and column16 are not executed or altered.

Final validation: Debug and Release each pass 9 scenarios / 492 assertions with 51 actual own-loopback candidates. Nine prior suites pass both configurations against before/current sources, including sender isolated binding modes (44 prior runs in total). The 38 corresponding baseline builds have zero warnings/errors. All 18 mutants compiled and exited nonzero; some observed terminal errors are cleanup refusals that may mask earlier failures. No claim is made that each intended primary assertion was the terminal failure. Compilation failures and timeouts do not count. Static checks pass 5 new, 7 original-before and 7 explicitly migrated-current tests. Latest-main clean integration belongs to parent acceptance and is not claimed here.
