# Equipment feedback UI wrapper contract

Zero production changes. This executes whole GameUi.MobileEquipment and MobileEquipmentFeedback, including actual Show/Observe/Render/Reset and the captured panel-close callback, against explicit managed collaborators.

The four UI groups contain 19 assertions:
1. Closed/wrong-owner dispatch does not notify; current local refusal remains visible.
2. Actual revision-triggered Render preserves a waiting feedback intent.
3. Completion is consumed once, before rebuild, with no repeated notice on 100 further observations.
4. Reset/reopen retires prior intent and old-panel close callbacks; wrong-owner Observe follows the existing fail-closed Reset behavior.

These are NOT the existing 19 protocol-state assertions in tests/MobileEquipmentFeedback. That test definition was read, not rerun here. The new EquipmentState double supplies UI data; it does not validate packet ordering or admission. The empty-layout SourcePrefab double has no resource graph. CloneSubtree and icon loading throw if reached, and the request-event callback also throws. No item-row rendering or request is exercised.

## Recorded outcome and prior failure

The first fixture compilation failed with three CS0103 diagnostics because the UiBoundary double omitted _mobileBagInspectionEnabled, a bool declared by the real GameUi.MobileEquipmentInspection partial. No managed group ran in that attempt. The original failure receipt, terminal, diagnostic text projection and hashes remain under evidence/.

The successor adds exactly that one declaration, with its real whole-source/blob and byte-span binding. Both whole production files, Checks, other doubles, Program and compiler options remained unchanged. The successor's compilation and run both exited 0: four groups / 19 UI assertions. Logs and result.json are byte-exact; receipt/terminal evidence uses labelled token projections with original hashes.

## Saved evidence check

    python3 -B tests/MobileEquipmentFeedbackUi.Checks/verify_saved.py --repo .

The default repository is the directory above tests containing this script. Exact historical source hashes are required. A future source revision can legitimately reject this saved binding; that is not automatically a behavior failure.

## Prepare reproduction only

Use the existing matching .NET SDK 8.0.428/runtime-reference pack 8.0.34 and the published MobileBagInspectionLifecycle.Checks/TOOLCHAIN-PINS.json. No dependency download or install occurs.

    python3 -B tests/MobileEquipmentFeedbackUi.Checks/prepare.py --repo . --sdk /path/to/matching-sdk --check-inputs-only
    python3 -B tests/MobileEquipmentFeedbackUi.Checks/prepare.py --repo . --sdk /path/to/matching-sdk --output /path/to/new-separate-output

The recipe copies eight exact source inputs and writes RSP/runtimeconfig/PREPARED.json command data. It does not run them. A separate bounded executor must isolate writable homes and enforce csc 30 seconds, managed run 15 seconds, whole 60 seconds, GC heap 512 MiB, per-stage combined log cap 8 MiB and process-group cleanup. Relocated reproduction paths may yield different binary hashes.

Not tested: native UI/layout/lifetime, real prefab/resource/texture construction or GetImage, item/icon branches, actual networking or equipment request, server/Auth/Store, packet-state validation, full Client build or loaded assembly identity. No production defect is claimed by this test-only package.
