# Bounded manifest-driven skill testing on map105

This QA-only release makes the original login, NPC, inventory, skill selection, ground movement and HUD controls reusable with a fixed Client producer and strictly bounded manifests. It adds no gameplay command shortcut. Source admission covers 136 existing single-impact proxy rows; runtime admission is separately limited to 11 level-one single-sabre skills. The three published manifests exercise six distinct skills. Admission does not mean a skill was played or its original effect restored.

## Actual results and identities

- The older route producer completed the three-sabre gameplay checks (396), then failed its original stopped-save parser. A corrected reader passed the same immutable nine buffers without replay. That original failed coordinator record remains retained.
- The same older DLL completed the pair batch (322), including the explicitly declared gray-rabbit transit, with all six stages passing.
- The current diagnostic producer compiled Client and Shared with zero warnings/errors and 511 handwritten source documents. Its five stages passed: build, synthetic failure-cleanup probe (8 checks plus 4 fixture checks), and three pre-controller admission scenes with zero mutations.
- A fresh real Mingjiao run on that current producer passed 1062 checks, all six stages and stopped-save readback. It retained 151 gesture rows, including each of the three HUD single-Down actions. Outcomes were GS1062: damage 50; GS1064: Miss, damage 0; GS1065: damage 498. Miss was not retried.

The current loader/strategy/pure-test bytes are identical to the earlier 362-check pure run; those tests were not rerun by the five-stage diagnostic build. The real three/pair and new Mingjiao results use two different Client DLLs with identical production code. They are not a claim that one DLL passed all three batches. Exact identities and the older generic producer history are in [live/PRODUCER_IDENTITIES.json](live/PRODUCER_IDENTITIES.json); results, resources and stopped-save evidence are in [live/README.md](live/README.md).

The old 959-check selection failure and subsequent native exit -11 remain failures. The new run passed with per-frame selection diagnostics and bounded whole-owner cleanup; the old selection fault did not recur and its cause remains unknown. The synthetic cleanup probe establishes its own lifecycle contract, not the unique cause of that earlier crash.

## Bounded inputs and real controls

The four input buffers are read with size/depth limits and bound by SHA before creating BusinessMain. Duplicate/unknown fields, non-integer numeric forms, duplicate skills/slots, unsupported policies, incorrect source identities, arbitrary paths/URLs and undeclared actions fail closed. The public source index refers only to checked-in coverage and item data. Runtime routes are ordered declarations of existing monster anchors, not arbitrary coordinates or executable commands.

Each route uses one real ground Down, one Move request and its actual Saved stop with the matching sequence. The pair declares a gray-rabbit transit without selecting or attacking it. The three-sabre and Mingjiao manifests require 10 CombatTest receipts plus 3 Moves; the pair requires 9 plus 3. These counts describe the tested combat phase, excluding registration and other session operations. Every submitted skill gets one actual HUD Down; an unknown result or Miss is never resent.

Gesture recording has a 220-row hard limit. Three skills can traverse at most 3 × ceil(1245/24) = 156 page actions; the declared helper actions need at most 43 further rows, with 64 reserved. All four recording helpers reject capacity exhaustion before input and never silently discard evidence. Dedicated selection diagnostics are separately bounded. Cleanup first retires the owner and cancels loads, then waits at most 30 seconds, frees the complete Main tree, waits three frames and verifies the retained references are invalid. A real failure remains nonzero even when cleanup succeeds.

## Reproduction

Repository inputs:

- `tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json`
- `docs/combat-test-all-skills-coverage-20261011/COVERAGE.json`
- `server-business/Online/CombatTestItems/Resources/catalog.json`
- `tests/CombatTestSkillBatchManifest/manifests/sabre-three.json`, `sabre-pair.json` or `mingjiao-three.json`

Build the pure project explicitly with the already published 112-byte clear-source configuration, then run without implicit build/restore:

    dotnet build tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj -t:Rebuild --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false --configfile tests/CombatTestFeedbackNuGet.Config
    dotnet run --no-build --project tests/CombatTestSkillBatchManifest -- tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json docs/combat-test-all-skills-coverage-20261011/COVERAGE.json server-business/Online/CombatTestItems/Resources/catalog.json

The configuration SHA256 is `7d59a339f0f6022f0710d690fe52e2a0f868519847651f6c10f6c9ff1bd7213a`. Use the repository's supported .NET 8 and Godot 4.6.3 mono setup to build Client. For admission, set `COMBAT_TEST_BATCH_VALIDATE_ONLY=1`, a fresh `COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT`, and the four `COMBAT_TEST_BATCH_MANIFEST`, `COMBAT_TEST_BATCH_COVERAGE_INDEX`, `COMBAT_TEST_BATCH_COVERAGE_DATA`, `COMBAT_TEST_BATCH_ITEM_CATALOG` paths above. Launch `res://QA/CombatTestSkillBatchLiveProbe.tscn`. Require `ADMISSION_ONLY_PASS`, no controller construction and zero business mutations.

The synthetic cleanup scene is `res://QA/CombatTestSkillBatchFailureCleanupProbe.tscn`; its output directory is selected by `COMBAT_TEST_SKILL_BATCH_CLEANUP_OUTPUT`. Real Host reproduction uses a new isolated save and dynamic loopback port, disables validation-only mode, and passes `-- --business-port PORT`. See the separate live reproduction instructions. No private runner, account, nonce, save, raw log or binary is included.

These are temporary single-impact combat semantics, not restored original multi-hit chains or effects. Headless results do not establish pixels, audible playback or cold reconnect. Future sword and GS39 manifests remain outside this released runtime strategy.
