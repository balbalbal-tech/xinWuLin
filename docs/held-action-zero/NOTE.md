# Finite action0 leaf bound to actual held authority

This adds only FiniteHeldActionZero.cs plus focused tests. It depends on the already delivered Recovered_NpcActionZero and the MetricSpatialBinding split. No existing authority/heartbeat/spatial file is changed.

## One actual backing, no mirrored execution

InstallHeldActionZeroAt5aaec6 requires the exact Recovered_NpcFreshConstruction object already claimed by this FiniteWalkAuthority, matching current root revision, live registration and undisposed lifetime. It holds existing state.Gate, uses existing Enter/AssertFiniteCommitOwner guards, reserves an authority mutation epoch and clears pending plans. It refuses metric!=null before source writes: changing native action while a NEW route remains moving would violate current invariants.

A private temporary address facade maps one logical address to that exact bound object. It is explicitly not the native allocation address. Every source read consults current authority.state.Data; every source write replaces only its indicated field on that SAME authority.state.Data. Existing HeldCurrentBridge therefore exposes exactly the resulting action/callback/158 bytes through the held root's current API. There is no copied WalkState, constructor-history readback, alternate attributes dictionary, queue reconstruction or spy memory in production.

The facade supports precisely action140 and actual A[C2] reads, action140/148/150/158 writes, and the original idle callback table. Unknown action/C2 throws when reached, with source prefix retained. No initial values or empty members are manufactured. Ordinary idle0/walk1 with known C2 bit0 clear is a completely executable supported domain. C2 bit0 set reaches an explicit unsupported real setter boundary AFTER action/callback writes but BEFORE158. Action27 business and old7/21 remain unsupported; no successful no-op provider is installed.

## Original callback table bytes

The static source file was rehashed: SO2GameSvrD.unpacked.elf SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

objdump -s --start-address=0x1c225c0 --stop-address=0x1c225d0 shows .data.rel.ro:

1c225c0 5ec85b00 00000000 00000000 00000000

The private 16-byte table is exactly these bytes, decoded little endian at the two separate reads. Thus callback148=5BC85E and adjustment150=0 are fixed source bytes, not fixture guesses. The outer leaf still preserves write140 -> read/write148 -> read/write150 -> C2 handling -> byte158 order. Original ELF was not executed.

## Current-scope completion

The authority wraps the action leaf's unforgeable outstanding-reference receipt. Its own sealed receipt records exact held root, actual Data reference, root epoch, FIFO MutationVersion, native world revision, metricSpatial reference and metric-world revision. Consumption checks this exact outstanding wrapper on the same authority, same supplied root, current live registration, no metric state, all captured scopes and the underlying one-use receipt. It clears its outstanding wrapper when consumed or found stale. New installation attempts clear prior receipts even if the attempt refuses. Queue mutation invalidates even where root revision does not move. Source action/other state replacements and epoch changes cannot pass an ABA restore; terminal registration invalidation/disposal also rejects.

These are NEW managed safety fences. The receipt proves action0 installation reached final158 on this actual current held authority. It does not prove immediate13's gate/stamps, companion work, destination insertion/occupancy, map events, or an actual source call opportunity. It is not a metric route retirement API. The surrounding coordinator must still prove those stages and consume under its lifetime/current authority ordering. Host Portal, route cancellation, transfer readiness and native ownership claims are unchanged.

## Validation and remaining boundary

35 focused checks pass, Debug0 warnings/errors, natural exit0. Tests construct actual recovered held objects and import explicitly labeled current fixture observations using the existing binding API. They then call the production bridge (no spy-memory injection), verify the held object's current bytes and authority snapshot agree, and verify the same FIFO identity, queue contents/version, C/S records, A99 and stop counters remain untouched. Test-only reflection reads FIFO object identity; it does not mutate production state.

Checks cover idle/walk completion, C2 set/unknown partial failure, unsupported7/21/27, exact root/revision refusal, foreign/replayed/stale receipts, queue-only mutation, a new install, current observation mutation and registration retirement. The C2 and27 business providers remain explicitly unavailable. These tests prove real managed authority mutation and source-order preservation, not production NPC admission or a live original-GS transfer.
