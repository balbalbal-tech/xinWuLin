# Ordinary crafting: previous cancellation reason

The 18-line display-only change appends a finite historical reason after existing current-eligibility, notice and queue text. It requires !busy, the supplied fresh flag, no pending craft, and a cancelled receipt with ItemInstanceId == 0. It does not require current CanStart to be false: current capacity may have recovered since the cancellation.

The five exact codes are craft_cancelled, craft_interrupted, craft_inventory_full, craft_weight_exceeded, and craft_item_identity_exhausted. Unknown/empty/wrong-case codes retain prior text. “制造中断” does not attribute a particular action, and no text promises a refund.

## Actual evidence

- Whole before/candidate GameUi.OrdinaryCrafting, real DTO and OrdinaryCraftingQueue.Known; explicit managed Godot/Prefab/icon/Life doubles.
- Before: 2 missing-history groups. Candidate: 12 groups, 537 group assertions, 27 complete observation rows.
- Each variant also executes the unchanged 12 Craft30 eligibility groups (428 group assertions) against the complete original 27-row oracle. Existing eligibility fixture, doubles and oracle files are reused from ../OrdinaryCraftingEligibilityHint.Checks, not modified.
- All four runtime stages exited 0. The original result reader then rejected two incorrectly precomputed assertion counts. Its original terminal and values are retained in evidence/reader-correction.json. No managed run was repeated.
- result_reader.py preserves the original result-check function spans. verify_saved.py first demonstrates that original counts reject the actual result, then derives only two count corrections from the frozen Observe call structure: 30 + (27 + 1 + 3) = 61, and 56 + 27 = 83. All behavioral expectations remain unchanged.
- Fixed f28e203f0664256620ee78a577d3f13ee49a5d49 known-Client API compile: 12 informational diagnostics, no warning/error. Disk PE/PDB checks bind 4018 embedded documents and 25 selected methods. evidence/api-f28.json omits the large document inventory but retains its original hash and every selected binding. This is not loaded-memory identity, IL semantics, execution of Client, or a full resource-complete build.
- 0a72bd7f49ddbdcfab19c360263018e20c0b86e3 adds only NPC tests/QA to f28, with no production changes; the actual API run remains fixed f28.

## Saved evidence check (no SDK)

From a checkout containing this change and the pinned existing test dependencies:

    python3 -B tests/OrdinaryCraftingCancellationHistory.Checks/verify_saved.py --repo .

The script defaults to the repository located above itself. Source identity is exact, not “any version.” A later source edit can legitimately fail this historical binding check. The existing Craft30 reader and its historical hash gate are unchanged; its saved-only check still passes, and explicitly checking this newer overlay rejects old source identity, not old C# behavior.

## Prepare reproduction inputs only

Use an existing .NET SDK 8.0.428 / runtime-reference pack 8.0.34 matching the already published tests/MobileBagInspectionLifecycle.Checks/TOOLCHAIN-PINS.json. No download or install is performed.

    python3 -B tests/OrdinaryCraftingCancellationHistory.Checks/prepare.py --repo . --sdk /path/to/matching-sdk --check-inputs-only
    python3 -B tests/OrdinaryCraftingCancellationHistory.Checks/prepare.py --repo . --sdk /path/to/matching-sdk --output /path/to/new-separate-output

prepare.py writes exact source copies, the two oracle JSON files, RSP/runtimeconfig files and PREPARED.json command data. It never executes those commands. A separate bounded executor is required to run the four stages in order, with per-stage 30/10/30/15 seconds, whole 100 seconds, GC heap 512 MiB, per-stage combined logs 8 MiB, isolated writable homes and process-group cleanup. Reproduction paths may change artifact hashes; the saved artifact identities belong to the recorded run.

## Limits

fresh is a supplied UI parameter, not a new network Accepted check. No server, TCP/Auth/Store, refund, craft/cancel request, original SourcePrefab construction, GetImage, native UI, layout, line wrapping or clipping was executed. Controls, request subscriptions, count, queue and prior notice values are compared, not redefined. The compatibility audit is bounded to specifically read affected references; incomplete search results do not prove whole-repository absence.
