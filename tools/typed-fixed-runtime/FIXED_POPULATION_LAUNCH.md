# Fixed configuration consumption: phase A

This incremental phase depends on the typed fixed prerequisite (ef684fba). It changes actual
SourceWorldStartup.Load/Revalidate, not a standalone report tool. Default launch input omits
fixedPopulation and follows the previous dynamic path, hashes, budget and wire unchanged.

An optional fixedPopulation object requires version=1, maximumRecords, expectedPlanSha256,
visualCatalogPath, visualEvidencePath, visualEvidenceSha256 and initialization. The three
visual fields select an independently pinned FixedIdleOnly catalog; it is never merged into
the old dynamic catalog or its exact template-count contract. All paths are absolute.
Initialization may be null (explicit blocker); otherwise it requires profile
NEW-fixed-noncombat-display-v1, internalLevel, internalHp, acceptedSourceKinds and reason.
Missing numeric policy fields do not acquire defaults. No real mapping is included here.

The compiler consumes the same verified GS catalog, immutable file source, map identity,
projection and navigation used by launch. Every original fixed record is retained as either
an unresolved template result or a byte-verified typed record. Name comes from its region
record, not a dynamic sort. The independent plan identity includes source, visual, policy,
projection, navigation, all record outcomes and missing region paths. Expected-plan mismatch
reports the actual digest and aborts launch; it never automatically accepts the new digest.
Startup.Revalidate checks the independent fixed identity as well as the old dynamic identity.

Missing visual mapping, wrong fixed presentation, no explicit initialization, unsupported
source kind/projection/navigation become per-record blockers and never allocate a UID/root.
Corrupt source hash, inconsistent source row/key/record or malformed policy fail the launch.
Missing original regions remain listed separately, never represented as zero verified NPCs.

The existing fixed capacity remains conservatively reserved. SourceRecordCount, ReadyCount
and AllocatedCount(0 in this phase) are separate; dynamic Attempts are unchanged. Configured
record count cannot exceed the real reserved fixed capacity. The current single-record reader
has an explicit 128 MiB repeated-validation work limit; exceeding it rejects without truncation.
No claim of unbounded large-region runtime loading is made by this phase.

## Next production owners, not yet implemented by phase A

- SourceWorldPlanner's fixed monster binding must be split under a new explicit version;
  old source rows with empty monster fields can still block the legacy planner before phase A.
- Canonical fixed state must own the fixed root lease, reject combat/movement and implement
  capture/sampling/disposal without an ordinary combat domain.
- MapEntry.CreateFixed must bind actual loaded world, instance and creation; failed entry
  construction disposes its newly acquired root. The map sampler must validate fixed plan membership.
- Population must reserve UID from the common pool, track fixed results separately from dynamic
  attempts, and validate actual membership before producing a fixed receipt. Outer failure disposes
  all entries created by that transaction; per-record failure never creates a receipt.
- Explicit fixed request/accept and independent FixedOrigin roster must be negotiated before any
  fixed create is sent. No fixed origin is written into dynamic AttemptIdentitySha256. Legacy
  opcodes2970/2971/2972 and their catalog/template closure remain unchanged.

No compilation, native lease execution or game acceptance was performed for this phase.
