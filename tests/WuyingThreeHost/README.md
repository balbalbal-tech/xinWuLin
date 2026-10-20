# Actual Wuying three-impact Host TCP regression

This test links already-frozen Host DLLs and matching production client networking sources. It does not build the Host, run the old GS executable, mock incoming frames, inject HP/RNG/clock/resources, or fake the skill damage oracle. Host output must include its built resources and companion DLLs.

Run from a checkout containing this test:

```
bash tests/WuyingThreeHost/run.sh CHECKOUT MAPS_PAK HOST_SNAPSHOT CLIENT_NETWORKING MODERN_LUA_DIR FRESH_OUTPUT DOTNET_EXECUTABLE OLD_V1_SAVE
WUYING_MODE=endurance bash tests/WuyingThreeHost/run.sh CHECKOUT MAPS_PAK HOST_SNAPSHOT CLIENT_NETWORKING MODERN_LUA_DIR ANOTHER_FRESH_OUTPUT DOTNET_EXECUTABLE OLD_V1_SAVE
```

Default mode is world48, ordinary144HP. It naturally attacks until a lethal result and waits for the source540-frame respawn; it does not choose a random seed or lower the target HP. The number/ordinal of natural lethal outcomes varies. `WUYING_MODE=endurance` uses world50,1440HP and skips the bounded natural-kill loop. Both use real account creation, character selection, menu25→map8 path/portal, equip98,187 and the production client/BusinessServer over transparent loopback TCP.

Both cover one normal three-impact cast; one195 plus three independent176/witnesses; each actual source42/188/189 trace and current live HP; one Gas3 charge; duplicate captured187 replay; cancellation after ordinal1 and2; real K gas supply; ordinary leave/select after ordinal1; terminal cold restart; a copied actually committed pending-prefix1 save cold-reopened with no runtime clock; and an older v1 full save opened without mutation.

The live-health hook is read-only. Reflection inspects the existing owner/gate/speed and advances only the client's issued-serial bookkeeping for negative requests that production preflight correctly prevents. Incoming packets, Host state, settlement, time and NPC health are never substituted. The transparent observer excludes authentication/token traffic. The generated account credentials are kept in process and are not printed by the test.

`OLD_V1_SAVE` is a previous cloud test's locally generated account/character fixture, not a real user's account. The test copies only its JSON save/marker files into the fresh evidence directory. It never edits that source fixture. The pending-prefix copy likewise consists of real current test save bytes, not a synthesized accepted cast. Normal and tampered saved test accounts must stay private; do not include generated saves, authentication data, bin/obj, full map packs or native binaries in source delivery.

The test fails on a real K error other than an explicitly observed stale CAS retry. Bounded stale retries do not alter server state. Cold and scope retirement are distinct: an admitted ordinary leave must persist `accepted_departure`; a runtime-less pending cold reopen must persist `interrupted_scope_or_cold_load`.

Test outputs: `FRESH_OUTPUT.log`, `.exit`, `.build.log`, `FRESH_OUTPUT/summary.json`, per-phase filtered wire JSONL, and private generated saves. The HP oracle is conservation plus actual committed trace/wire/live-authority agreement, not an independent proof of original GS numerical fidelity. This is the declared NEW finite L1 three-impact adapter, not original AOE/combo/byte-RNG substitution behavior. Unresolved original Go particles remain an explicit separate visual gap.

For private cold-integrity mutation tests, see sibling `../WuyingThreeHostColdTamper/README.md`.
