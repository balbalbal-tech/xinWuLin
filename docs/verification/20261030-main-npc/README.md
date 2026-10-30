# Actual Main source NPC interaction

PASS63, end-to-end33.10seconds, observer18.592seconds, engine/Host exit0, peak group RSS1,922,184KiB. Latest generic NPC UI Client SHA25636eb355c176b6c3e69b94c814bebdcbb55748dfcdcc0cc8111884b87230d404b and near-facing Host5de950c6… ran actual Business/Main with original map1 resources and current catalog/roster.

Selected real source NPC: 唐门首座唐天啸, entity100013423/spawn13423/prototype1013. Actual rendered model is monster_10019 (the explicitly allowed Wulai placeholder), not claimed original NPC model identity. The player walks via real ground clicks from normal map1 entry, then clicks the NPC while still2.6m away. Normal product NPC intent issues approach; the server admits contact within2m and returns the exact source menu. A real GUI row click requests quest:1217:publisher and receives SourcePreview page0 of3. The returned text explicitly says read-only, conditions unevaluated, no task acceptance/completion/reward/script execution. This is not an implemented quest1217 claim.

Actual source UI displays the NPC identity; the world object reference, visible scene and275-entity presentation remain intact. Real Escape closes the UI and a subsequent ground click moves normally. No attack request was issued and observed player HP stays100. Independent final-root audit is separate. No private OpenNpc call, Button.Pressed simulation, DTO injection, server scope bypass or production modification is used.

Run1 is preserved: the actual player walked14 legs but, at4.5m, the NPC's projected visuals lay outside the QA clear-pick region (zero pick attempts). Run2 only walks closer to2.6m before the click, still outside server contact radius; it keeps the real product picker and all budgets. This fixture adjustment is not a gameplay fix.

Reproduce by copying the support in docs/verification/20261030-main-map1 into an independent QA directory, replacing MainMap1Probe.cs with the observer here, and appending the3 exact rows in resource-additions.json to its resources.json resources array. Restore those original NPC UI resources along with the753 base inputs (756 total), then follow the bounded replay README against the recorded build or a deliberately newly tested build. Secrets and READY contents are excluded.

Scope: Linux/headless real Main/TCP/source-NPC read-only interaction on map1. Not Windows/GPU visual acceptance, every NPC/task, all maps, or proof of the user's previous black-screen screenshot's exact cause. Controlled resource-fault Main regression is a separate subsequent experiment.
