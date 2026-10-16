# Bounded mobile reconnect adaptation

## Source and wire boundary

Original jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8 reconnects after500ms when a recoverable close arrives with a retained server token. ReconnectManager keeps last endpoint and role; GameSession sends a new login22 with reconnect flag/token, handler23 sends33 for the last role, and handler34 builds a new GameState. Session.Reset clears received packets/fragments and RPCSession clears pending RPCs. SOURCE_PINS.json records the original nine source files.

This implementation uses the existing NEW JSON control protocol1003 AuthResume /1002 AuthResult and Host ticket. It does not emit22/23 or substitute a GS UID/token. A new production MobileBootstrapClient authenticates the same account and verifies the old role is in the new authoritative owned-character list before selecting it. Host then issues the ordinary fresh selection/bootstrap. No create request or uncertain business action is automatically replayed.

## Lifetime and failure rules

- Ticket, account and last role exist only in a private in-memory state object. They are never written to preferences, logs or error text. Explicit logout, login cancellation, final retirement and authentication/ownership rejection clear them.
- Retire the old facade, scope, queued intents, movement and render owner immediately. Async connection completion compares the exact facade and Business connection generation; a late callback cannot authenticate a replacement.
- One automatic attempt per loss, starting after the source500ms delay. Manual retry is available after a transient connection failure. No concurrent/repeating reconnect loop.
- A five-second connection+authentication deadline is an explicit NEW bounded policy. Original WaitingBox uses five seconds but checks only Session.IsRunning (TCP connection); it does not establish this stricter authentication deadline. Existing independent selection/map deadlines remain intact.
- Only EOF, receive/send IO errors and keepalive acknowledgement timeout automatically recover. Invalid frames, revoked authentication, replaced sessions, malformed world packets and missing assets require login/error handling. This restrictive reason allowlist is NEW; EOF itself cannot reveal the server's business reason.
- Logout cancels delayed/current recovery, and explicit leave forgets the role. Recovery with no prior role returns to character selection. No passwords are retained.

## Files and integration dependency

Four production files: modified BusinessMain.MobileBootstrap.cs plus new BusinessMain.MobileReconnect.cs, GameUi.MobileReconnect.cs and Networking/MobileBootstrap/NewMobileReconnectState.cs. Host has no modification in this client batch. The Bootstrap predecessor is the NPC click input batch SHA256 d212595692b665970999309e9541f49413b81a62222277b5e3fa6045850e0dde; its input call and diagnostic text are preserved. Same-ticket Host ownership fixes are a separately paired batch and must not be inferred from client state checks.

## Validation boundary

State test:22 assertions, original driver97958 natural0. Production Godot compilation: driver38665 Debug zero warnings/errors; initial focused run failed before lifecycle assertions because the code-only integration tree lacks the original assets/fonts/simhei.ttf and other UI assets. Official font blob5bd4687e7212775e23bea569f08fdd1cd7395dc3 is present in the repository (9,753,388 bytes), but the test tree has no assets directory.

The focused Godot harness explicitly skips asset/theme/login loading and supplies real Control roots. It tests actual BusinessMain retirement/cancellation and the new modal controls, not original UI appearance or a complete BusinessMain-to-Host run. The separate TCP test exercises real Host plus production facade/state, including EOF, old lease retirement,1003, fresh selection/44/45/42 and logout invalidation. Final validation: driver31351 built Host/TCP and independent Godot Debug with zero warnings/errors; the real TCP test naturally passed28 checks. Its focused launch exited before the asynchronous100ms continuation because --fixed-fps60/--quit-after180 exhausted simulated frames too quickly. Re-running the identical built DLL and test under a30-second external timeout, without forced frame exit, naturally passed15 focused checks in0.76 seconds with no ObjectDB leak warning (exec chunk3bd8ef). Driver31351 overall exit1 is retained; it is not claimed as an all-pass driver. Pure state22, TCP28, Godot compilation and focused15 are separate evidence layers, not complete-map visual acceptance.
