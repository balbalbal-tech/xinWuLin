# C2 real Client–Host acceptance and stopped-save readback

On2026-10-10, the new Client completed **278 actual checks** through its normal BusinessMain, original retained UI controls and one local production Host. One continuous run covered registration, character creation/selection, original town native Ready, four saved NPC grants, departure to map105/five original monster models, backpack/tip controls, glove equip, original sword restoration, GS78 level1 through the original panel/HUD, one MP potion, return to town, character leave and logout. The real cast produced Damage50, not a retry-selected outcome.

All six verification stages passed. Both application processes exited0 and naturally reached kernel ECHILD before cleanup. The actual Live stage lasted64.000 seconds; complete verification lasted227.412 seconds. Peak combined owned RSS was2,304,368,640 bytes. All3,239 bound inputs and Client/Shared2 plus Host/test-harness14 PE/PDB results were checked before and after. Loaded Client MVID matched its on-disk producer.

The ten production send intentions matched ten durable receipts. A read-only audit after normal shutdown bound the actual three buffers by SHA256 and verified one unique potion use, its operation/item/generation relationship, stack99→98, potion totals990/989/990,49 items distributed44 bag/5 equipped,20 free cells and issue/remaining/consumption conservation. The use record itself showed MP69→70 and unchanged HP. Its schema lacks Stamina; unchanged Stamina is a real client assertion, not a save-field claim. Return/refill is not used as potion evidence.

Each of the six item gestures had exactly one physical Down. One used two acquisition attempts (one reacquisition) before any Down, within the same8-second deadline. No sent operation was replayed. downElapsedMs measures Down acquisition; elapsedMs includes later work and is not the admission deadline.

## Scope and evidence

This is headless native UI/TCP acceptance. Pixels, audible sound, original35/36 presentation, cold reconnect and injected recovery faults were not tested here. The narrow helper neither runs BusinessStore.Validate nor recomputes the full IntentDigest. Its lifecycle flags are caller attestations; actual successful Live, both exit codes0, complete stop and natural ECHILD separately establish provenance for this execution.

The actual new producer compiled468 handwritten Client/Shared sources with0 warnings/errors. The earlier R4 producer's2,910 component/regression checks were not rerun by this build-only revision or this joint. Prior actual failures remain preserved:74 checks before a hidden-lock alias timeout, and81 before the original final readonly-window gate rejected the first item action. Each had sent only four grants and departure, with no equip/cast/potion. Those results are not added to278 or converted to successful attempts.

- RESULT.json and METRICS.json: actual deidentified outcome, scope and unchanged guards.
- DURABLE_ITEMS.json: actual narrow readback, three-buffer binding and limitations.
- INPUT_GESTURES.json: six item gesture observations without dynamic labels.
- PRIOR_ATTEMPTS.json: preserved failures and diagnostic limits.
- SOURCE_IDENTITIES.json: four production changes, eight QA files and468 handwritten identities, plus original Host source identities.
- PRODUCER_IDENTITIES.json: DLL/PDB/MVID/native/tool identities. All handwritten and six materialized generated documents were physically checked. Unmaterialized generated documents were covered by PE/PDB association and complete successful-build report equality; their physical source bytes were not checked.
- RESOURCE_IDENTITIES.json:1,438 original repository resource identities,212,191,408 bytes, including six bag/tip inputs beyond the prior1,432-resource closure. Branch reserves are listed without claiming every reserve was loaded.
- validate_potion_save.py and item_contract.json: exact helper/contract used for the actual readback. synthetic_fixture.py and test_validator.py are the matching isolated Python-only tests with invented data.

No account, password, character/operation/item instance identifier, raw save/log, binary, signed URL, private runner or authorization record is included. Random test credentials lived in normal controls/memory; normal registration persisted private account data in the isolated Host save, which is excluded.

## Standard source entry contract

These are original entry instructions, not a separately executed portable supervisor. Rebuilds require new source/PE/PDB and runtime-MVID verification and do not inherit this result. Use the exact C2 candidate source/resources, .NET8, Godot4.6.3 mono, source-built Lua5.5.1 libbusiness_lua.so and maps_s.pak. Build sequentially; Client requires normal Godot SDK package sources:

```sh
dotnet build client/Jianxia2.Client.csproj -c Debug --disable-build-servers -m:1 -p:UseSharedCompilation=false -nodeReuse:false
dotnet build tests/CombatTestHost/CombatTestHost.csproj -c Release --disable-build-servers -m:1 -p:UseSharedCompilation=false -nodeReuse:false --configfile tests/CombatTestNuGet.Config
export LD_LIBRARY_PATH="$NATIVE_LIBRARY_DIRECTORY${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
dotnet tests/CombatTestHost/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --live "$ROOT" "$MAPS_S_PAK" "$NEW_HOST_OUTPUT"
```

Use new private output directories, isolated writable HOME/XDG/TMP and bounded owned-process supervision. Host output must not exist beforehand. The original entry creates its save and system-clock loopback port0 listener. Within30 seconds validate complete ready.json: actual port, testMode=true, clock=system, save=private-save and policy=new-source-monster-single-impact-five-models-v2. Start exactly one Client using that port:

```sh
COMBAT_TEST_C2_LIVE_OUTPUT="$NEW_CLIENT_OUTPUT" \
COMBAT_TEST_LIVE_HOST_OUTPUT="$NEW_HOST_OUTPUT" \
"$GODOT_MONO" --headless --audio-driver Dummy --max-fps 60 --path "$ROOT/client" \
res://QA/CombatTestC2LiveProbe.tscn -- --business-port "$ACTUAL_PORT"
```

Do not put credentials in arguments/environment/logs, inject state, bypass native Ready or use a second RPC driver. Require the exact COMBAT_TEST_C2_LIVE terminal/check-line count,278 assertions for these source bytes, current producer, ten unique ordered intentions, all native/return/logout booleans and complete stop.request. A valid partial-write prefix can be observed but is not success. Both processes must exit0 within15 seconds of first stop-file observation and reach natural ECHILD before forced cleanup.

Keep480 seconds for the joint including readiness, the original Host's independent eight-minute limit and all original QA deadlines. Metadata/readback stages have180 seconds and30-second release gaps. Use one CPU; startup memory4,096MiB/disk2,048MiB, runtime memory2,048MiB/disk1,024MiB and combined owned RSS at most3,072MiB. Verify inputs before/periodically/afterward; reject Godot/compiler hard errors or leaks even with exit0. Sampling is observed, not hard real-time.

After actual normal shutdown and natural release, hash the stopped save, operation-fences.json and Client RESULT.json. The helper's --help documents required expected hashes and lifecycle confirmation flags; those flags require actual supervisor evidence. Compare its returned actual-buffer hashes and recheck stability afterward. Keep raw inputs private. Run `python3 -m unittest -v test_validator.py` here for synthetic-only validation; it does not establish Host execution.

On failure retain the first error, stop only owned processes and verify release. Never restart/replay a sent mutation automatically. Unknown replies remain uncertain outcomes requiring diagnosis.
