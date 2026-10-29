# Source NPC and multi-skin native verification 

Actual tested product: Client `8cc560f0eac74504c2c201caec250195f057104c5c85390245fc06f92aea5880`, MVID `97ba5b81-0745-4c2a-9913-4ec207cc4c4c`; Shared `efac76749a5218320980f9007ca5a548fb97944bf1c21136f8110957331349df`, MVID `76fba921-b889-4f66-b8b9-2ddf42250f1f`.

* Passive NPC owner: **633 ordered assertions PASS**, plus separate **NoBody15 PASS**, 8.156 seconds, build/engine exit0; strict diagnostics empty, all owned process groups terminated and locks released. Covers first15 original idle-only libraries, actual source binding, topology, callback retirement and no resurrection. Mount/Pick uses an unloaded map coordinate projection, not full-map loading/navigation.
* Multi-skin original raw Actor: **125 ordered assertions PASS**, 6.607 seconds, build/engine exit0. Nine models,26 skins,25 original clips. Each mesh resolves its own original skeleton/binds; npc10250 preserves its two skins and original rigid mesh. The test samples source key times across all driven transforms/skeletons, checks source pose variation and finite geometry. It is not by itself production catalog ownership proof.
* Nine actual production owners: **99 ordered assertions PASS**, alongside unchanged raw125, 8.115 seconds, build/engine exit0, strict diagnostics empty, copy/loaded identities and inputs unchanged. Three original Monster and six original NPC rows exercise actual Verify/Bind/Has. NPC10250 retains its original five-clip library/two skins/rigid mesh while attack playback is forbidden for its passive owner. Epoch retirement cannot be reversed. Selected owner rows have source scale1; this does not claim every scale variant has owner coverage.

All runs bind actual loaded assembly Name/Version/MVID to copied disk PE metadata, with four DLL SHA checks before and after engine execution and full input/source pins. Headless structural evidence does not assert pixel-exact appearance or Windows execution.

## Preserved failures and corrections

The former f9 passive-owner run reached633 but was an overall FAIL: detached player retirement called Stop(false), which caused engine diagnostics. The final product uses Stop(true); the above new8cc run passed strict diagnostics. Old633 is not relabelled PASS.

The first multi-skin run and its diagnostic-only successor failed the attack sampling oracle after11 checks. Actual monster10108 attack showed32 distinct poses and finite meshes. All earlier keys were playing the expected clip; its last original key at1.033333420753479 seconds reached actual animation length1.0333334, naturally ending a non-loop clip. The corrected oracle permits stopped/empty only for non-loop samples at or beyond the exact actual length, requires correct playing state for every earlier key, and retains source variation/finite checks. No epsilon, forced looping, product change or deleted assertion was used. The original failures remain separate from the final125 PASS.

NoBody original prototype900 has model0/scale0 and zero actual population instances. Two synthetic presentation-only rows (maps1/170) test no mesh/nameplate/collider/picking and lifecycle cleanup; no server spawn or original hidden-flag behavior is claimed.

Production has no map/spawn admission list derived from these fixtures. These selected rows and asset hashes are reproducible QA inputs only. Current evidence does not test server combat, AI, gameplay damage, full-map navigation or old-save migration.

## Reproducible source package

`tests/ConfiguredSourceNpcNativeQa` contains the actually executed probe sources and fixtures, with an explicit ClientDllDirectory project and fresh private preparation script. This parameterized packaging has not itself been rebuilt in this generation; the native results above used the exact same probe sources with frozen actual DLL references. It is not part of default game compilation. Do not call packaging-only compilation or Windows execution tested.
