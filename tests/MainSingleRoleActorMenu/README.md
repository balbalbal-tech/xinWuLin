# One actual shared-role NPC: Actor picking to Root menu

## Result and exact scope

normal-01 passed 111 checks on its first attempt, exit 0. This is a new independent native test of one original EntityGroup: entity100013547, prototype1068, model4066. That actual source entity has two original roles, Verifier1267 and Publisher1268. It is not a test of all three supported models, the fourth model, ordinary Main, terrain placement, or login UI.

No production files change in this package. It exercises the reviewed SourceAlive/Root.RoleActors candidate a05b1c717b7b38f109ae2d4f8a1812e2ccfa9a80f81f21fd002cd657e73b0d09 and the complete existing candidate dependency chain. It is local evidence only, not publication authorization.

## Actual flow

The fixture authenticates an isolated synthetic character over real TLS and constructs Root.SelectRolesAsync. Actual tree _Process is the sole receive Pump. Original roles and EntityGroup references come from that real session. Before the first Actor mount, a copied group is rejected without AddChild. A batch containing the valid group plus the unverified1071 group is rejected with the unsupported entity in its error and unchanged child count. The unsupported model is never loaded.

Root.MountRoleActors then receives only the explicit original1068 group. Production SourceModelLoader parses the real npc_10036 GLTF, binary and texture into its PackedScene. The actual Actor has original entity, source XYZ (Z flipped for rendering), heading and skeletal mesh. A real Camera ray hits the actual CPU skeletal mesh bounds; the production picker returns the same original group by reference. This is a model PackedScene, not an original UI SourcePrefab, and not terrain/sourceGround placement.

A real TaskState reply is held while Inspect is pending. The source remains alive while CanChoose rejects action. Actual viewport PushInput clicks the Actor; the display remains alive and no menu opens. This is not a count of all network opcodes. After the real reply is released and reconciled, the same Actor and camera receive another PushInput, opening the Root-owned role menu without Submit.

The actual1280x720 menu uses complete original SimHei with fallback disabled; Button/Label font instance and22-pixel size are checked. Publisher remains visibly disabled, without converting a roles row to publisher-v1. Other Verifier quests are explicitly disabled. Verifier1267 requires a separate preparation and confirmation. The real server transaction awards650 once, creates one receipt and advances root once. Close leaves the same owner able to inspect tasks. Root RemoveChild triggers real ExitTree cleanup of both Actor display and menu/session. Store close/open verifies committed receipt bytes.

The first menu is reached through actual Actor Camera picking and PushInput. Later BindMenu calls deliberately use the explicit Root API for replacement/late-Ready, Close and confirmation lifecycle checks; they are not additional Actor-click claims. A held SubmitReady from a replaced menu cannot attach to its replacement. This run is normal only: the inherited cancelled/Unknown helper branches are not executed and add no evidence here.

Initial level and prerequisite quest setup are real fixture operations, not new UI features. Post-selection navigation, Visit and Submit use the real queued protocol and server transactions. Server is the actual selection plus unified route, not Host.Open/listener. The temporary exact certificate pin is isolated test configuration, not production PKI.

## Inputs, identity and protection chain

The complete353-source closure retains all47 ActorView and all6 Root partials, with no Main source or reduced Actor stubs. It includes the merged ActionGuard/Completion lifetime, both ActionGuard View files, LatePages Root.Guide guard, RoleActions, roles negotiation, explicit Coordinator/Root roles entry, RootVerifierMenu, Visit and Submit. SourceAlive separates presentation source lifetime from the send busy gate without granting transaction capability.

Unique real Shared SHA61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf and successful Store/Core donor hashes are checked at runtime. Runtime MVID matches PE; full CodeView GUID+Stamp+age binds the Portable PDB ID; normalized PDB SHA matches PE checksum. Selected source hashes are checked in the running fixture, and the independent static PDB check covers all353 source hashes.

All final manifest inputs are unchanged from execution inputs, and outputs/logs have exact hashes. The preparation manifest retains labeled inherited historical Probe/baseline fields; those refer to earlier compile inputs, not execution of the old Probe here. This package runs only the newly pinned Probe.cs and its final scope takes precedence over historical descriptions. Five copied runtime resources are complete font9753388B, characters manifest1668151B, npc_10036.gltf53973B, npc_10036.bin211380B and texture22347B. Their compressed/file sizes are not an RSS upper bound. Embedded character/config source identities and actual referenced assemblies remain separately pinned.

## Resource result and limitations

Original limits:120s,1024MiB group,768MiB process;2.25GiB startup,2.125GiB early stop,2GiB floor; shared nonblocking runtime.lock. The preapproved new independent cumulative output budget is32MiB. No guard, font, viewport, model count, source or behavior was changed after the run began; no GC/system adjustment was made.

Actual46.89s, peak group835592KiB and process761496KiB. Guard reported no bounded failure. Final runtime allocation28663808B; packaged allocation is recorded in results.json. There were no retries or ordinary/resource failures. Logs contain no reported engine errors. Runtime lock was released after the run.

This proves one shared-role model's Actor-to-menu bridge and subsequent explicit1267 confirmation, not all models or all roles. No automatic approach is added to this roles click path. No stopped login, v2, audio, ItemOOM or fourth-model target was run or replaced. No main edit, commit or push occurred.
