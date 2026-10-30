# Ordinary near-facing real Host wire smoke

Run with a reconstructed repository root and a nonexistent fresh save directory:

```
dotnet run --project tests/OrdinaryNearFacingHostWireSmoke -- /absolute/repository /absolute/new-save /absolute/maps
```

The optional map directory supplies all31 native/experimental navigation artifacts.
The fixture selects a real eligible source monster and uses actual TCP Join/Roster ACK,
Move and Attack. After initial contact it moves the player around the target within
stop distance, waits for authoritative heading, and checks unchanged target position,
HP/generation and matching durable pose. It does not edit authoritative position or HP,
does not execute original binaries and does not invoke the Godot Main renderer.
The Host is limited to90 seconds; use a120-second external process-group watchdog and
shared runtime lock. Keep the new save for a separate read-only commit-chain audit.
