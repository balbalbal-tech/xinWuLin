# Combined profile actual map lifecycle

Fixed parents: equipment gateway720b810160827472f5896ad3410795ba9f6e5ca4
and NPC reviewed-guide Store339242603617ff4727f458fe1640de0e0c57f103.
No Store files are changed by this slice. New16 equipment operations under
separate development are not included or claimed here.

CombinedMapEntrySession consumes a real lobby selection once on its stream,
then constructs the real NewConfiguredManualLevelCombatSession. The actual
source roster, navigation-backed Geometry, MapJournal and WorldCombatCore
publish the map entry. The entry preserves stored coordinates and advances
only map epoch and position revision. Wrong profile identity or entry pose is
rejected before consuming selection authority. After authorization, an entry
failure can have durable effects: the future wire adapter must report Unknown
and cold reopen, not retry Join or fabricate rollback.

The capability binds the committed character, connection generation, map,
epoch and life sequence. ReadCurrent requires the actual current journal owner,
live connection, living player and matching trusted/stored pose. A failed check
permanently retires the owned combat session; restoring pose cannot revive it.
Dispose retires the actual journal/core, not a substitute host.

Verification: the existing actual TCP authentication/create/select fixture now
enters via this production component. All four real CombatSession partial
sources are compiled in the same closure as the actual updated WorldSave and
Store. No stub geometry, fake Host, direct fake owner or fabricated map checkpoint
is used. Checks cover unchanged XP/equipment/reviewed partitions, actual committed
map checkpoint/connection/pose, wrong15 identity and wrong-entry-pose rejection,
one-shot selection, pose mismatch, non-revival and disposal. The inherited
factory and old15 gateway regressions also run. 56 PASS scenario lines, exit0,
16.56 seconds, peak group690284KiB/process511080KiB; unchanged120/1024/768 guard.

This is an internal map-entry composition API after a real TCP lobby selection.
It does not yet implement a new wire Join opcode or reply, nor enable default
Host, equipment packets or UI. There is no full Client/Host/scene test claim.
The older gateway log documents the previous pre-entry behavior, not this run.
