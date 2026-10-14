# Repeated profile disconnect / re-login regression

This adds tests, not a production behavior change. It uses the real BusinessServer,
GameConnection and MobileBootstrapClient with requireGodotPresentation=true,
enableRepeatedPath=true. Godot rendering is not instantiated.

## Cases
- Remote socket shutdown while authenticated, loading, and moving.
- Local cancellation immediately after character selection is sent.
- Each retired connection clears pending replies, world state and movement state;
  Host EOF releases peer, selected character and canonical runtime.
- An explicitly synthetic silent TCP endpoint receives actual AuthLogin bytes,
  leaving auth pending. Duplicate auth is rejected by presentation admission.
  Cancellation and reconnect of the same facade allow authentication against the
  real Host; the old socket's delayed close cannot retire the new login.
- The single-runtime repeated profile rejects a second concurrent selection.
  After the old owner leaves while retaining its socket, the new client selects;
  the old peer's later EOF cannot remove the replacement's ownership or runtime.
- Leave, logout, login and select again on the same connection.
- Combined with the server writer lifecycle fix: existing
  BeforeOutboundWriteForTest injects IOException before writing a Pong while a
  character is selected. Without additional client inbound traffic, the Host
  closes and releases the selection; re-login/reselect succeeds.

The writer case is a pre-write boundary injection, not a real partial-frame claim.
A test-only direct Ping triggers it because production Godot admission forbids
manual Ping. The separate writer suite covers actual partial writes.

## Run
Build tests/MobileDisconnectLifecycle/MobileDisconnectLifecycle.csproj in Debug
and Release. Run its Jianxia2.BusinessHost.Tests.dll with three arguments:
source root, maps_s.pak, and a fresh output directory.
The output contains ephemeral credentials and save data; do not publish it.
Publish only source, commands, hashes and sanitized logs.

No new correction packet, server position producer, movement acknowledgment, map
transition, speed policy or source protocol assumption is added.
