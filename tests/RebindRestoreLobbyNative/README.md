# Production optional TLS lobby to recovery controls

This deterministic integration fixture reuses the already verified original quest
preparation and recovery controls, then replaces manual cold selection with the
actual production NewRebindTaskTlsLobbyClient and NewRebindTaskTlsSelection.
The existing character is authenticated and selected over encrypted loopback TLS;
RebindTaskSelectedMapJoin and its explicit task-channel handoff own the same
connection and stored pose. The existing selected task client is the sole reader.
The actual recovery panel then cancels without sending, rejects stale UI intents,
confirms recovery and reads the actual Active task on that same connection.

There is no new gameplay implementation in this slice and no default entry change.
The selected character was genuinely prepared using original1207, manual upgrades,
source navigation and original1267 ACKs before closing its earlier gameplay root.
The production Join keeps its stored pose: the fixture does not reach into it to
move or upgrade, nor claim it can visit or submit at another location. Recovery
must preserve70XP, exact business history, equipment and position. Teardown must
cold-open the exact recovered root. Unified moving-task gameplay is another lane.

Run prepare.py on a new stage, then run.sh repo stage verifiedHostDLLs under the
existing shared runtime.lock and120s/1024MiB/768MiB guard. The generated probe and
actual production-prefix source hashes are written to manifest.json. The client
uses the actual synthetic test credential through production TLS encoding only;
no generated TLS keys or save roots are included in the repository.
