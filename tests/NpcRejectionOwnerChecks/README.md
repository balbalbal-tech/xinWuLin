# NPC rejection ownership checks

This NEW client change prevents an NPC-tagged WorldRejected from pre-cancelling a later task-navigation intent. Only one condition changes in Main's decoded rejection dispatch. Untagged failures still conservatively cancel navigation, including early global failures caused by NPC traffic. Non-null request ID 0 is classified as tagged, not accepted as a valid operation.

The recorded run passed 10 controlled groups. Literal before/candidate dispatch prefixes call the complete production NPC State and complete navigation intent. The fixtures reach all nine active navigation phases through public Start/transition methods, without reflection or private setters. They use synthetic journal/context/DTO data, not admitted server or catalog state.

Boundaries matter:
- The Main Receive method, packet decode/JSON, transport timing, rendering and engine are not executed.
- CancelRecordedTaskNavigation and CloseNpc wrappers are explicit boundaries which call the real Nav.Cancel and NPC State.Cancel. They do not reproduce every Main/UI callback.
- Observers record invocation only; generic continuation and header status are doubles. Actual observer ownership was checked in source, not exercised here.
- Position, WorldRejected and Travel request are exact record slices, not the complete WorldContract.
- The catalog boundary is throwing compile support. No catalog, menu/page/idle/success integration is claimed.
- Typed FreshRead rejection calls the real navigation method directly, not Main's typed dispatcher.
- Original fullClient session 89156 is UNKNOWN after environment loss. Earlier twelve catalog-dependent intents remain blocked; this run does not replace them.

Matched current NPC rejection retains its Close/status path. Stale/wrong-epoch/duplicate NPC rejection preserves current NPC pending/status. A matching rejection intentionally retains the existing no-expiry-clock semantics. Untagged rejection still cancels all nine navigation phases.

## Prepare inputs with an already installed SDK

Run from this folder:
```sh
python3 -B validate_recorded.py
python3 -B reproduce.py --dotnet-root /path/to/dotnet-8.0.428 --output /path/to/new-preparation
```

Despite its historical filename, reproduce.py is strictly prepare-only. It generates compile.rsp, runtimeconfig, ENVIRONMENT.json and COMMANDS.json/COMMANDS.txt for the exact thirteen files. It never launches a compiler, fixture, shell or other process and does not download dependencies.

The generator checks an already installed .NET SDK 8.0.428 compiler, the 8.0.34 reference pack count and all recorded source hashes. Generated time budgets are metadata, not enforcement. Execute the generated commands only under a separately reviewed/authorized supervisor with the explicit environment and cleanup/log limits. No runner, process-group cleanup or new successful run is claimed by this preparation recipe.

The original runner had compile30s/regression15s/whole90s limits and an 8 MiB stage-log cap. It confirmed both same-window process groups closed. That is not cross-exec PID/start-time, global-lock, RSS or native-engine evidence.

## Integration

PATCH.json binds the precise prefix. narrow_guard.py reads two Main files and accepts only that one replacement, rejecting extra edits and stale whole-file overwrite. If other methods change later, preserve them and recheck dependencies at the intended publication base. The historical full Main is not a reusable replacement for newer source.
