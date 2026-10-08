# Validation: passed, component scope only

Final results: 413 source checks, 76 pure-model checks and 71 native-display UI checks pass. Model and Godot builds have zero warnings/errors. The final graphical process exited 0; all jobs stopped and the shared build/display lease was released. No production merchant, transaction, host, network request, account or save was involved.

## Evidence

The sanitized reports are in `verification/` beside this document. `EVIDENCE_BINDING.json` binds the final component source, compiled probe DLL/PDB, reports and screenshots by SHA-256. Binary hashes identify what ran; binaries and machine-local harness files are excluded from the public package.

- `source-check.json`: 413 deterministic checks against 42 pinned original inputs, exact 133/28/25-node graphs, font/atlas bytes, scoped member identities, grid geometry and absent production wiring.
- `model-test.json`: 76 checks covering pinned 1520-row loading, hash tampering, unknown source, pagination, quantity/direct-count distinction, invalid input, overflow, cancellation, stale sessions and zero transaction capability.
- `ui-report.json`: 71 engine input/layout checks covering original forms, mouse selection, number keys, increment/decrement, invalid/upper-bound quantities, cancel, rotated page arrows, partial pages, buyback/back, retired callbacks, Escape and source label boxes.
- `ui-engine.log`: final engine input trace and success. A driver V-Sync warning is environmental; no script/runtime error remains. The screenshot-only harness uses the dummy audio driver.
- `autocrlf-roundtrip.json`: temporary-Git round-trip proof for the exact retained layout JSONs, using narrowly scoped `-text` attributes. No source repository Git metadata was changed.

Godot 4.6.3 .NET ran on the existing native X11 desktop, using Mesa llvmpipe/OpenGL compatibility. The actual viewport was 1180×812 after desktop window sizing. Input was generated as engine mouse/key events passing through the normal Control path. This is not a claim of human playtesting, full-game integration or Windows execution.

## Pixels reviewed

All three final screenshots were opened and visually checked:

1. [Original store, synthetic UI data](screenshots/01-store-synthetic-ui.png): 35 authored cells, original item art, original MainBag/SubBag, readable 1/2 page count and explicit synthetic/unbound notices.
2. [Quantity/cost dialog, synthetic UI data](screenshots/02-cost-synthetic-ui.png): quantity 3, display 3/70/35, weight 6, text within original boxes, and visibly unavailable transaction confirmation. These are artificial test vectors, not shop prices or a charged balance.
3. [Buyback layout, records unbound](screenshots/03-buyback-unbound-source-layout.png): 20 inert original cells, readable title/Return and an explicit unbound-record notice. It does not represent an empty actual sold-items list.

## Defects found and corrected

Earlier failure runs are retained only in the local workspace, outside the public allowlist.

- Godot expanded some prefilled source labels beyond their serialized rectangles. The component now fits the original boxes and responds to deferred minimum-size changes. Assertions cover visible cost/buyback labels.
- The probe initially used GetGlobalRect().GetCenter() on rotated page arrows. It now uses the full canvas transform. The original art, transforms and colliders were preserved.
- Page-count alignment and the read-only buyback notice were made legible without replacing frame/font/atlas assets.

## Reproduction

In the recovery workspace, after obtaining the shared validation lease:

    source ../../shared-game-dev-tools-20261004/env.sh
    export DOTNET_PROCESSOR_COUNT=2
    python tests/OriginalShopPresentation/verify_sources.py
    dotnet run --project tests/OriginalShopPresentation/OriginalShopPresentation.Tests.csproj -- ../analysis-inputs/shop-client-join-20261008/joined-shop-items.json

Create a fresh isolated Godot harness; the output directory must not already exist:

    python tests/OriginalShopPresentation/prepare_ui_probe.py --baseline ../candidate-second-gameplay-integration-20261008 --output verification/ui-project-fresh
    dotnet build verification/ui-project-fresh/OriginalShopProbe.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false

From the existing authorized graphical terminal, with the display lease:

    bash tests/OriginalShopPresentation/run_gui.sh --lease-granted /absolute/path/to/verification/ui-project-fresh /absolute/fresh/screenshot-output

The harness reuses five unchanged baseline UI implementations. It never starts a host or creates inventory/cash state. Headless parsing does not count as graphical acceptance. Original-equivalent merchant admission remains zero even when every component test passes.
