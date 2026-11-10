# Isolated Configured T selection integration candidate

Status: fixed02 passed the same40 assertions with engine and guard exit0 and no WARNING/ERROR/leak text. Fixed01 had passed40 but retained cleanup errors; its full result remains below. The only pre-run changes were fixture scene Node→Node3D and distinct per-attempt engine log names; other51 input pins stayed unchanged. All53 fixed01 pins matched before/after. First failed scene-loading attempt is retained. Production/default key is not enabled. This worker has not published or enabled the candidate. SourceMotion is the separately verified ApplicationFocusOut source; the coordinator confirmed its independent publication at7bec08067443e84e4a1cc7b4f7562c6966a6771a after specific user approval. This test does not republish that dependency.

## Exact closure and input identity

`source-closure.json` enumerates 30 current production sources, six complete candidate sources and two fixture sources. `EnableDefaultCompileItems=false` prevents candidate Main or any backups from entering the compiler. `input-pins.json` fixes 53 inputs, including source registry, original resource guard and installed Godot API. There is no previous Client/Host DLL reference. `verify_inputs.py` verifies exact Compile items, unchanged production baselines and the single inserted Main call / click pre-approach capture. The full Main candidate is static-binding evidence only, not compiled.

Actual sources include the full All31 source registry parser and client registry/state, all transitive policy/wire declarations, existing input partial, click-intent and target-cycle algorithms, existing All31 picking and three mesh-picking partials. Candidate full ClickAttack and BasicAttack partials execute unchanged existing cancel/resolve/gates around the explicit new capture call. Candidate TargetCycle handler executes against real registry membership and fully hashed/paged health publication from the actual client state. The fixture creates those pages; it does not authenticate a network peer.

## Adapters and limits

Actual Godot Node/Viewport.PushInput, Button/LineEdit, Camera3D, BoxMesh, projection and ray picking are used. Outer Main connection/receive lease, readiness, map/UI context and scene registration are explicit fixtures. Transport output is a counting sink that calls the real client state, not a socket. Navigation/retained-model admission/health-presentation application throw if invoked; these paths are not accepted by this test. Render actors are seeded with actual registry identities but fixture transforms, not loaded production assets. SourceMotion's unrelated legacy combat/motion types are explicit unused adapters. NPC observer is a fixture no-op: this checks T does not call CancelNpcApproach, not the whole unrelated navigation lifecycle. Main's large Unhandled method is not compiled; the fixture calls its same existing Escape, new T, then existing 1 methods. Their exact intended production insertion order is statically checked, while prior independent event fixture proved T reaches Unhandled through actual existing Input and real GUI. No claim of complete Main, OS physical key, real authenticated owner, server settlement or native AI recovery.

## Planned scenarios

- Real map93 full roster and complete ordered health pages; current-assembly type identity.
- Actual click partial captures an admitted life before first attack; T retires actual click intent and cycles from that selection.
- Deterministic ascending source IDs/wrap, release/echo/modifier rejection, Button/LineEdit focus, unchanged Tab and modal boundary.
- Unchanged 1 gate produces pending request through fixture sink. T changes selection without clearing real pending state. Actual receipt and full health reconciliation do not restore the old selection.
- Foreign source/wrong life, Escape, no visible targets, target/player death and connection-owner retirement.

No mid-geometry callback mutation is synthesized; rechecks of captured dictionaries/owner remain source-review evidence, not a simulated asynchronous-owner test. Existing A41 and geometry14 cover additional life and visibility boundaries separately, not as checks rerun here.

## Budget / execution

One first run permitted by coordinator. `python tests/ConfiguredTargetCycleIntegration/owner_run.py first first` uses original shared runtime.lock, 120s, group1024MiB/process768MiB, disk preflight2415919104B and stop2281701376B. Hard32MiB cumulative target budget includes source, .godot build output, tmp and logs; original guard unchanged. Engine must exit0 and emit explicit PASS. `--quit-after` alone is not success. Failure evidence remains; no automatic retries. Current source/control footprint about130KiB before first build; expected engine target output under10MiB. No source asset/full workspace copies.

First attempt:5.52s, group402908KiB/process251116KiB, cumulative9,031,680B under32MiB; all53pins unchanged. Engine scene script did not instantiate; eventual quit-after does not count as success.

Fixed01:4.27s, group391188KiB/process245684KiB, cumulative9,732,096B under32MiB; runtime lock independently reacquired/released. Runtime log contains CanvasItem/ObjectDB/Font/Texture cleanup leak warnings/errors after PASS despite exit0. The fixture allocates a status Label without attaching it; this is a plausible fixture cleanup source, not experimentally established as the sole cause. No clean-engine/fullMain acceptance claim and no further rerun.

Fixed02 lifetime correction: only `public NewConfiguredWorldMain(){AddChild(status);}` was added to fixture context. All52 other pins and exact Probe/40 assertions stayed unchanged. The first and fixed01 scene/Probe/context/control/PE-PDB snapshots remain separately retained. Current53pins matched before/after. Engine exit log now has only engine banner and PASS, with no cleanup messages. This controlled change supports the unowned fixture Label as the earlier leak source; no production cleanup change was made.4.26s, group389928KiB/process245200KiB, cumulative10,432,512B under32MiB. Runtime lock independently reacquired/released. Still not full Main/OS/network-owner acceptance.
