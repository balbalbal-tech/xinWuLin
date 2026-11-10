# Verified completed-task reward amount in recorded journal details

The first pure component run passed198 assertions, exit0, zero build warnings/errors, no guard failure. Runtime3.26seconds, peak group369336KiB/process215264KiB. This is a new targeted run against the actual changed projection source and current client-state source, not a full Host or native UI run.

## Small production change

Only server-business/Online/New_RecordedQuestLogSession.cs changes. Once a Completed row's unique actual recorded receipt has passed the existing quest, instance, source, configured Experience and expected ReceiptId checks, Reason appends “本次已核奖励经验：N。” Accepted/Ready rows retain their exact previous text. Missing, duplicate or inconsistent receipts still fail closed.

The existing ordinary NewRecordedQuestJournalView already places Reason in its details text, so no new wire fields, UI action, permission, reward transaction or claim button is introduced. This is the verified amount recorded for that completion, not current available experience, a balance reconstruction, a new award, or a promise that an NPC is currently actionable.

This remains NEW readonly recorded-fact presentation. It does not infer original chance multipliers, cancellation costs, or behavior of missing CancelQuest.lua. No original quest-abandonment implementation is added.

## What was actually tested

Three explicit sources are compiled: the full production projection/session file, current NewRecordedQuestJournalClientState, and Program.cs. No source extraction, replacement implementation, source glob or full Host project build is used. The changed projection is asserted to be in the executing test assembly. Existing pinned Shared, Store and Generic core assemblies are checked by runtime hash; current actual six-task deployment data are loaded through the real Deployment.Load validation.

Synthetic immutable projection fixtures cover all six1204–1209 definitions, all18 Active/Ready/Completed cases and configured70/200/650 rewards. Completed alone includes the exact amount; receipt verification and disabled execution flags remain intact. Supplied facts remain unchanged. Each projected row passes the actual wire codec into the real client state's currently scoped display, preserving the exact Reason.

Negative cases cover wrong amount, a self-consistent hash for an unconfigured amount, forged receipt ID, duplicate/missing receipt, foreign instance/quest, unfinished-with-receipt, foreign world and invalid guide evidence. They retain the existing unsupported-or-unknown rejection. These inputs are deliberately projection-only fixtures; unrelated legacy Store partitions are not fabricated as recovered history.

The full session class compiles, but its Store/owner Read method is not invoked. No Store is opened, no reward is issued, no TLS or native Godot view is run. Ordinary UI layout was not newly pixel-validated. This does not promote synthetic receipt examples to actual player completion evidence.

## Identity, scope and budget

The runtime binds the actual PE's complete CodeView identity and normalized Portable PDB checksum; all three explicit source documents are checked. All95 source/reference/config/script pins matched after execution. No production source changed during the run.

Original approved target limits remained16MiB cumulative allocation,120seconds,1024MiB group/768MiB process RSS,2.25GiB startup,2.125GiB early stop and2GiB floor, under the existing nonblocking runtime.lock. Cumulative output was598016 bytes and free space ended11234652160 bytes. Lock availability was verified by reacquire/release afterward. There was no failure or retry.

Only source and text evidence are delivered. External absolute paths identify retained pinned dependencies; the archived project file is not a standalone portable clean-checkout build. No binaries, private data or saved characters are included. Publication is tracked separately.
