# Capacity refresh on an accepted inventory snapshot

One display dependency is added to the actual ObserveCombatTestItems method: a changed InventoryMaximumWeight now triggers the same render path already used by items, free cells and weight. No admission, ownership, resource value, action or server rule changes.

## Saved checks
Run without SDK or a checkout:

    python3 -B tests/CombatTestInventoryCapacityRefresh.Checks/verify_saved.py --selftest

Optional --repo . also requires the exact tested candidate and dependency source hashes. It intentionally rejects later changed sources; that is an identity mismatch, not a rerun of C# behavior.

The saved controlled run uses the complete actual Observe method, whole inventory gate/summary and State/Item DTO sources. UI open/current state, reset, busy and renderer are explicit doubles; the renderer calls the real Compact formatter. It is not the real capacity panel, Godot, Prefab or GetImage. Before: 1 gap group / 4 assertions. Candidate: 10 groups / 28 assertions. The earlier fixture proposal was never run and received only a nullable assertion-expression fix, not a production or oracle change.

## Reproduce preparation, not execution
With an already installed matching .NET 8.0.428 SDK and exact source checkout:

    python3 -B tests/CombatTestInventoryCapacityRefresh.Checks/prepare.py --repo . --sdk /path/to/dotnet-8.0.428 --out /new/empty/capacity-checks

This verifies inputs and writes two RSP/runtimeconfig pairs plus commands.json; it never downloads or launches tools. Explicit later execution must enforce the recorded per-stage/whole limits and process cleanup. commands.json is a recipe, not a supervisor. No new run is claimed by preparing it.

## API compilation and retained failure
The separate fixed 11a7272396c3af9a31af766ad5b3c8ca80c68a12 known-source Client compilation exited 0: 12 information diagnostics, no warnings/errors. The original reader then failed an incorrect prediction that Observe must have a Godot-generated bridge. Its DTO parameter is not Variant-compatible. The old donor and current output both omit that bridge. A separate readonly successor requires zero Observe bridges, retains the real Render/Busy bridges, and verifies all 31 selected methods against the new disk PE/PDB and 4018 embedded sources. It does not rerun csc or load the DLL. The failed gate and narrow difference remain recorded.

This is not a full resource/native build or loaded-memory identity proof. Native focus/layout, original construction and server maximum-only transitions are untested. The server snapshot projects stored MaximumWeight, but item policy constrains adoption and validation; no arbitrary dynamic maximum-only server scenario is claimed. Existing pure capacity-summary tests are complementary, not recounted here.

Evidence paths are fixed public tokens. JSON receipt/call/API summaries are explicitly labeled projections with original SHA256 identities. The eight controlled logs and two result files are byte-exact; API log paths alone are projected. No SDK, PE/PDB, resource binary or large source graph is included.
