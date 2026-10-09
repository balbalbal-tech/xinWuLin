# Ordinary path recovery: one held presentation owner

This is an independent default-off follow-up to `c40b4ce0e6948e762be90b0b0dc7d9996f0768ee`. It changes four production client files. It does not change session state transitions, wire format, server gameplay, production activation, or the physical-connection fatal barrier.

## Behavior

A validated FreshAuthority transition now captures the last rendered pose and clears the old predicted owner. A stationary snapshot controller is the sole pose owner while awaiting World and renegotiation; old saved moving snapshots cannot resume motion or move the camera. Holding starts inside the real incoming handler when possible, or immediately after session polling detects recovery.

Release to prediction requires the same session object, character, generation, session token and map, a saved idle authority state at least as new as the captured authority revision, and a nonempty active epoch different from the retired attached epoch. The epoch is captured from the view's last successful attachment, because invalidation deliberately clears Session.Binding. The immutable authority snapshot actually consumed by Begin must also meet that floor and match the current position/Q16/speed; a new World alone does not release an older adapter origin. An explicit eligible legacy decline/handoff can release to the saved legacy owner. An attachment mismatch fails closed into fresh authority, rather than accepting input behind a stuck display. View teardown clears ordinary recovery ownership; it cannot clear BusinessMain's physical GameConnection fatal latch.

This is a **NEW recovery display policy**. Original [AutoWay.cs lines 40–47](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AutoWay.cs#L40-L47) starts local movement before sending its route; [lines 150–184](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/AutoWay.cs#L150-L184) explicitly separates stop/pause/resume and even supports keeping server movement alive. Those mechanisms motivate explicit ownership but do not supply this replacement's lease or freeze policy. Original smoothing, vector correction and accepted animation parameters are unchanged. Releasing to newly confirmed authority may reposition the actor; the guarantee is no stale-route movement during recovery, not zero correction at release.

## Evidence and scope

The real-main probe uses normal register/create/select/Move/Stop/Logout entry points. Production BusinessMain._Process exclusively drains its main connection. A separate test-only Host executable advances its injected TimeProvider by six seconds, causing the unmodified Host's real lease check to issue Reset and canonical Stop. It briefly pauses the following actual World write, then resumes FIFO. No response is fabricated or directly injected into the main session.

The red and green live probes use identical test source. The unmodified client moved away from the held pose in all 23 observed recovery frames. This live red is a reset-time reposition; stale moving snapshots are covered by the separately labeled view-boundary case. The production fix removed the recovery-time displacement and restored normal movement on the same socket after fresh authority/new epoch. Exact final counts, binary/source hashes, raw logs and scope are in evidence/RESULT.json and INPUTS.json.

The expanded PathMovementTcpProbe retains its real TCP portion and explicitly labeled client-only engine boundary injections. Its old immediate-reset-position expectations are updated to this hold policy, and a fixture that switches to a different session now properly tears down and recreates the view. The new boundary checks cover an initial negotiation timeout without any prior attachment, same retired epoch, foreign session owner, stale saved revision, a fresh World alone, explicit saved legacy handoff and view exit. These injections are not claimed as additional real server faults.

The added stale-admission boundary also exposed a genuine missing check during development: updating the view to a new World did not prove that the adapter had begun from a sufficiently new origin. Its red log is retained and the final admission snapshot guard fixes it.

Two setup/test-fixture failures are retained separately: holding a moving peer's output for five seconds triggered the existing bounded outbound queue's legitimate disconnect; the old synthetic fixture tried to replace a recovery-held owner without retiring its view. Neither was repaired by weakening production backpressure or ownership.

The build combines the published Shaolin profile resources/csproj, HUD, cold fix and Main51 QA. These tests still exercise Quanzhou path movement, not Shaolin travel. Main51 is rerun to protect the independent fatal socket barrier. Legacy snapshot cadence is rerun with path absent, preserving the default-off behavior. No pointer-driven UI or rendered-pixel acceptance is claimed.

## Reproduce

Build the client with its default analyzers and `tests/PathResyncHost/PathResyncHost.csproj`. With SDK/native dependencies, `MAPS_S_PAK`, and `GODOT_BIN` configured, start the test Host with four arguments: repository root, maps package, a fresh output directory, and a free port. Run `res://QA/PathResyncPoseProbe.tscn` headlessly with `PATH_RESYNC_OUTPUT` set to that same directory and `-- --business-port PORT`. The probe releases the delayed World and requests shutdown itself. Use a fresh directory for each run.

Existing `PathMovementTcpProbe`, `MovementTcpCadenceProbe`, portable `PathMovementClient.Tests`, and `PathMainColdProbe` provide the regression commands documented with their previous slices. Private saves/accounts and build outputs are excluded.

NPC auto-approach ownership and multi-map path compatibility remain separate activation blockers. This fix does not enable unfinished daily gameplay.
