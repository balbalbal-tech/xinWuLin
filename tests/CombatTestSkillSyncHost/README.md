# Independent skill sync Host regression

Run only in the coordinated SDK slot. No tests have been run merely by authoring these files.

Build with `-p:SourceRoot=/absolute/candidate/tree` if needed. Run arguments:

`SOURCE_ROOT MAPS_PACKAGE FRESH_OUTPUT_DIRECTORY`

The source root must contain production server/shared sources and unchanged linked resources. Native Lua/navigation dependencies are the same as the existing Host tests. The test creates its own private canonical save; it does not modify the ordinary developer save.

## Evidence boundaries

- Real TCP Host: login, select, scene-ready, negotiated snapshot, legacy/detached world DTOs, durable all-skill learning, save failure, a single Changed frame, same-request-id query replay, 500 ms world polling, map roundtrip, ticket revocation while a snapshot is blocked at the actual outbound writer, and reauthentication session reset.
- Existing projection plus pure stream: single-record upgrade/deletion, appearance-dependent visual coverage, and replacement whose delta union exceeds 2048 records. These do not claim new production upgrade/delete/appearance commands.
- The test uses only a fixture-owned canonical position beside the existing test NPC before Host startup. Commands then use production menu, authority, save, movement, travel and RPC paths.
- This is not native rendered UI, FX, or Unity-original protocol evidence.

Outputs: `report.json`, containing assertion labels and any failure. The private test save is local diagnostic material and includes a synthetic account; do not publish it as a user artifact.
