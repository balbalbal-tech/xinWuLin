# Same-server transfer immediate13 shell

Static source only: SO2GameSvrD.unpacked.elf SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Source PCs: 640DED; 5AB1B0..5AB352; 5ABDEE..5ABDFD; 5AC9EE..5ACA44; 5B6276..5B63DE; 5CDF62..5CDF7F; 4B9F08 and 4D4906. No old ELF execution.

## Delivered leaf

Recovered_PlayerTransferStop exposes only the exact transfer call N,13,0,0,0,0,0, plus its nested stop shell. It reuses IExternal_PlayerCallbackMemory and IExternal_PlayerCallbackBoundaries instead of adding alternate NPC/Player stores or pools.

1. Read flags1448; reject04000000. Then reject action20; then action5/6 because fifth argument is zero. Original separate reads and short circuit remain. Rejection performs no stamps, companion work or counters.
2. Read frame-owner GOT1E8DF68 and call mandatory4D4A8A; write18E4. Independently read global GOT1E8E4C8 and global+1C; write18D8. Follow-up inspection of4D4A8A at4D4A92..4D4A99 proves its owner parameter is unused: it also reads that same global+1C. These are distinct read operations, not distinct physical clocks. They can differ only if that producer changes between reads. One actual source-global-frame provider may serve both calls, but it must be read twice in source order, never cached once. Existing NewCommitImmediateCommandStamps uses the controlled NEW accepted-frame binding; using it here still requires proof that its provider represents this actual global frame and that the original call/read ordering is preserved.
3. The common prefix reads OwnerIndex13C. If positive, it reads it again and resolves actual global PlayerPool+12A9E0 through existing4D4F3C boundary, even though case13 ignores the returned pointer. Removing this lookup would hide an unavailable dependency after stamps. Null returned by the actual pool call is not turned into fabricated Player data.
4. Mandatory5B628A..5B63A6 companion provider, then write18B0=0, write18C4=0, then mandatory5AAEC6(N,0) action provider. These are required synchronous calls with no fallback/no-op implementation. The companion provider includes the actual Player/companion lookup and command1 enqueue or record clear where applicable. A real known no-companion branch can return without mutation. Action provider includes old-action-specific business work, callback table, attribute setter and dispatch158.
5. Case13 ignores5B6276's return1. Local result initialized0 remains0; there is no6494B0/PC27 call. Caller640DED ignores the original return anyway.

Diagnostic enum GateRejected/Case13Returned is NEW and is not the native integer return or a transfer-success receipt. Critically, Case13Returned does not even prove action0: 5AAEC6's old action27 branch (5AAEE2..5AAF08) can return before installation. Never cancel a metric route based only on this diagnostic. The ordinary-walk path requires proven completion of action0/callback tuple/attribute side effects/158 first.

## Deliberate boundary

This is a composable shell, not a live Host transfer. Missing live memory, pool lookup, companion business or action provider throws at its actual stage. Earlier writes and callee effects remain; no validation hoisting, rollback, synthetic zero or catch-and-success occurs. Calls are serialized and non-reentrant. Checked opaque-address arithmetic is a NEW guard.

Existing WalkDispatcher.NewStop is a finite typed helper requiring a known no-companion domain and refuses A[c2] setter after action/pair writes. FiniteWalkStep.Stop assumes an already checked profile. Neither is a general implementation of the mandatory business providers. This batch does not duplicate or weaken those helpers, nor claim providers have now been bound. Later finite adapters can reuse them with actual domain evidence and must retain their failure prefixes.

Place640DED after same-NPC destination insertion/occupancy, before old/new Player region lists. Pretransfer4E1E32 remains earlier than destination-coordinate validation. No PC29 tail invented; no Host Portal caller, map events, region migration, ordinary action adapter or metric detachment is enabled. The shell never writes FIFO144C/count/head, current12F0/successful1320 records or A99 speed. Required business providers can have their own source effects; no blanket purity claim applies to them.

## Checks

Debug standalone test builds against the existing callback/list assemblies. 26 checks cover each gate, first-gate short circuit, independent stamps41/42, ignored actual null Player lookup, exact callback/write sequence, zero-owner lookup omission, native-return/stop-success distinction, unchanged FIFO/current/successful/speed sentinels, and faults at frame/global-frame/pool/companion/second-counter/action stages preserving prior writes. Providers are explicit spies, not production business implementations. This establishes shell ordering only, not end-to-end transfer.
