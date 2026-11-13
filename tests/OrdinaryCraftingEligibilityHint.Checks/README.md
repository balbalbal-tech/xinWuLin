# Ordinary crafting eligibility hint checks

The candidate displays a known current eligibility reason when a fresh, non-busy state has no pending craft and CanStart is false. It retains prior result and queue text. Start/cancel qualification, quantity controls, requests and server rules are unchanged.

Recorded results:
- Two before observations reproduce a full bag showing only generic conditions and depleted stamina retaining a completed notice.
- Twelve candidate groups, 428 group assertions and a 27-row before/after matrix passed with explicit managed UI collaborators.
- A separate compile-only run used fixed 80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d, all eight production updates from its five preceding publications, and this sole candidate. It produced 12 informational diagnostics, zero warnings/errors. Disk PE/PDB verification bound 4017 embedded documents and 23 methods.
- The earlier 4a58 compile was historical. It is not presented as the cumulative 80cbb result.

Read saved evidence without compiling:
```
python3 -B tests/OrdinaryCraftingEligibilityHint.Checks/verify_saved.py
```
Add `--repo .` only for a checkout whose source hashes match SOURCE-BINDINGS.json. This verifies source identity and saved evidence, not a new C# run. A later source change can legitimately fail this historical identity check.

Prepare a new reproduction, without executing it:
```
python3 -B tests/OrdinaryCraftingEligibilityHint.Checks/prepare.py --repo . --sdk /path/to/dotnet-8.0.428 --output /separate/fresh/directory
```
The existing, published tests/MobileBagInspectionLifecycle.Checks/TOOLCHAIN-PINS.json is reused by exact hash to avoid duplicating its 361 toolchain entries. `--toolchain-pins` can explicitly locate an identical copy. `--check-inputs-only` performs no writes. Preparation emits two response files, runtime configs and command data only. A separate bounded runner is required; this script does not launch SDK or supply runtime isolation.

Fixture inputs are whole before/candidate OrdinaryCrafting UI, whole real DTO and Queue, and an exact Versioned span. The real Show/queue-control/count/Fit methods run against disclosed tree, geometry, label and button doubles. Original panel construction, icon and Life entry collaborators throw if reached. The after matrix consumes the actual before JSON and binds its SHA.

Logs and before/candidate JSON are original bytes. managed.json and api80c.json are selected-field/public-token projections with original evidence hashes, not original receipts. api-diagnostics.txt replaces only the source-root prefix. The compact API summary does not replace raw PE/PDB verification or ship binaries, SDK, 1842-source graph or 2480 generated files.

Not tested: native Godot layout, line wrapping, rendering or events; original SourcePrefab construction/GetImage; TCP/Auth/Store; requests/server changes; full asset/build completeness. Disk MVID/hash is not loaded-memory identity. Cancelled receipt interpretation is not part of this patch.
