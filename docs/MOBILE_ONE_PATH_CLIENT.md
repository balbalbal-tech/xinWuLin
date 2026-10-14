# NEW opt-in Godot one-path client

Scope: candidate source integration, not a stock Unity client compatibility claim and not proof of actual GS or rendered motion. Default/static profile remains unchanged. Enable both `--business-world-profile mobile-decompressed-bootstrap-v1` and `--mobile-one-path-v1`; use a host explicitly configured for NEW metric admission. No runtime asset digest locks are added.

## Recovered wire and NEW policy

The fixed jian2Code sources establish 56 = u32 E/u32 acknowledgment key/f32 speed, 57 = two u32, C2S47 = E/P/D/T/f32 keepDistance/u32 pathIndex/u32 count/count×vec3, C2S49 = E/P/D/bool, S2C49 = full ObjGUID/E/P/D with no boolean. Payload sizes are 12,8,52+12N,29,36 bytes respectively. K is a floating keep-distance, not an integer path-kind. Parsing rejects truncation, trailing bytes, nonfinite components and excessive I/N before allocation. NEW application policy enforces speed4, Y0, nonnegative bounded XZ, clear navigation segment of at most256 units, keepDistance0 and initial pathIndex0. Host validates domain independently; reported P/D/path points are not authoritative.

The facade installs56 speed, queues57 through its existing GameConnection serialized writer, then enables the one click. The same per-scope queue orders47 and optional49 behind57. Selection retirement cancels queued writes both before asynchronous continuation and after obtaining the existing connection writer; connection generation remains independently checked. Once a complete frame write starts it finishes using connection cancellation to avoid deliberately leaving a partial TCP frame. No replacement writer, direct legacy writer, ACK timer, periodic56,48 or guessed54/proof encoder exists. Unsupported48/54 must be explicitly rejected by this chosen host subset; this is not evidence those messages cannot occur with stock Unity.

Each selected lifetime permits exactly one accepted local47. Overlap and a second path after arrival are disabled; reselect to test again. A left ground click uses the rendered scene ray, undoes the one Z reflection, and validates a clear segment against separately loaded Unity polygon navigation. Source schema, scene identity, geometry and limits are checked; fixture hash/count is not a runtime navigation lock. Server routing and accepted-callback timing remain independent.

Prediction uses binary64 internal X/Z with speed4/18 for each local predicted18Hz callback, carrying fractional local time. It is a renderer estimate, never a server tick driver. A delayed client render update caps one prediction update to one second; final S2C49 corrects to actual committed server position/facing. Wire coordinates are float32 with Y0. RenderActorPosition applies the single source-to-renderer Z reflection and terrain-height presentation only.

Space sends a genuine client stop request with boolean false once while a path is outstanding. Local arrival sends nothing. Incoming49 checks full Hero GUID and exact speed epoch, reads position/direction with no boolean, stops prediction and never echoes49. A redundant terminal for that completed scope is harmless. No epoch is derived by truncating selection lifetime; the client echoes exactly the uint pair received from the selected host scope.

Motion is separate from immutable82 Hero model identity. Updating actor transform/animation never reprojects Hero identity, recreates the model, or starts asset loads. Existing renderer load binding checks continue to cover facade UUID/connection/selection/view lifetimes. Geometry and model runtime validation retain edited resource compatibility.

## Candidate tests and ownership

`tests/MobileMovementClient` contains pure codec golden-byte, all-prefix truncation, trailing-data, finite/count, scope/state, one-path, no-echo and navigation prediction tests. Pass the actual navigation.json.gz path as its argument to exercise real navigation. Existing facade test project explicit compile lists include the new pure state source. No SDK, Godot, GS runtime, Git or publication action was run by the client author. Independent tester owns build and runtime validation; a source artifact is not a pass receipt.
