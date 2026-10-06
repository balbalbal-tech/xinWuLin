# Canonical wanted world source host

This executable uses the actual protected Lua modules and the same canonical lifecycle, task, inventory, experience, and entity services used by the server. It does not execute original GS or the old Lua VM. The combat fixture is explicitly imported NEW provisional state.

Run with the API1-capable native bridge on the native library search path:

```sh
dotnet run --project tests/WantedWorldSourceHost/WantedWorldSourceHost.Tests.csproj -- /absolute/path/to/candidate
```

The suite covers:

- Missing combat import defers before consuming the arrival trigger or publishing an entity
- Actual source CreateKiller writes a saved positive entity ID, exact nine-argument provenance, lifetime, script, and canonical task1105
- Target source menus are owner/entity/generation/revision bound; the officer choice API cannot consume them and actual movement invalidates a choice
- Source 10% surrender completes task1100 without death rewards and cannot repeat on packet replay
- Actual attacks produce one durable primary death, followed by source1106-before-guard, two actual GetLevel calls before ModifyExp and one later call, all six possible draws, real zero-index-adapted companions, and updates to imported nonzero spirit counters
- Companion OnDeath performs only lifetime-zero followed by script clearing
- Source exceptions retain their applied prefixes and block replay across restart
- Each persistence boundary in the full six-draw primary death path receives an injected IOException; retry/restart must preserve the stopped prefix without additional Lua dispatch, experience, spirit increments, or companions
- Restart directly from every captured durable death prefix without an in-memory retry; none may redispatch Lua or change the retained result
- A genuine pending death with mismatched task1100 or task1105 still executes the original random draws, task1106 update, and cleanup before the original source reward guard rejects rewards

The latest run passed 8 scenarios / 510 assertions on 2026-10-06 with the API1 native bridge, whose SHA-256 is `1ddce1163e9ae37be351fa00ed66ca14a5be235c68bc2d90da7de2d2060841b1`. `results/report.txt` summarizes the run; timestamped logs and provenance record the tested source, native library, and assembly hashes. The earlier 6-scenario / 299-assertion report is superseded. Final integration runs are owned by the lead; this suite does not replace TCP or Godot acceptance.
