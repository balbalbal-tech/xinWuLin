# Real Host controller for local BusinessMain QA

This separate test executable starts the real production BusinessServer on an ephemeral loopback port with `GodotStaticBootstrap`, the exact source projection, and a fresh disposable private save. It is not another wire implementation or a production launcher.

Arguments:

```text
SOURCE_ROOT MAPS_PACKAGE GODOT_PROJECTION_JSON FRESH_ABSOLUTE_QA_DIRECTORY
```

Build with the approved .NET8 SDK and the native Lua bridge already configured on the library search path. The project permits `-p:SourceRoot=<complete source root>` for an isolated test project.

The QA directory must not exist. The runner creates `owner.json`, then atomically publishes `ready.json` once the Host is listening. The latter gives `127.0.0.1`, port, process ID and an explicit NEW logical-clock policy. Point the actual BusinessMain QA client's transparent relay at that port. Register/create/select through normal production controls.

To drive the accepted-frame tests, atomically rename a fully written UTF-8 JSON file to `commands/000001.json`, then `000002.json`, and so on. One bounded command per sequential number:

```json
{"action":"advance","milliseconds":56}
```

`milliseconds` may be 1–5000. This advances only the test TimeProvider; the production Host's original accepted-frame gate/sample path runs unchanged. Results are published atomically as `000001.result.json` with logical time and bounded Host counters. A result means the production poll driver observed the command; a frame rejected by its source gate remains rejected. Repeated advances do not imply catch-up work.

```json
{"action":"retire"}
```

This invokes the existing test-only `RetireMobileBootstrapObject` boundary, causing production83 for receivers that knew the NPC. It is explicitly not a source expiry/removal producer.

```json
{"action":"stop"}
```

This cleanly stops the listener, awaits production disposal and removes only the fresh private save owned by this test run. `stopped.json` records cleanup. Ctrl+C/SIGTERM also closes it. A NEW thirty-minute watchdog prevents a forgotten test helper becoming a persistent server. The QA output directory and control/result records remain for inspection. They contain no passwords, tokens or raw control payloads.

These file controls never enter the ordinary CLI or wire protocol. No original GS executable runs. Headless node/packet observations remain headless evidence; local screenshot review is separate visual acceptance. No recording is requested.
