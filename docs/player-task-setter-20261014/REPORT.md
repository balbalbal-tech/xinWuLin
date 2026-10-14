# Isolated GS Player task-value setter recovery

## Decision and scope

This adds a finite, source-derived `Recovered_PlayerTaskSetter` component and an executable test harness. It recovers the `KPlayerTask::SetSaveVal` top-level body at `7e6212`, raw task getter `7e61e2`, config slot leaf `7ed06c`, mission object collection accessor `4f246c`, and the small live mission-ID wrapper `76997c`.

It is not a complete task system, ready-to-run Player visit, initialization/binding provider, admission decision, production Host integration, database consumer, mobile packet adapter, or network sender. No original GS executable was run. No repository or Library write is part of this candidate.

The finite frontier is explicit: initialized live storage, actual configuration loading, `74401a` mapping, exact mission pool resolution, synchronous mission callbacks, event-center getter/dispatch, both diagnostic calls, and captured native sender invocation. Constructor arguments are mandatory and there are no default implementations. A provider must throw when its required state or behavior is unavailable; zero is allowed only for a genuine source zero result. The only implementations in this candidate are strict test doubles.

## Source and dependency identities

- Original study: SHA256 `55c5c1da83bf3800c152727b6efaf7726d151b1e1cfdcc5ec343177a00933762`; original study reference `6f61c43b1740207e63e00a19f938916abeff7d65`. Every listed study file hash was rechecked.
- Original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All eight retained ASM slices, including the additional getter, were checked byte-for-byte against ELF load segments: 1,693 bytes. This is static comparison only.
- Existing module dependencies were fetched read-only at fixed main `260ac26e1c9de649b2320e49d664c5902c2663c8`. Their returned Git blob identities were independently recomputed from exact UTF-8 bytes. `FIXED_MAIN_DEPENDENCIES.json` records all four source/project files and URLs.
- The existing `IExternal_PlayerCallbackMemory` is reused unchanged through the real `GsFoundation.PlayerPreCheckerCallbacks` project. Its real transitive `IntrusiveLists` project is also unchanged. No new setter interface is added to an old module.
- `PlayerChild3a8` fresh-construction observations do not establish live 36-slot contents; this component never uses those observations to fabricate empty slots. Generic actor-pool APIs likewise do not establish the exact global `+12a9f8` mission pool.

## Preserved top-level semantics

1. Signed task keys outside 0..65,535 return 0 without memory/configuration access. Valid task slots use 4-byte stride. The raw getter returns the live signed 32-bit value, including at both inclusive boundaries.
2. The setter captures old task value before calling configuration. The config getter is mandatory; its slot getter reads a DWORD at `config + 8 * key`.
3. Access mismatch performs a second configuration-get and slot-read. It formats that fresh second value, calls log `f6029c(3, message)`, then diagnostic `8d5b38(1, message)`, and returns 0. No raw task store is reached. A failure of either diagnostic boundary propagates; the second call is not assumed to be harmless logging.
4. Access match commits the requested DWORD even for same-value writes. Owner is read at task `A+40808`, where known source task base is `A=P+68f8`, hence owner at `P+47100`. This is distinct from the save-queue timer member `M=P+47120`, owner `P+87130`.
5. If initial owner is nonnull, all slots 0..35 are considered in order. Owner is reloaded for every iteration. `76997c` calls mandatory `74401a(child+68, 0, slot)`; a positive mapped index selects `child+2a8+20*index`. A positive first signed record read allows a second fresh signed read, which is directly returned. The top-level caller separately checks the returned value is positive. No mapping/record contents are fabricated.
6. Every positive mission ID reloads global and pool `global+12a9f8`, then invokes the exact resolver boundary. Null resolution skips that slot. Otherwise current task storage is captured before computing object+10, then mission dispatcher receives `(object+10, 0x20001, key, current, originalOld)`. Synchronous callback mutations are visible to later iterations. Same-value writes still run eligible callbacks.
7. `needSync != 0 && originalOld != originalRequested` captures fresh owner before getting event center. Dispatch receives `(center, capturedOwner, "sddd", "event_player_taskvalue_change", key, old, requested)`. Null owner does not suppress this event. Post-mission storage changes do not replace requested.
8. Sender guard reloads owner for null check, then reloads owner again for the signed link read, and only then checks needSync. A needSync0 call can therefore still fail on unavailable reached link storage. The native 9 bytes contain `50`, key DWORD LE, original requested DWORD LE. Sender pointer is loaded from fresh global+130b20 before the final fresh owner/link read. There is no second validity guard on this final recipient: it can differ, including becoming negative. Missing final storage or captured sender is a reached failure, never silent success.
9. A normally completed permitted-store path returns 1 even if no optional effects run. A callback/provider exception leaves the committed prefix; no rollback, retry, event coalescing, ACK wait, transaction wrapper, or caller-abort semantics are added. Source callers that ignore return0 remain outside this component.

## Precision reconciliation

The original study and pins are preserved. Independent `PRECISION_ADDENDUM.md` confirms two details compressed by the initial report: separate sender null/link owner reloads before the needSync check, and `76997c`'s uncached second record read. Exact addresses are retained there and in the ASM. The second record read may be 0 or negative even when the first was positive; the caller then independently skips nonpositive IDs.

## Explicit NEW differences and requirements

- Opaque address arithmetic is checked rather than wrapping into invalid native memory. Overflow is a managed safety failure with the already-committed prefix retained.
- Invariant managed string formatting replaces unbounded native sprintf. Text, spacing, order and signed decimal arguments remain exact; native buffer overflow is intentionally not reproduced.
- Source-address values identify caller-provided mappings and live storage; they are not dereferenced by the .NET process. Actual byte/storage initialization, lifetime, owner binding, callback implementation, and synchronization are the integrator's obligations.
- Reached provider failures propagate. No general concurrency or thread-safe execution is claimed. Synchronous callback-driven live changes are deliberately supported and tested.
- Native opcode `0x50` is retained solely as source evidence at the mandatory native sender boundary. It is not a jian2Code mobile opcode, not registered in any mobile protocol table, and not emitted through a real socket. Mobile layout compatibility remains a separate evidenced integration task.

## Verification evidence

`TEST_EVIDENCE.md` records final results. `BUILD_INPUTS.json` binds final compiler input bytes, project references, configuration and the fixed-main dependencies. `PDB_CLOSURE.json` verifies each final test-directory DLL's CodeView identity against its portable PDB, verifies the DLL's embedded SHA256 PDB checksum with the ID bytes zeroed, and verifies every PDB document SHA256 against retained actual source bytes (including generated input files). Execution logs hash the exact test DLL that was run. Semantic mutation runs must build successfully and fail the intended behavioral assertion; original source is restored before final Debug/Release rebuilds.
