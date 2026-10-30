# Ordinary schema11 real TCP smoke

Developer-only test of the actual public `NewConfiguredWorldHost.RunAsync`, ordinary
Store/Core, framing, Join/Roster ACK, health/pose replication, and real native navigation.
No original GS executable, APK, Godot UI, or client mesh/texture entry path is invoked.
The immutable production source rows and exact 31-map catalog remain in force.

```sh
dotnet run --project tests/OrdinaryPoseHostWireSmoke/OrdinaryPoseHostWireSmoke.csproj -- /absolute/repository-root /absolute/nonexistent-private-test-save
```

Optional third argument supplies the verified `client/assets/maps` directory elsewhere.
All 29 native navigation files and the map168/170 configured road artifacts must exist;
the test does not fabricate missing navigation or relax the All31 catalog guard. The
repository also needs the actual configured-world maps, packed population, NPC catalog,
quest1201 policy, and All31 registry under `config`. Never use a player's save: the test
requires a nonexistent output directory, creates a fresh schema11 character, and retains
its final aggregate for independent read-only audit.

The test chooses the nearest eligible source monster with a real navigable approach and
escape segment. It traverses the actual loopback TCP protocol, including every roster
page ACK. It checks full pose/health identity, attack with current pose revision, one
0.4 m chase step per tick, retaliation from a moved pose outside the old source range,
stale-pose rejection, 1.2 m stop, hitting the moved target, and reconnect reset without
healing either side. Host lifetime is bounded to 90 seconds; use an external 120-second
process-group watchdog and a serialized build/runtime lock in shared environments.

The 2026-10-30 successful run emitted `PASS TOTAL 21 REAL_HOST_WIRE` on map27,
entity100025095. This is one native-map interaction, not 31-map gameplay acceptance,
Godot animation/selection validation, or Windows BAT/PowerShell validation.
