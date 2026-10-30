# Real Main small-map batch1→4→5 via existing NEW guides — PASS 48

2026-10-30. This is a bounded three-map loading/population/movement test, **not all31 maps playable** and **not original portal travel**. Original retained portal283/198 tests are separate.

## Actual ordinary user input
Fresh public Host API startmap1, actual Business/Main joins. For each jump the observer clicks the existing NEW 四海传送使 NPC-carrier through the unchanged product picker, causing normal world-map UI to open. It clicks current-map detail, resolves the destination from the actual visible row text, uses real mouse-wheel events when needed, verifies the button lies inside the clipped ScrollContainer, and clicks it. Main itself performs normal walking/contact and TravelRequest. No privateOpen/Select/Move/Travel or injected protocol request.

Each map requires actual MapLoader id, admitted actor count, visible mesh actors and real1.4m reachable pointer movement selected from original native navigation. Both travel transitions require epoch advance, world replacement and previous world leaving tree. No attack requests,HP100.

| map | epoch | source NPC/monster | actual actors | visible mesh actors | fallback actors in minimal QA closure |
|---|---:|---:|---:|---:|---:|
|1 新手村武林盟|2|57/218|275|275|65|
|4 峨嵋|3|14/268|282|282|282|
|5 唐门|4|14/814|828|828|828|

No invisible/zero-mesh actors observed in these three snapshots. Source role counts describe retained-client configuration, not verified original GS spawn counts. **Map4/5 all fallback here means this minimal QA resource closure lacks their original actor models; it does not mean the complete production resources always use placeholders.** Existing source portal carriers remain separately counted1/5/4 including oneNEWguide permap.

World geometry actual draws/sprites: map1 6062/4738, map4 4783/4101, map5 4055/3449. Exact source map assets/native navigation were used, not placeholder map geometry. This does not verify every texture's artistic correctness, NPC quests, or interactions with every entity.

## Exact binaries/resources/budget
- Client7af1e94581b75b34b3457f3d02454c631332e13a2c43ef178c35b7ad877197df, ui-prefab-factory/full-client (includes prior worldmap/generic/inventory fixes and prefab cleanup). It does not include later startupNotice one-line text change; explicit DLL scope, not all current main changes.
- Host31c53a999090c7742ce109d4f6db0188aadb48e3f2da262e69f2a5bfd5557a02, multi-retaliator final.
-2644QA inputs:world-map757closure plus1887 additions (map4/5 textures955+926, sixmap bodies; nav already present). Original resources independently copied and validated; no APK/all31 bulk copy, no asset mutation or production hash gate.
- Runtime lock,300s total/90s engine,6144MiBgroup/4096MiBprocess. First run PASS48;observer36.381s,total51.65s;peak group2,220,148KiB/process1,788,368KiB. Builds0warnings/0errors,engine0ERROR/WARNING,engine/Host exit0 andHostStopped. Workspace free~11GiB after run, above8GB floor.

Full run/probe/resources: recovery-2350/client/main-guide-batch145-{run1,probe,resources}. No tokens/READY included. No failed runtime attempts for this batch. Store audits root chain separately. Scope excludes Windows/BAT/default startup full-map preflight and original-NPC model/effect fidelity. NEW guide routes are explicitly supplementary, not reconstructed original links.
