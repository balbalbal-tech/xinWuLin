# NEW append-only combat journal

Format: `NEW-combat-journal-v1`. This is a separate synthetic test-profile store, not an existing game's save adapter.

The journal persists commands, exact arithmetic receipts and resulting arena snapshots in new files. Opening it reconstructs an isolated in-memory arena from its definition and replays every validated committed command. It must recover current HP, revisions, cooldown, RNG and replay history, not silently recreate a full-HP character after a failure.

## New paths and no legacy import

CreateNew accepts an existing, caller-owned parent directory and computes the child name `new-combat-journal-v1-{scenario-guid-N}`. An existing destination rejects before any content is read or overwritten. A retained create-new claim serializes cooperating creators. Interrupted creation is not automatically reset, repaired or overwritten.

OpenExisting accepts only that explicit new namespace and a matching versioned manifest. It does not search for old saves, infer an original profile, import old characters or migrate data. Parent directories must have directory attributes without ReparsePoint. Journal entries reject Directory or ReparsePoint attributes, including the observed symlinks tested here. This is not a POSIX S_ISREG check and does not prove rejection of every special file or hard link. The checks do not protect against an adversary concurrently replacing filesystem objects.

This component requires an exclusively owned, trusted local filesystem and cooperative callers. The server must supply a correctly isolated parent path and enforce ownership. A folder name, GUID, checksum or source fingerprint is not user authentication, an ACL, a signature or a global owner registry.

## File and transaction contract

- The immutable manifest binds schema, format, initial definition/state and an embedded SHA-256 fingerprint of the eight exact calculator/profile/arena dependency inputs. Unsupported profiles/schemas/sources reject without migration.
- One zero-byte writer.lock is opened with FileShare.None for each read/write operation. Failure to acquire it is reported without waiting or fallback; it can mean contention or an I/O availability problem. It is not proof that another writer is the cause.
- A write reconstructs the current committed prefix under that lock, then applies the command to a private arena. Expected revisions, scope, cooldown, liveness, receipt limits and command identity are checked by the arena. Only the candidate is mutated before storage publication.
- A new immutable commit binds the previous file hash, previous state hash, command, full receipt/provenance and next snapshot. It is written to a unique pending file using CreateNew, WriteThrough and Flush(true), then published to its revision filename by a same-directory move with overwrite=false. Existing commit files are never rewritten or deleted.
- A replay returns the already committed receipt and creates no new file. A domain/precondition rejection before staging creates no pending or commit file. A pre-publication I/O failure can return Rejected and retain an incomplete or flushed pending file; it does not publish a new committed revision. The death flag on a replay is historical, not a new reward event.
- An exception after publication has been attempted returns OutcomeUnknown without an asserted receipt/snapshot. The caller must recover/read the journal before deciding what happened. A later identical request can replay a verified committed command rather than applying damage twice.

The lock is a cooperative local-filesystem mechanism, not distributed consensus. File data is explicitly flushed, but directory-entry fsync and storage-controller guarantees are not implemented. Process termination/restart can be tested; **power-loss durability is not claimed**. Do not activate this store for real characters until platform-specific durability and ownership requirements are met.

## Strict recovery and bounded work

Recovery requires canonical JSON with exact properties, rejects duplicates, checks payload hashes and a contiguous parent/state chain, and replays every command against the pinned NEW rules. It compares the entire recomputed receipt and resulting state with the stored values. A corrupt, truncated, incompatible, gapped or unexpected record rejects. No damaged record is skipped to produce a fresh/default state. There is no external trusted head anchor, so deleting a valid suffix can produce an earlier valid prefix; malicious truncation/rollback detection is not provided.

Unpublished pending files are not parsed, promoted or deleted. They are bounded to 32 entries and 32,768 bytes each. Commit files are bounded to 32,768 bytes; manifests to 4,096 bytes; history is bounded by the arena's receipt limit of at most 1,024. Full-log replay is deliberate and has not been performance-qualified at the maximum history size. Host-wide disk quotas remain an integration requirement.

All balancing/stat inputs remain explicitly NEW. This does not grant SourceItems combat capability, turn null equipment proof into unarmed authority, add skills or original stats, change the existing 25/27 gameplay, or implement real account/scene/cost/reward permission checks.

## Focused test plan

The suite uses only newly created fixtures and synthetic foreign-file canaries. It covers normal reopen/replay, current HP/RNG continuity, persistent miss/cooldown/idempotency, refused existing destinations, partial creation, ignored staging files, malformed/schema/hash/gap inputs, observed symlinks, unavailable locks, bounded receipts and lethal replay.

Test-only friend hooks allow separate test processes to exit after staging flush or after publish, before acknowledgment. Those are deliberate process-exit scenarios, not power-cut simulations. Additional processes race competing/duplicate commands. Parent/child runs record loaded assembly hashes and MVIDs. Hooks are null in ordinary operation, not public APIs, and never loaded from journal data.

No existing user save or frozen dependency is a test input. There is no Host/Client integration, actual gameplay activation, production authentication, distributed CAS, full crash-consistency proof or Windows/device validation.

From repository root with .NET 8:

```
dotnet build server-business/NewCombatJournal/tests/Tests.csproj
dotnet server-business/NewCombatJournal/tests/bin/Debug/net8.0/Tests.dll "$PWD" /tmp/new-combat-journal-fixtures /tmp/new-combat-journal-result.json
```

Use a fresh fixture directory for each run. Tests deliberately retain failed/partial files and do not clean up unrelated paths.
