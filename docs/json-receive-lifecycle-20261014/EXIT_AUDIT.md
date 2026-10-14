# Main and BusinessMain lifecycle exit audit (v4)

Scope: production Main.cs, all BusinessMain*.cs partials, and QA Main partials for diagnostic-only direct disconnects. The ordinary JSON changes do not rewrite Business recovery or mobile-mode ownership.

## Main: every production transport mutation

- Authenticate and Resume are the only ConnectAsync callsites. Both refuse `_quitting`, retire pending loader ownership before replacement, capture the transport lease immediately after ConnectAsync starts, and guard the continuation.
- Logout retires loading state before its original async send, verifies the captured transport lease after send, then uses CloseLocalConnection. Post-close UI/state cleanup is guarded by the returned closed generation.
- Authentication timeout and rejected-packet callback now use CloseLocalConnection. These were the two v3 omissions: directly advancing transport generation left a correctly guarded old finally unable to reset `_mapLoading`.
- ReceiveConnectionClosed drains only close notices, closes through the helper, then retains the existing reconnect notification and token policy. Each notice checks the closed generation so a UI-triggered replacement does not receive later old notices.
- Current-owner map-load exception first verifies OwnsLoad, closes through the helper, checks the returned generation, then applies the existing failure status/log. Stale success, error and finally remain guarded.
- QuitCleanlyAsync preserves its existing audio/model cleanup and 0.25-second timer/GetTree.Quit sequence. It sets `_quitting` first and calls the helper with dispose=true/updateLoadingUi=false.
- New _ExitTree sets `_quitting` and invokes the same dispose path with updateLoadingUi=false. It never accesses UI, map, audio or FX, which may already have left the tree.
- The only direct Disconnect/Dispose calls in Main are now inside CloseLocalConnection. It retires nonempty loader state before transport cancellation. `_localCloseGeneration` makes repeated close of the same transport generation a no-op; `_transportDisposed` makes repeated Quit/Exit disposal a no-op. Starting a new connection advances transport generation, allowing its later close normally. UI cleanup is optional and HideSourceLoading checks the closed generation after UnloadMap.
- Already-admitted handler changes remain a prefix; no rollback or wire epoch is claimed. These UI operations remain owner-thread operations.

## Business: existing paths inspected, no additional changes

69 textual matches across BusinessMain partials enumerate local close/recovery calls and definitions (retained in close-sites-business.txt). Ordinary packet errors, expired/revoked sessions, keepalive failure/timeouts, logout acknowledgment, cancelled login, gameplay recovery refusals and persistence uncertainty route through ConnectionLost. It first retains the existing one-attempt faction-travel recovery policy; that recovery calls BeginFactionTravelReconnect -> RetireConnection before connecting. ResumeFactionTravel checks exact connection instance and connection/authentication generations after await.

RetireConnection advances connection/authentication generations, retires keepalive, calls RetireAdventure/RetireWanted/RetireTraining, clears station state, replaces the GameConnection instance, then disposes the retired instance. RetireAdventureMovement advances adventure epoch, clears pending movement/world/session state, and clears the adventure renderer. The existing Business _ExitTree similarly retires controllers and generations before disposal. Its rejected-profile early return is a profile for which no connection was admitted.

Mobile mode delegates to MobileRetireConnection. It nulls the facade, advances connection/authentication generations, disposes the old facade, clears adventure rendering/loading identity and pending intents. All six FailPresentation sites lead to MobileConnectionLost/MobileRetireConnection (the presentation failure catch does so on following lines). These previously reviewed mobile paths are unchanged.

QA Main.Qa.cs and Main.Qa.Phase2.cs call Disconnect() with notify=true deliberately; they subsequently observe the production notice path. Their peer disposals are fixture-peer cleanup, not frontend transport exits. No additional production close primitive was found outside the centralized Main helper or the existing Business retirement paths.

## v4 execution additions (not yet run at freeze)

The actual Godot probe covers malformed packet, explicit timeout-state fixture, actual Logout send, EOF notice and actual RemoveChild/_ExitTree while a map frame wait and a follow-up snapshot are pending. It checks retirement, repeated-close/exit generation idempotence, and a late failed await. It also calls actual QuitCleanlyAsync with a pending owner, checks synchronous retirement and repeated-Quit idempotence, writes the report, then lets the original timer close the engine. Original same-object replacement/new-owner checks remain. The timeout case explicitly sets the state; it does not claim a real 12-second silence.

## v5 follow-up: every production Main await

Independent v4 review found Quit followed by _ExitTree during its 0.25-second await. v5 captures the originating SceneTree and uses a permanent `_treeExited` retirement marker plus instance-valid/inside-tree/exact-tree checks after await. Removing and reattaching the same Main cannot allow the old Quit continuation to quit its new attachment. The actual probe tests both removal alone and removal/re-add, waits the real timer, and then continues the probe; normal final Quit still uses the original timer and exits.

Production Main async methods were enumerated:
- Authenticate: connection lease + `_quitting` checked after ConnectAsync; its final SendAsync has no following Godot/UI access.
- Resume: same guard after ConnectAsync; final SendAsync has no following Godot/UI access.
- Logout: transport lease checked after SendAsync before close or any UI access; returned closed generation protects subsequent cleanup.
- QuitCleanlyAsync: captured tree + permanent exit ownership and native validity checks described above.
- WaitSourceMapFrameAsync: only a frame-wait wrapper, with no Godot access after its own await; both caller await continuations check OwnsLoad and Connected before touching objects.
- LoadPendingMapAsync: both awaits, catch and finally are owner guarded; `_ExitTree` permanently retires its owner before native children can disappear.
- CaptureEvidence (F12): a further diagnostic await was found. It now captures tree, transport and presentation ownership before FramePostDraw and checks retirement/native validity/inside-tree/exact-tree/all identities before reading UI or viewport and saving a screenshot. This guard is statically audited; no rendered screenshot acceptance is claimed.

Opt-in QA automation partials are test drivers, not new production receive exits; their existing direct notify=true disconnect fixtures continue through the audited notice path. The ordinary Business files listed above remain unchanged.
