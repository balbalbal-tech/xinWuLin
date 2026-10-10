# Combined C2 and original GS35/36: actual Live evidence

On 2026-10-10 one newly built combined client completed 451 checks against the unchanged real local Host. A fresh isolated save and one continuous normal BusinessMain instance performed 14 distinct mutation intentions through real controls:

1. Level 60, learn skills, grant equipment, grant potions, then leave town.
2. Equip the granted detail 0 glove and cast GS35 once on the current white rabbit.
3. Return normally, open the NPC again and leave for a new field generation.
4. Cast GS36 once on the new white rabbit, restore the original sword, and cast GS78 once on another current live monster.
5. Use one original MP potion, return to the native town, and log out normally.

The observed damage was 50 /50 /104 for skills 35 /36 /78, with no Miss in this run. There was no cast retry, direct reset command, state injection or post-Down replay. The six bag/item-action gestures and all three skill HUD gestures each produced exactly one physical Down. All 53 recorded gestures completed; their dynamic item labels and IDs remain private.

## Original presentation observations

GS35 and GS36 each used the real male 1011 sampler with 123 tracks and an actual model 10025 mesh/socket impact. Each produced one cast, hurt, impact, target-death and sound presentation. Naturally observed sampler endpoints were 0.4666667 and 0.6 process seconds. Impacts retired at 1.528955667 and 1.506900333 process seconds, within the original 1.5-second lifetime plus the actual observed frame delta. No manual Advance, forced Stop or forced GC established these results.

Sound Finished signals arrived 0.347627 and 0.395950 wall seconds after their pre-Play NodeAdded witnesses. Both were within each original stream-length-plus 0.05 budget of 0.410727280 seconds. Native visual counts reached zero before map retirement. These are headless native-node and Dummy-audio signal observations, not rendered pixels or audible-sound acceptance. Process age and wall time are different measured clocks. Actual caster death did not occur; model 10001 and other GS36 targets were not established by this run.

## Saved items and shutdown

The actual stopped save contains 14 correlated ordered receipts, one use-potion receipt, and one matching use ledger entry. Second-visit skill costs reduced MP 70→69→68; that use restored 68→70 with HP unchanged. The owned stack changed 99→98 at generation 1. Public potion totals are 990 /989 /990, with 49 instances,44 in the bag,5 equipped and 20 free bag cells. The server's later return refill is not the evidence for the potion effect.

All six coordinator stages passed: Host 14-pair metadata before, Client-side 4-pair metadata before, real Live, stopped-save readback, Client-side 4-pair metadata after, and Host 14-pair metadata after. Both real processes exited 0 and every stage naturally reached kernel ECHILD before cleanup. All metadata reports and bound-input metadata matched before/after. Live took 97.239 seconds including cleanup/integrity, with peak owned RSS 2,514,006,016 bytes; the total sequence took 258.284 seconds. Original 480-second Live,30-second ready,15-second shutdown and resource gates were retained.

The separate same-producer component run passed 2987 checks in 15 stages. An independent 65-check read-only review corroborated the actual save and identities. Neither count is added to 451. Earlier C2-only 74/81-check failures remain preserved in PRIOR_ATTEMPTS.json; they were not changed to passes.

## Evidence and reuse

RESULT.json, FX_OBSERVATIONS.json, INPUT_GESTURES.json and DURABLE_ITEMS.json are allowlisted summaries. PRODUCER_IDENTITIES.json binds the actual four compiled assemblies, loaded Client MVID, unchanged Host/native/toolchain and before/after metadata. SOURCE_IDENTITIES.json lists 476 unique handwritten source paths. RESOURCE_IDENTITIES.json lists 1447 versioned inputs, including reserved failure branches and existing presentation metadata; it does not claim every listed file was read. Original resources, binaries, saved accounts, operation IDs, internal timestamp origins, raw logs, private runner and execution lease are not included.

The accompanying component package contains the exact three new Live QA files. Its scene is res://QA/CombatTestC2FxLiveProbe.tscn. Use the repository's normal Client build and original CombatTestHost build, native Lua library and pinned resources. A rebuild creates a new producer requiring its own DLL/PDB and source verification; this evidence is not a transferable pass for future binaries.

The original Host live entry accepts --live DATA_FIXTURE MAPS_S_PAK NEW_HOST_OUTPUT, binds a dynamic loopback port and writes its ready file. Configure LD_LIBRARY_PATH to the native library directory before starting Host. The actual client scene accepts -- --business-port PORT, with COMBAT_TEST_C2_FX_LIVE_OUTPUT and COMBAT_TEST_LIVE_HOST_OUTPUT pointing to new isolated output directories. It writes a complete stop.request only after its successful flow. Never reuse a failed save or replay an outcome-unknown mutation as a new attempt.

The included validate_potion_save.py and exact item contract are the actual narrow audit source. Its lifecycle flags are caller attestations; they do not independently establish network delivery, normal process exits or ECHILD. The actual coordinator established those separately and bound all three read buffers plus gesture/FX hashes before and after the audit. This was not cold reconnect, full combat-ledger validation, BusinessStore.Validate or recomputation of every IntentDigest. The use ledger has no Stamina field, so unchanged Stamina is only a client assertion.

The helper's 21 synthetic tests are reproducible with:

    python3 -B -m unittest -v test_validator test_expanded_contract

Synthetic tests exercise invented inputs only. They do not rerun the real client or Host. The unchanged Host's damage, cost, cooldown, hit chance, retaliation and safe-return rules are explicitly NEW test rules, not a claim of recovered native combat formula parity.
