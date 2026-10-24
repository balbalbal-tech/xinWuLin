# Single-map real player component test

This is an explicitly NEW, unpublished component profile. It does not open a TCP listener, start a background scheduler, or launch Godot. It is not original native player-footprint recovery.

The executable references the real BusinessServer, actual MobileBootstrapClient partial closure, frozen GameConnection owned-stream implementation, and the existing bounded duplex test transport. Registration, catalog/create and creation nonce replay, selection, Load44, client Ready45, Enter42, Hero82, Speed56/Ack57, target47 and terminal49 all traverse their actual production components. Success is not a synthetic packet-decoder round trip. Read-only assertions inspect the actual Player/Avatar root, registered connection, typed lease, source movement queue and authoritative position.

Run it separately for the existing map9 and map25 inputs, with nine arguments:

1. Source map-definition input directory.
2. Existing pinned single-map domain configuration.
3. Matching original exported navigation gzip.
4. Original maps package.
5. Business script-data directory.
6. Compatibility projection JSON.
7. Private scratch output directory.
8. Result JSON path.
9. Existing matching population preparation envelope.

The client snapshots and hashes navigation bytes before parsing them. The test deliberately corrupts the caller's copied buffer after construction. No production path reload, global map registry widening, source arrival relocation, projection-scale adjustment, or invented visual mapping is allowed.

## Movement boundary

The profile enables only one currently idle/empty server FIFO target segment at a time, with pinned native navigation and the declared stationary-source-root exclusion radius. The client rejects an obviously active or locally unwritten second request. That local check is not proof of server idleness.

The inherited repeated-movement adapter deliberately has no owner49 server acknowledgment. Local predictor completion and writer completion therefore do not establish authoritative arrival or an empty server FIFO. This test waits for read-only evidence from the actual root/queue before starting a normal later segment. An early next47 is fail-closed and retires the current selection. Reliable continuous GUI clicking is not claimed. The test does not fabricate an acknowledgment or enable the separate SourceOwnerMotion protocol.

Malformed/stale/wall input probes send actual negative wire frames only after the real successful facade setup. The occupied-target probe uses a real live stationary source root. Failure probes use existing production Ready, publication and outbound-write hooks, plus a same-byte external file replacement to exercise the owned-world persistence guard. These probes do not create fake stores or alternate character systems.

## Preserved wall-clock diagnostic

The initial map9 wall-clock run exposed a real prediction/authority gap: a 4-metre target completed locally while the actual source root consumed its stop after only 2 metres. Map25 reached within one source tick in the corresponding run. These are not accepted as equivalent outcomes, and the map9 failure is retained in `map9-timing.log` rather than hidden by snapping the root to the client's stop position. Per-step diagnostic traces record elapsed wall time, render delta, accepted core-frame number, actual queue/root state, and client prediction. A target endpoint outside the declared test tolerance is a failed finding and leaves the executable's final status and exit code failed, even when later lifecycle and rejection checks succeed.

This component evidence does not establish real-time performance, reliable continuous GUI clicking, or absence of prediction rebound. Any separately controlled-clock run is a different test layer, not a replacement for the wall-clock finding.

The executable defaults to `E1_COMPONENT_CLOCK=wallclock`. The separate `E1_COMPONENT_CLOCK=fixed-dt-56ms` mode injects a test-only TimeProvider into the existing Host constructor and advances it by exactly 56 milliseconds for every controlled Poll. The actual client uses that same clock and 0.056-second Advance calls. Both maps receive the same fixed delta value; authentication, framing, asynchronous transport, source queue, actual root, typed membership, and persistent state are unchanged. This mode has its own `clockMode` in the result and trace and makes no real-time performance claim. Final wall-clock runs are serialized rather than competing with one another; earlier simultaneous-run diagnostics remain retained as load-sensitive red evidence.

A fresh character's initial native point is checked against the strict compiled fresh-entry anchor. Subsequent selections are checked against the actual persisted canonical position, not incorrectly forced back to spawn. Prefix-only forged definitions and same-ID foreign navigation/worlds are negative fixtures and never replace the real compiled production definition. Faulted factory admission is checked as a rejected selection with a retired root, not incorrectly assumed to close a still-authenticated peer. Disconnect cleanup continues the actual Host outer-phase polling until the real stream task completes.
