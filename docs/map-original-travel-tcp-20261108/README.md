# Original retained portal roundtrip through the actual local Host

This builds the current 116-file configured Host component closure and a small client-side driver, not a complete Host or Client. Before starting a listener it verifies the newly compiled configured Host module's PE/PDB pairing, loaded MVID and all **116 current source checksums** (114 Host/bridge plus two shared contract files). Host/Catalog/Travel/Population/WorldSave must belong to that same verified module. The established baseline dependency hashes are checked separately. A mismatch stops before network/save creation; older baseline DLLs are not claimed to contain new Host logic.

The actual Host starts its normal loopback TCP listener on an OS-assigned port with a newly created private test WorldSave. The driver authenticates using that fixture's generated token without printing it. It acknowledges every actual roster page, requires only maps 8/25 to be advertised and resolves the exact original retained portal from the Host roster. No synthetic guide is installed.

A premature remote Travel request must be rejected. The driver then sends the normal Move request and observes intermediate authoritative poses at ordinary Speed=6 until actual contact. Every received pose must remain on source navigation. Wall-clock movement cannot be shorter than straight-line distance divided by the original configured speed (with a small scheduling tolerance). Travel must publish the source destination and increment scope/revision, after persistence. Replaying the old request must reject without changing saved arrival bytes. The return 25→8 repeats normal movement/travel, not direct save positioning. After Host shutdown, the real save is cold-opened and compared to the final wire position.

This is a NEW reconstruction Host using retained original client data, not the original mobile server qualification implementation. It does not invoke Godot, test pixels, TLS, an external server or a player's save. No generated access token/private fixture file belongs in Git. 518 remains disabled and outside the advertised catalog.

Run tests/WorldMapOriginalTravelTcp/run.sh <fresh private stage> <public report.json> under the unchanged original runtime.lock and 60s / 2048 MiB aggregate / 1024 MiB process guard. The inner 45-second cancellation is shorter than that guard and does not extend it. No display or listener policy is bypassed.


## Initial preflight finding

The first attempt refused to use the pre-existing configured Host module: its Catalog portable-PDB checksum did not match current source. It exited before creating a save or listener, with no guard trigger. The regression was changed to rebuild the established 114 Host/bridge + two shared-source closure in its own component project. The PDB/current-source checks remain mandatory; no old checksum or source assertion was relaxed. The first failure log is retained.

## Result

The rebuilt current component passed **217 checks** with **74 authoritative State frames** and **25 roster pages** across authenticated entry and both map changes. The real Host moved to source entry 8:234 in 2.408 seconds, travelled to original arrival 25/163, then moved to entry 25:283 in 0.884 seconds and returned to arrival 8/115. These are observed test timings, not a performance guarantee. Cold reopen retained map8, epoch4, revision6 and exact original destination coordinates. Premature travel and replayed old requests rejected; saved arrival bytes remained unchanged after replay.

Both component/driver builds had zero warnings/errors. Original guard elapsed 11.28 seconds, exit0, no trigger; peak aggregate RSS603,880 KiB and process RSS448,376 KiB. Current source pins and the actual loaded module hash/MVID are recorded. No binary, token or private save file is committed. Godot/main-client mounting is still a separate verification, not part of this TCP driver.
