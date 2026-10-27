# Independent combined combat / quest / recovery review

## Result

82/82 executable checks PASS against the pinned source snapshots, .NET 8 build 0 warnings / 0 errors. The separate prior 56 core-regression checks also PASS against the final Restore sources. Run `bash run.sh` with .NET 8 installed. No network packages required. The fixture directory is generated; it is not a player save or a deployable profile.

## Evidence boundaries

- Uses the actual disk-backed combined aggregate, actual core Restore implementation, actual `ConfiguredCombatJournal` adapter and existing `QuestAuthority`. Tests are independently written, not the implementer's test suite.
- Every completed-1201 fixture starts fresh XP0 / NotAccepted and runs Accept, source page 1201200, server-issued last-page nonce acknowledgement and Submit. It is NOT seeded Completed. Nonces and in-memory capabilities are never logged.
- 1202 begins only after actual1201 completion and exact source13420 contact. Three distinct core-created zero-HP transitions yield Ready, not reward. Opaque one-use submit authorization adds200 once; total experience270, frozen1201 state remains70.
- Tests cover stale/null/foreign ownership, raw-binary vs canonical JSON hash confusion, portal201/prototype1087 collision, forged deaths, duplicated mutations, movement CAS, no retroactive deaths, all seven disk fault points for lethal, Resume and reward commits. Seven child processes exit during reward writes, then the parent reopens disk and verifies the only authoritative before/after state.
- Production journal adapter + restored Core + real disk tests demonstrate fault outcomes expose no outward DeathReceipt even when a commit was published. Reopen, not a guessed response, determines authoritative state.
- Restored HP, generation, instance IDs, remaining750ms cooldown and remaining30s respawn persist without offline credit. Rehashed proposals cannot exceed the10-year bound or rewind time after a Respawn.

## Findings fixed before final run

The independent review found two persistence validation gaps: an observed time above the core's10-year bound could become unrestorable, and a rehashed Damage after Respawn could rewind the last committed observation time. The final store validates both. Regression checks `unrestorable_clock_proposal_is_rejected` and `logical_clock_cannot_rewind_after_respawn` now pass.

## Not claimed

Geometry is an explicit fake adapter. No native collision, gameplay balance, original combat stats, engine integration, real network endpoint, Windows/NTFS execution, GPU scene rendering or client-clickable1202 flow is established by this package. The production journal adapter is exercised, but the full Host is not. `TrustedQuest1202Activation` remains a trusted server-side input: a real Host must issue/validate current NPC capability, identity, generation, epoch and contact and serialize calls under its world gate. This package does not prove that wire boundary. Source authority for raw spawn hashes and quest rows is documented by the previous frozen33-file review; decoder implementation there is shared, not independently rewritten.

`source-chain.json` records all implementation snapshot identities and upstream frozen manifests. `tests-final.json` lists every independent check. Intermediate evidence and filesystem fixtures are intentionally excluded from the delivery manifest.
