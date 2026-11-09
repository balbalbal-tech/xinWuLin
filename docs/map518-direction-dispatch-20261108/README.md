# Original direction dispatch does not establish prison spawn direction

The fixed mobile client has two distinct receive-side direction contracts. `Locatable.ReadFromCreatePacket` reads a position Vector3 followed by a direction Vector3. `HandleMoveTurn`, registered as receive opcode 51, reads a float angle and applies `Quaternion.AngleAxis(value2, Vector3.up)`, but it explicitly resolves **PlayerController**, not CreatureController or CreatureSpawn. This player-only turn handler must not be used to convert the jailer's worlddb `o=180` into a direction.

The same source registers dynamic button receivers 228 / 237. They are client receivers, not recovered implementations of outgoing 241 / 240. These numbers do not establish the server's button ownership, eligibility, prison release criteria, response ordering or authorization. The prior source audit already establishes that requesting the dynamic panel uses a live creature Guid, not the worlddb spawn ID.

`tools/map518-direction-dispatch/audit.py` verifies the retained archive SHA and complete source-tree SHA, then verifies the exact original Git blobs for GameSessionHandler, Locatable, NpcMainWindow and NpcPanelCache before checking these witnesses. It reads original bytes without executing or extracting original code. The report retains source paths, hashes and line references. The checks cover fixed source witnesses only, not runtime packet decoding or a live server.

No new authoritative mobile server code was obtained in this pass. The spawn-o producer and dynamic prison qualification remain unresolved. No production code, availability, source heading, menu reply or travel permission changes. Map 518 remains disabled. This source boundary prevents a plausible but unsupported reuse of player turn semantics; it is not a completed map-opening feature.

Validation: 17 fixed-source checks passed under the unchanged 60s / 2048 MiB aggregate / 1024 MiB process guard and original runtime.lock; elapsed 0.25 seconds, exit 0, no guard trigger. No build or engine was run. Source hashes and precise witness lines are in report.json.
