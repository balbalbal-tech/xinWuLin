# Tianlao518: staged production integration plan

Status: recovered animated client resources and headless real-loader validation
exist; production admission remains disabled. No displayed-image acceptance,
original prison entry/release rule or online518 entry has been established.
This plan depends on418a77ae3 and2b48b2652; no runtime/configuration changes are
made by this increment.

## Verified current gates

1. `server-business/Online/New_ConfiguredWorldCatalog.cs:72-90` skips disabled
   rows without reading their navigation. A native row requires the literal
   `NEW-largest-native-polygon-center-v1` entry policy. Original teleport759 is
   not a newly selected polygon center and must not be mislabeled as one.
2. That same server loader requires navigation.source.commit to equal the
   configuration's one global UnityRevision. Existing maps use original
   jianxia2 revision10997606; recovered518 bundles use jx2Res revision80d85636.
   Merely promoting518 fails, and replacing the global revision breaks map1.
   Rewriting either payload's provenance is not a repair.
3. `client/Business/New_ConfiguredWorldMain.cs:239,311,317-318` checks runtime
   admission before accepting/mounting a map. MapLoader's successful isolated
   loading does not exercise or waive these gates.
4. `client/Business/New_ConfiguredWorldClientInputs.cs` captures navigation
   semantic identities for admitted resources in the All31 connection mode.
   Server/client catalog identities and exact loaded-navigation identities
   must be negotiated together. A row's NavigationSha256 is currently checked
   for hex shape by Catalog, not compared to supplied navigation bytes; it is
   not by itself an integrity or opening gate.
5. `client/Business/All31/NewAll31ClientMapRegistry.cs` has an explicit31-map
   subset registry that does not contain518. Do not append a fabricated empty
   monster subset or extend that profile merely because scenery loads.
6. Four-sidecar identity, source-ground and input-budget checks already work
   for the isolated518 bundle. Source IDs remain client518/scene518,
   resource10518, NEW runtime1000518, teleport759. These are not original GS
   map-number associations.

## Proposed independently testable increments

### A. Explicit per-map provenance and source-entry contract

Create a separately versioned, opt-in candidate contract rather than relaxing
v1 checks. Keep the catalog/schema source revision10997606 separate from a
map's actual resource repository/revision80d85636. Bind original entry policy
to worlddb hash, teleport759/map518/type1, scene/resource identity and exact
original XYZ. Existing center-based entries keep their current policy and
behavior. Old strict readers must reject an unsupported contract version.

Tests: both source revisions coexist without relabeling; legacy map1 still
loads; wrong scene, source revision, teleport target, reflected Z, missing
provenance and unrecognized versions fail. Schema approval does not imply
runtime admission. Candidate remains disabled by default.

### B. Deterministic client/server resource layout

Assemble the already verified map/navigation/ground/animated-rendering files
and deduplicated textures into a fresh isolated layout. Preserve original
sprite timing and ground height. Record hashes, source joins and animation
closure; no new geometry or coordinates are needed. No duplicate source
bundles or permanent copied DLLs belong in Git.

Tests: actual server catalog reads the same native navigation used by the real
MapLoader; client snapshot identity matches server negotiation; missing PNG,
mixed sidecar revision, truncated gzip, mutated navigation and stale snapshot
fail without publishing a partial scene. Unload/reload and identity-rejection
checks from204652919 remain regression requirements.

### C. Isolated authoritative entry and movement

Use a dedicated disabled-by-default integration profile, separate from the
31-map combat registry, once A/B are implemented and reviewed. Do not expose
an ordinary travel portal. Server-authoritative entry must use759, then prove
bounded routes and every segment against original native polygons, with source
ground presentation kept separate. Test stale epoch/revision, wrong runtime
namespace and unavailable destination rejection. No live save or normal
configuration is migrated in this step.

### D. Actual visible-scene acceptance

Pending environment capability. The single attempted local Xorg dummy display
could not establish local/unix listening sockets and stopped before Godot.
Do not change listener protocol, permissions, guard or retry this path. A
separately supported authorized display environment is needed before claiming
pixel/occlusion/transparent-sorting/camera acceptance. Headless texture checks
are useful evidence but cannot mark this gate passed.

When possible, inspect original-camera and entrance views, fire/smoke/gate
animation, avatar overlap, depth/sorting, walkable boundaries and unloaded
resources. Record real screenshots, not generated mockups.

### E. Prison-specific entry/exit gameplay decision

Original worlddb759 proves a destination, not a triggering NPC, prison
sentence rule, entry permission or release condition. MapInfo pop_map_id2 is
an outgoing destination and must not be used as the518 entrance. Recover the
actual enabling source script/NPC and test it, or explicitly design a NEW
restricted test rule under the project's gameplay authorization, documenting
its difference. Never label a NEW rule as recovered original behavior.

### F. Explicit activation and integration review

Only after preceding applicable gates pass: review the candidate branch chain,
client/server version compatibility, resource installation, available travel
surface, save/return behavior and failure recovery. Then deliberately change
production availability in an integration commit with its own regression
results. This plan is not permission to merge or declare518 open.

## Executable boundary evidence

The companion small test compiles the actual unchanged server Catalog source,
using the already verified Shared assembly. A two-row in-memory fixture uses
real map1 navigation plus the recovered518 navigation. No Host, socket, engine,
save or changed catalog file is created. It proves the existing playable map
remains present,518 is skipped/rejected, resource restriction cannot add it,
an honestly named original-entry policy fails, a legacy label still fails on
source identity, and a global revision rewrite fails on map1 first. The legacy
label appears only in a deliberately rejected diagnostic case, never an
installation recommendation.

Verified actual-Catalog result:11 checks passed, including five specific
rejection boundaries recorded in PASS.json. Compilation had0 warnings and
0 errors. Original guard elapsed3.26 seconds, peak group310124 KiB/process
158444 KiB, no protection trigger. ConfigurationWritten=false; no Host,
engine, display or network runtime was started. Map1 remained the sole playable
map in the two-row baseline. Production availability is unchanged.
