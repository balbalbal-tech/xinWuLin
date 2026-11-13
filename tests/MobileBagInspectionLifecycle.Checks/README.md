# Read-only equipment inspection UI lifecycle checks

Saved result: **12 groups / 61 assertions passed** on 2026-11-13. This is a controlled managed UI-wiring test with zero production changes.

The fixture compiles the complete production `GameUi.MobileEquipmentInspection.cs`, `MobileBagInspectionDisplay.cs`, and shared inspection DTO. Five exact spans supply the formatter, load-state enum, `MobileEquipmentOpen`, `Tree`, and `FirstButton`. Eight whole-file hashes and bidirectional span bindings are recorded against fixed main `4a58e6a3d03f4e07eba09ee023925611363aeff3`. The five core sources were also byte-checked at its parent `43599a7`; the intervening map-only change did not alter them.

GodotFixture.cs and UiBoundary.cs are explicitly fake Node/Button/Viewport/theme/Prefab/equipment-state collaborators. The real UI methods drive them. The tests cover explicit request count, waiting suppression, retained Label updates after Reparent, unchanged-text scroll retention, manual refresh/refusal, current and old-tip callbacks, authority withdrawal, and tooltip subscription cleanup.

## Read saved evidence, without running C#

```sh
python3 -B tests/MobileBagInspectionLifecycle.Checks/verify_saved.py --selftest
```

Optional exact source check for a checkout matching SOURCE-BINDINGS.json:

```sh
python3 -B tests/MobileBagInspectionLifecycle.Checks/verify_saved.py --repo . --selftest
```

The optional source check intentionally rejects a later changed source identity before making any behavioral claim. Such rejection is not a rerun or failure of the 12 C# groups. No existing reader or its source hashes was weakened.

## Prepare only

```sh
python3 -B tests/MobileBagInspectionLifecycle.Checks/prepare.py \
  --repo /path/to/matching-checkout --sdk /path/to/dotnet-8.0.428 \
  --output /path/to/new-separate-output
```

Use `--check-inputs-only` without `--output` to validate source/toolchain bytes only. The script never starts SDK or another process, downloads anything, or changes the checkout. It copies ten text inputs and writes a response file, runtimeconfig and data-only command description to a fresh separate directory.

Any new execution needs a separate bounded harness: csc 30 s, managed 15 s, whole 60 s, 512 MiB GC heap limit (not RSS), 8 MiB stage logs, isolated writable homes and process-group cleanup. The original execution lasted 1.843 s; the recorded two stages exited 0 with their groups closed. Recorded DLL/PDB hashes identify that run; changing physical source/output paths may change newly compiled artifact hashes.

## Evidence projections

The four logs and result JSON are original bytes. `actual.json`, `execution-plan.json` and `execution-record.json` are explicitly selected-field projections, not byte-exact originals. They retain the original receipt/PLAN/calls SHA-256 and use fixed `$WINDOW`, `$DOTNET`, `$RUNNER` tokens. The full original plan manifest and private execution context are not republished.

## Not covered

No original SourcePrefab constructor/GetImage, native Godot object, font layout, real event timing, inventory admission, equipment write, TCP, Auth, Store or full Client run. QueueFree/TreeExiting and late delegate calls are deliberate managed collaborator inputs, not native lifecycle evidence. This does not assert a newly discovered production bug.

The existing pure `MobileBagInspectionDisplay` 16-assertion test was inspected, not rerun or repackaged. The historical `MobileEquipmentInspection` TCP/Auth/Store test was not run and is not included.
