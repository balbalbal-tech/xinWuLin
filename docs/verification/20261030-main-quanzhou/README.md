# Actual Main Quanzhou fresh spawn / movement — PASS 15

2026-10-30. Original Quanzhou map resources, reconstructed production Main and public production Host API, independent fresh save, actual mouse input. No original binary execution. No production changes.

## Observed
- QA HostOnly uses existing public fresh-save start map25 argument; normal Main joins authoritative map25 at (70.40000534057617,78.9333381652832), epoch2, HP100. This is **not default CLI/full-map preflight validation**.
- Actual engine: MAP_LOADED id10025, sprites5475, draws6965, textures887, native_polygons1806, exact_source_geometry=true.
- 65 retained NPC actors, all65 currently Wulai fallbacks in this minimal resource stage. Three retained source portals plus one **existing NEW 四海传送使** carrier,33 options (3 source+30 NEW destinations). Do not call the NEW guide an original source portal.
- Near-entry NPC先锋杨宗保 entity100024845 exists, has actual visible mesh, and is inside the real camera viewport; model monster_10019.gltf (Wulai placeholder),1mesh. Original NPC-specific model is not proven.
- Two real clicks move to (71.7,77.7), then (69.3,77.7), fully inside original entry convex polygon with corners (68.26667022705078,81.0666732788086),(72.53334045410156,81.0666732788086),(72.53334045410156,76.80000305175781),(68.26667022705078,76.80000305175781). Product pickers verified clicks hit no entity; authoritative arrival and rendered hero catchup required.
- Stable world/NPC mesh after movement; same map/epoch/instance, HP100, no attacks or travel. Portal effects and cross-map travel are not exercised here.

## Baseline / resource closure / budget
- Client6463d57c0d5c40e2408227edbacbad53764fe22fca1a1ef18af350eafa43b27d (world-map final); Hosta1b390f9b4e516fbe0bdc96e50ab453975a94004221941cc069065cc3494e848 (route final).
- 1648 verified QA inputs, adding891 to previous world-map757 closure:887 original Quanzhou texture files+4 map bodies (navigation already present). Resource recovery/independent body provenance resides in recovery-2350/map25-recovery. QA hash manifest is not a product hash gate.
- Runtime lock,300s total/90s engine,6144MiB group4096MiB process caps. Run3 PASS15,observer9.808s,total20.57s,peak group2,063,020KiB/process1,630,524KiB. Bothbuilds0warnings/0errors; engine0ERROR/WARNING; engine/Host exit0 and explicitHostStopped.

## Retained failures
- Run1 assumed EntityCount68 from raw population count: wrong because it excludes the3portal rows.
- Run2 used65actors+3carriers: wrong because the existing product adds one NEW guide carrier.
- Run3 records exact actor/carrier/option counts65/4/33. Only QA assertions fixed; no production/resources changed. Movement endpoints kept inside the same verified original polygon and away from the existing guide at spawn. Both previous failures and fresh saves retained. Do not reclassify as passes.
- Full runs/probe: recovery-2350/client/main-quanzhou-{run1,run2,run3,probe,resources}. No tokens/READY in published evidence.

Scope excludes Windows/BAT, full-map CLI preflight, original NPC model fidelity, portal effects, and actual cross-map travel. Successful Quanzhou visual/entry/movement validation alone is not a claim that every map is playable.

Observer metadata note: historical result.classification retains the inherited `original-map1-assets` label. This label is not the actual map scope: admitted map IDs, map-load logs and root-chain records establish25 /25→8 respectively. Historical result bytes are retained unchanged. Portal arrival equality is recorded in actual events and independently checked by Store; the observer itself did not contain an explicit exact-coordinate arrival assertion.
