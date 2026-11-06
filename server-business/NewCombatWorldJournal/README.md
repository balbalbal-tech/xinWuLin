# NEW single-world process-recovery journal

This opt-in module owns a separate fresh synthetic world's local history. It does not open, migrate, modify or activate existing game saves, All31 schema14, Host, client, current 25/27 combat, or the previously published arena journal. The WorldAggregate dependency is the exact separately tested source published in bd143d7c6aee82f99d5b81ae5fdb9348cd40c54d. Publication does not mean it is activated in the existing game.

## One history, not two writes

Owner movement, target pose, attack and target respawn are four explicit server-owned operations. Each exact WorldCommand has a nonempty operation ID, exact world/map/epoch scope, expected world revision, logical time and kind-specific fields. Attack carries the exact underlying intent and uses the same ID; positions, HP or damage are not added to that attack intent. Movement/pose coordinates and operation time are trusted caller inputs, not authenticated client messages. The library supplies no account login, session authorization, movement validation beyond the NEW plane rule, trusted clock, world selection or network endpoint.

An operation's accepted state is a complete snapshot containing owner and target HP, target generation/pose, movement and combat revisions, world revision, RNG and cooldown. The same commit record includes the exact command and receipt. Do not write an old-world update and this separate store as a two-file substitute for one transaction.

Every Read/ApplyTrusted obtains a cooperative writer lock, validates the unchanged manifest, privately reconstructs the synthetic world and replays the complete committed prefix. It checks canonical JSON, schema/source fingerprint, contiguous revision, previous-file hash, before-state hash and the fully recomputed receipt/current state. It returns no state or early historical receipt until all later records pass. Rebuilding the private initial world is recovery, not a fallback that exposes fresh HP when history is corrupt.

Exact historical operation replay returns the old receipt and the current snapshot without new files or effects. Identity conflict across any two operation kinds rejects. Movement and respawn thus have the same retained identity protection as attacks. A historical lethal receipt remains a historical fact after respawn, not an instruction to damage the new generation. There is no reward, loot, XP, quest or external death-event delivery.

## Publication and recovery limits

New directories are named new-world-journal-v1- plus the exact world GUID. A retained create-new claim prevents cooperative creators from overwriting an existing world. A new operation is written to a unique pending file, data-flushed, then published with a same-directory no-overwrite move. A published byte readback precedes success. Every write uses this NEW namespace and schema1.

Domain and precondition rejection publishes no operation. An I/O failure before publication may return Rejected while leaving a pending file. A handled failure once publication has been attempted returns OutcomeUnknown without receipt/snapshot; recover and look up/retry the same exact command rather than inventing a new ID. Pending files are counted but never parsed, promoted, repaired or deleted automatically. Corrupt or partial creation never silently resets the world.

This promises only the tested local process-exit recovery scope. File data flush plus rename is not directory fsync, a power-loss guarantee, general crash consistency, distributed CAS or an atomic transaction with another store. The parent directory must already be owned and trusted, with cooperative local writers. Directory/ReparsePoint attributes reject observed symlinks/directories but are not POSIX regular-file, hard-link or hostile replacement protection. Hashes and fingerprints are not authentication or a trusted head anchor: removing a valid tail can leave an older valid prefix.

Manifest records are limited to4096 bytes, each operation65536, pending files32 and total world mutations4096. Underlying attack receipt capacity remains1024. Retained full-prefix replay can block or become expensive near capacity; maximum-history performance and all filesystem faults have not been validated. No automatic truncation, garbage collection, reset or import is provided.

## Source identity and tests

dependency-pins.json and DependencyIdentity.cs pin the eight exact calculator/profile/world source and project leaves. This is a build/source version discipline, not runtime signature verification: future changes must update the fingerprint or use a new format as appropriate. The module does not dynamically inspect unknown original data to fill missing values.

Build the standalone tests with .NET8, then pass a fresh owned fixture parent and explicit new result path:

    dotnet build server-business/NewCombatWorldJournal/tests/Tests.csproj
    dotnet server-business/NewCombatWorldJournal/tests/bin/Debug/net8.0/Tests.dll /absolute/new/fixtures /absolute/new/RESULT.json

The test source covers mixed operations, state/receipt distinction, stale or malformed input, accepted miss, death and respawn recovery, identity conflict, cooperative lock busy, pre/post-publication IOException, and actual child exits94/95 before publication and after publication before acknowledgment. It also mutates only fresh cloned canaries to test unknown/duplicate/noncanonical/truncated JSON, bad hash, revision gap, unsupported schema and suffix corruption blocking early receipt lookup. Test source is not evidence that these scenarios ran; consult the actual attempt's result and logs. No adversarial filesystem, many-client race, Windows, device, real Host or full Client acceptance is implied.
