# AcceptNpc local-expiry feedback: controlled core verification

## Change
After the existing ready/position/catalog gates, remember whether pending/menu state exists, then call State.Accept exactly once. If that original call returns false and both state slots are empty, retain the original narrow close and add a notice only when state was previously active. The notice describes local expiry; it does not endorse a stale or invalid reply.

Expiry remains before correlation in the unchanged State.Accept implementation. ReadNpc, deadlines, sequence ownership, close/event wiring, successful continuation and transport behavior are not changed.

## New evidence
- Eight controlled core groups and two rejecting scope fences passed.
- Compiler and CPU exit codes: 0; whole recorded duration: 1.292 seconds.
- Compiler stdout: 129-byte banner only, no diagnostic warning/error; both stderr files empty.
- Core stdout: 644 bytes, exactly eight CHECK lines, two FENCE lines and the final PASS line.
- Nine source files; 163 official net8 references. Full State/helper and exact Main entry prefix, not a replacement State.
- New DLL SHA256: 33d5c835d7b3d101663b97472966d4d14631c778a1a2d0dcada02df0f08ffdfa.
- New portable PDB SHA256: 707bf4a85a7db36152a3011a96ba7bbbd2cc35f9a5bd656d1083c59a44a400ef.

The cases cover entry gates, live stale correlation, initial-pending expiry before correlation/contract, the strict 30-second boundary, empty repeats, preserving later status, cancel/reopen protection and the original unexpired Version99 exception. All core groups require zero catalog access. The two fences deliberately throw at the catalog boundary; they are not successful acceptance.

## Limits
This is not full-client compilation or Main/Godot/UI execution. Catalog/menu/page/idle-menu, JSON, successful continuation and real transport remain untested. The reconstructed catalog-backed 12-group design is still blocked; no pass is claimed for it. The earlier interrupted full-client attempt remains unknown and is excluded.

The close/status/continuation are boundary doubles. The direct generation count does not establish real UI generation totals: the unchanged View.Close/Closed chain may add another status close.

The small runner checked stage/whole wall-clock limits, logs and same-window process-group closure. It is not an OS/RSS/disk-quota sandbox. A later read-only scan found no SDK processes, but reused numeric PIDs across tool executions are not original process identities. No stronger historical process-identity claim is made.

## Source relationship and publication
The tested candidate Main SHA256 is a96f9adbbb910314f4b21b18cca4407434b29b2f5648782ebdec205f78a676e2, based on published Main 258768df79a2aee4ed5713107d0dda001cb6a07e3a5d3de2e91b4240a0dc2b71. The narrow diff changes only AcceptNpc feedback. Independent changes to the same Main, including Combat status-label work, must be merged as separate narrow deltas and rechecked rather than overwritten.

See [test package](../../tests/NpcAcceptExpiryCoreNoCatalog/README.md), [source contract](../../tests/NpcAcceptExpiryCoreNoCatalog/source-contract.json) and [recorded evidence](../../tests/NpcAcceptExpiryCoreNoCatalog/evidence/actual.json).
