# Original direction-vector presentation, with spawn-heading boundary retained

Depends on `940eacff5f49f5c1f83e05e3cb7809667c1984d8`. This is an explicit-input isolated presentation adapter. It **does not convert worlddb spawn o=180**, alter the position-only preview, register the NPC, or enable map 518.

## Source chain actually established

Three exact original `balbalbal-tech/jian2Code` files at commit `28a9d045635b830e32b03ef55364de13c1c4f6d8` are retained as base64 bytes with Git blob and SHA256 verification in `source-pins.json`:

1. `Locatable.cs` reads `m_netDirection` as a Vector3 from the received packet and exposes it through `GetNetDirection`.
2. `UnitController.cs` assigns that vector to `DirectionReal`.
3. `LocatableController.cs` clears direction Y, computes `Quaternion.LookRotation(m_realDir)`, and sets the mesh object's **world** rotation to `AmendQuat * m_realQuat`. Its static constructor sets `AmendQuat = Quaternion.Euler(60f, 0f, 0f)`. The mesh-load path applies the same multiplication.

The missing edge is still the authoritative producer translating `CreatureSpawn.o` into the direction vector in the spawn packet. The schema merely serializes a float. GitHub indexed searches returned zero even for a known existing class name, so those results are not used as evidence of absence. No GS heading convention, FakeServer example vector, or numerical resemblance to degrees is substituted for the missing mobile-server edge.

## Adapter semantics

`direction_presentation.gd` requires an explicit Vector3 supplied by its caller. It constructs the horizontal LookRotation basis, left-multiplies the verified 60-degree X correction, then converts Unity coordinates using `D*M*D`, where `D=diag(1,1,-1)`. This is a whole visual-root world rotation, not an extra local yaw under a rotated parent. The probe applies it only to the isolated actor for explicitly enumerated test inputs.

The adapter rejects nonfinite vectors and horizontal squared magnitude at or below 1e-12. This is an intentionally stricter diagnostic boundary than allowing Unity's undefined/error-prone zero-forward LookRotation behavior; it is not asserted to reproduce malformed source packets or the controller's cached equality short-circuit. It does not accept a scalar heading and has no default vector.

## Validation

`prepare_direction.py` verifies the three source blobs and required expressions, then generates six expected matrices using the independent analytical formula `Rx(60)*Ry(atan2(x,z))` with coordinate reflection. Cases cover four cardinal directions and two non-unit diagonals with nonzero Y, which must be removed. `direction_probe.gd` imports the original assembled jailer, compares the adapter to the independent matrices, checks determinant +1, applies world basis under a rotated parent, verifies original attachment and animation stay intact, and checks four invalid inputs plus cleanup.

Run the preparation script and `run_engine.sh <absolute resources> res://direction_probe.gd` only under the existing exclusive lock and unchanged guard. No visual/display access, full Client build, gameplay, production direction packet or prison rule is involved.

## Result

The three source-blob checks, six independent analytical fixtures and actual assembled-actor Godot probe passed: **36 engine checks**, 0.5 seconds, exit 0, no guard trigger, peak group RSS 139,848 KiB. No engine errors or resource-leak warnings were emitted. The result establishes the explicit direction-vector presentation stage only. Spawn o=180 still lacks its authoritative vector producer, so the existing scene binding remains headingApplied=false and map 518 remains disabled.
