# Original portal TCP reconnect continuity

Depends on `f9531a07ea5bcaae765d26d211d176c56f2734fa`; no production rule or map availability changes.

The existing real Host TCP regression gains an explicit `--reconnect` mode. It disposes the first authenticated TCP connection after original 8 → 25 → 8 travel, then opens another connection to the same running Host and same WorldSave. The Host must preserve the committed map and coordinates, increment epoch and revision exactly once, publish and complete a fresh roster, and reject the previous connection's portal selection without changing saved bytes. The new connection must then complete another real movement/travel roundtrip; a final cold open must retain its arrival.

This is a loopback transport and persistence test, not a Godot client, full Main mount, TLS test, visual acceptance, or proof that map 518 can open. Original portal IDs, coordinates, speed, navigation and admission rules are unchanged. Source authority remains the retained mobile worlddb portal pair described in the prerequisite report; no GS portal substitution.

## Run

Under the existing shared runtime lock and unchanged map guard, after all routes release their windows:

`bash tests/WorldMapOriginalTravelTcp/run.sh <fresh-private-stage> <report.json> --reconnect`

The stage contains a generated fixture credential and save. Do not commit it. The driver verifies current source-to-PDB correspondence before opening its listener. The checked report contains no credential.

## Validation

Passed: 287 checks, two authenticated connections, four original portal transitions, 118 authoritative State frames and 50 roster pages. Current 116-file Host source closure was rebuilt and verified against its loaded PE/PDB; build reported zero warnings and errors. The unchanged guard completed in 13.79 seconds with no protection trigger (peak process RSS 453532 KiB, group 608092 KiB).

The second connection restored map 8 at exact original arrival coordinates, advanced the entry scope, rejected the first connection’s stale portal request, and completed a second 8 → 25 → 8 roundtrip. Final cold-open position was map 8, epoch 7, revision 11. See `report.json`, `bounded-result.json`, `source-pins.json`, and `output.txt` for scoped evidence. These counts are observations, not fixed performance assertions.

The normal one-connection mode remains available without the flag; this run exercised the explicit reconnect mode and both normal travel legs twice. No runtime production files were changed. Godot client-to-Host travel integration remains untested by this slice; 518 remains disabled.
