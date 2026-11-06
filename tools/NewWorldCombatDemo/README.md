# NEW world combat viewer

This is an optional standalone Godot4.6.3 Mono project, not the existing game. It shows a schematic of a separately created NEW synthetic world and uses the real NEW client, durable outbox and local service. Existing25/27 damage, original account/character data, old saves and Host/Main routes remain unchanged.

## Launch explicitly

Build this project with the repository's supported .NET8/Godot4.6.3 Mono setup. Create a NEW world through the separately documented NewCombatWorldProcess App first, stop that service, then launch this project with explicit trusted paths:

    Godot --path tools/NewWorldCombatDemo -- --dotnet /absolute/dotnet --service-app /absolute/NewCombatWorldProcess/app/bin/Debug/net8.0/App.dll --world /owned/new-world-journal-v1-GUID --client-parent /owned/existing-client-parent

The client parent must already exist. Executable paths are selected by a trusted local launcher. This does not grant permission to install or run arbitrary software. Missing arguments block startup. WorldMain.tscn is this separate project's default scene. WorldQa.tscn is only an explicitly selected synthetic test entry; its test code is not evidence that the Main command route has been exercised.

The viewer does not create or import actual game characters. It opens an existing NEW world and binds an outbox to that world's policy/profile/owner/target identity. New-world setup and authentication are distinct. Start no second competing service for the same world; the cooperative exclusive service lease intentionally prevents it.

## Controls and state

Left, Right, Forward and Back send typed movement intents. The service selects the NEW half-unit movement and clock; the UI never sends arbitrary coordinates, speed, HP, damage or timestamp. Attack uses the exact current versioned world/owner/target intent. The service still verifies the NEW1.5-unit range, target life and cooldown. Request respawn asks for the service's existing NEW30-second gate; it cannot accelerate server time. These are temporary NEW rules, not reconstructed original movement or skills.

The board is a schematic of the last confirmed snapshot. It automatically scales to the owner/target positions and uses a blue NEW range ring. It does not collide, navigate, predict or interpolate physics. Numeric position, HP and world/life/pose versions are displayed separately from the historical receipt. Reading or replaying a receipt never subtracts HP locally. When an operation is pending or the pipe/storage needs recovery, old visible values remain explicitly last-confirmed, not freshly verified real-game state.

An intent is durably published by the existing NEW client before sending. Pending state disables new movement, attack and respawn at both facade and button levels. Retry preserves its exact ID. Read and Reconnect can refresh the confirmed snapshot without discarding it. The UI facade offloads serialized blocking pipe calls, invalidates previously held buttons on any operation or simulated focus-loss notification, and does not dispose a client during an in-flight exchange. Closing does not cancel or erase a saved intent; reopening the same world/client parent recovers it. A historical Replay is explicitly labelled as no new damage.

## Validation boundaries

Use the actual package report for executed tests. The supplied QA plans two real GUI processes and real child service: move out of range and back, apply damage20, refuse a pending replacement, close/reopen an originally uncommitted pending request and resolve it once. This clean-close pending scenario is different from the separately tested console client's deliberate commit-before-ack exit97. Geometry checks at two window widths are not a full two-width behavior or pixel matrix. Simulated focus notifications are not OS focus automation; finally-triggered GC is not proof of natural lifetime/no leaks.

Dependencies include the separately tested NEW world client12 and service11 candidates until their own publication is confirmed. This viewer cannot be published as a standalone build against an older main missing those dependencies. Their trusted-local filesystem, canonical prefix, no automatic pending deletion, no directoryfsync, no power-loss, no hostile-filesystem/hard-link/rollback-anchor and bounded-capacity limitations remain. No actual Host/account authorization, effective original attribute producer, real map navigation/LOS, original skill learning/effects, Quest/reward integration, GUI pixel/device/Windows acceptance or original game damage fix is claimed.

## NEW visual feedback refinement

HP bars are drawn only from confirmed snapshot HP/maximumHP; they never change combat state. A short ring and floating amount are presentation-only. The facade emits a cue only when an operation obtains a newly persisted Committed attack acknowledgment. Read, Reconnect, Replay and old Committed records loaded at startup do not emit one. Request identity also suppresses repeated presentation within that session. This is visual deduplication, not a replacement for service/journal/outbox business idempotency. The local700ms fade does not grant cooldown, change HP or supply server time.

The additional explicit replay QA primes a fresh NEW world through the real in-process service and leaves its prepared outbox unacknowledged before starting the GUI. The GUI then connects to a real child service and retries. This fixture is not an actual GUI crash or network-loss simulation. Use the new attempt report for what ran.
