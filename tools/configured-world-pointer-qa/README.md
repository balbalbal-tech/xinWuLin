# Configured-world pointer QA evidence tools

`verify_packet.py` is a portable, read-only verifier for the adjacent frozen docs packet. Run it from any directory; it locates the repository/overlay root from its own path. It starts no server, engine, network connection, or build.

`reference-workspace/live-pointer-movement-20261026/` preserves the **exact source files** used by the successful 2026-10-26 workspace run: normal Godot input observer, byte-transparent/redacting TCP observer, serial owner runner, public Host/Shared native-navigation generator/auditor, source project and native plan. No executable assemblies are included.

These reference files retain the original workspace directory contract and original absolute scene script path as recorded. They are archival reproduction inputs, **not a newly verified portable launcher**. Running `run_serial.py` requires the original protected project/Host/SDK/engine/asset layout and free loopback9007/9008; it creates a new isolated save. Do not run it merely to verify this evidence packet. Rehosting or compiling a later product candidate requires its own pins and a new real acceptance run; this record does not grant test credit to changed binaries.

The successful probe uses actual `Input.parse_input_event` plus `Input.flush_buffered_events` and a read-only `_input` observer; it never directly invokes product Move/FlushMove, reflects private state, rewrites camera/hero positions, or synthesizes authoritative packets. `qa/plan.json` came from the exact pinned public Host catalog and native navigation, not guessed obstacle coordinates.

See `docs/configured-world-pointer-acceptance-20261026/README.md` for scope, expected injected-disconnect warning and retained QA-only failures.
