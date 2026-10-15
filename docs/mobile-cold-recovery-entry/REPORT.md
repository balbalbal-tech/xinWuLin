# Cold-recovery new connection guard

Scope: one fresh TCP connection after the actual fatal heartbeat from MobileGlobalFatal. This is a targeted follow-up, with no production changes and no new protocol or automatic recovery.

## Existing guard paths

AcceptLoop still accepts a transport while the process is cold-recovery latched. This does not authenticate or create a Player. Handle validates the JSON envelope and invokes HandleRecoveryOnly before authentication, account/character writes, selection, cached-response replay, or normal business dispatch. Register/Login/Create/Select therefore receive ActionResult failure with business_cold_reload_required. This diagnostic-only connection is deliberate, not a recovered gameplay session. The reader also retains its existing five-minute inactivity cancellation.

Native3 is a connection wall-clock probe: its normal4 publication is suppressed by the existing Enqueue recovery gate. Native45 on a fresh unselected peer fails MobileAuthority and closes that transport. This hybrid mobile profile does not implement native Hello1; unsupported native opcodes close rather than promise readiness. JSON Ping may still receive diagnostic Pong success; that success concerns the connection probe, not authentication or world recovery.

No further production patch is warranted if the targeted fixture confirms these existing guards. The fatal latch remains sticky; only a new cold-loaded host can recover.

## Baseline

Production source is the exact passing globalfatal isolated source, whose changed MobileMetric file was published at ce888031db71818ac236e4baf10edbf6e01db4ba. The suffix Bootstrap SHA256 is 71be56970d7ca85ec9fb5d777a1a9e03fea8ed29c519bde1bd24ccdfd28b2504. The publishing owner confirmed no newer server changes at the follow-up start; current main7659aef additionally has client local-move gates, which are not claimed as this fixture's compiled client source. A separate NPC-pool batch was in progress and is not included here.

## Validation

Driver40984 naturally exited0. Debug build completed with0 warnings/errors. All43 actual TCP assertions passed (the prior fatal/EOF31 plus12 new-entry checks). The fixture first establishes the actual unknown-heartbeat fatal state and dual-client EOF regression, then opens exactly one fresh TCP peer. It checks four correlated cold-reload refusals, unchanged business-world file bytes, no new Player connection, and EOF on unselected native45. No socket-pressure matrix, graphical Godot run, restart or broad QA is performed.
