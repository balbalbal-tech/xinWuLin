# Mobile75 system chat display

The existing channel1/flags0 receiver now exposes immutable local sequence/time metadata alongside its compatible chronological string cache. These fields use the facade's injected monotonic clock when the FIFO handler consumes an announcement; they are not new wire fields or a second receive queue. Duplicate texts remain separate events. Connection replacement clears the cache; sequence exhaustion fails the current connection rather than wrapping.

The existing mobile MainWindow `$chatLabel` displays unexpired announcements newest first. Original `ChatCache` forwards `tServer` to `MainWindow.showChat`; `ShowChat` does not apply world/guild/team/speak channel filters to system messages, inserts new messages at index0 and removes old entries after60seconds. The UI applies that same lifetime using the injected clock. Existing ordinary synchronization notices remain available as the tooltip and return to the label when announcements expire. Scope retirement clears the displayed projection; the receiver still owns its original connection-level cache.

Text is assigned directly to a Godot `Label`, with no BBCode, link, NGUI color or escape evaluation. This is an explicit plain-text subset. No popup, scrolling banner, sound or other channel layout is enabled.

## Display boundary

Original ShowChat's seven-line bound uses a 433-width character estimator (`GetHaveCount`), not seven messages. This limited mobile HUD already has a 700×116 region,24-point font and four visible lines. Those existing dimensions are preserved; Godot performs actual wrapping and clipping of the newest-first text. This is a NEW finite display geometry, not a claim that the original seven-line estimator was restored. The full retained cache remains available through the facade. The64-entry connection retention remains the receiver's existing bounded reconstruction policy.

## Evidence and verification

Fixed mobile source commit: `28a9d045635b830e32b03ef55364de13c1c4f6d8`. See source pins for `GameSessionHandler`, `ChatDef`, `ChatCache` and `ShowChat`. Existing `MainWindow.json` comes from `Assets/Resources/UI/Forms/MainWindow.prefab` at asset commit `10997606fbcb870f23762487239e6a5fa9f7db72`. No resource files are changed.

The TCP fixture uses actual FrameCodec writes and production Pump, covering codec bounds, FIFO order, identical repeated text, injected receive time, immutable snapshots, connection retirement and sequence exhaustion. The Godot fixture loads the actual retained MainWindow and tests newest-first text,59999/60000ms expiry, literal markup, repeated ordinary notices, expiry restoration and clearing. It does not claim interactive visual review or native GS execution.
