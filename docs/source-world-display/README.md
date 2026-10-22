# NEW GS105 source-map display validation v1

This is an opt-in source-backed **display validation** profile, not original GS world activation or playable combat. The default launcher and original 24/configured1183/RootEndurance/registered-skill profiles are unchanged. A source client cannot authenticate to an old server, and an old client cannot authenticate to this profile. It does not borrow health, general protocol-version or combat capability fields.

`NEW-GS105-source-display-v1` uses one generic source-template/instance contract for all supported monster rows. Ordinary attacks, skill damage, AI, drops and respawn are disabled. Visible UID admission is never combat-target admission. Ten source kind3 herb rows retain their source identity and unsupported reasons; they are not converted into monsters or merchants.

## Source inputs and startup

The server loads the actual verified maps_s.pak plus four verified loose source files, through Recovered_GsFileSource and New_GsSpawnCatalogReader. It never uses the client's cropped world database as a server NPC table. Required inputs are not fabricated or bundled by this change:

- GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`.
- maps_s.pak SHA256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`.
- `\maps\map_list.ini` SHA256 `495d259e88e587948297674aaa9bb00052351a06458aafaf5d7b57cd07148afb`.
- `\settings\npcs.txt` uncompressed SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.
- Both original NPC replacement tables, each SHA256 `d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7`. The checked source manifest records identical original Git blob `99cb3bf35cc0aa4940f6c5656689205aef2df708`; only with that equality evidence may both virtual paths use the same physical verified file.
- Source visual catalog/evidence under config, verified against their independent native-hash to client-prototype/model bridge.
- Existing city navigation and map8 navigation. The map8 compressed navigation hash is `554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47`.
- Existing business Lua resource directory and static hero projection JSON.

Copy `launch-config.example.json` and replace every absolute physical path. Gzip means the SHA256 applies to bounded decompressed bytes. Unknown/duplicate JSON members, non-strict numbers, wrong hashes, unexpected virtual inputs and mismatched computed plan are rejected. File input, decompression, attempt, template, instance, frame and roster budgets are explicit.

Run the normal Host entry point, using absolute paths:

```sh
dotnet Jianxia2.BusinessHost.dll \
  --mobile-bootstrap-profile NEW-GS105-source-display-v1 \
  --mobile-source-world-config /absolute/source-launch.json \
  --mobile-source-world-contract-out /absolute/new-client-contract.json \
  --mobile-bootstrap-projection /absolute/SOURCE/docs/mobile-bootstrap-godot/godot-static-projection.json \
  --business-data /absolute/SOURCE/server-business/ModernLua/data/npc-learning \
  --maps /absolute/VERIFIED/maps_s.pak \
  --data-dir /absolute/NEW_ISOLATED_SAVE \
  --adventure-navigation /absolute/SOURCE/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz \
  --mobile-navigation /absolute/SOURCE/server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz \
  --mobile-map 25 --port 9001
```

Map25 is the default; map8 is an explicit alternate start. All unrelated gameplay flags are rejected, rather than partially enabled. `--mobile-source-world-contract-out` is optional and produces only source identity and five immutable template descriptions, never UID authorization. It must be absolute, with an existing parent directory; an existing file is accepted only if byte-identical. Preflight and constructor revalidation both precede store construction. Normal entry also revalidates before any save/profile-marker write. Wrong source pins must produce no save and no listener.

Source saves have their own `source-world-display-save.json` identity marker. Nonempty old save directories are refused. Do not reuse a different profile's accounts or saves. With the source profile absent, source inputs are not read or required.

The matching client uses:

```sh
--mobile-bootstrap-profile NEW-GS105-source-display-v1 \
--mobile-source-world-contract /absolute/new-client-contract.json \
--mobile-source-visual-catalog /absolute/source-monster-visual-adapter-v1.json \
--mobile-source-visual-evidence /absolute/source-monster-visual-evidence-v1.json
```

Client requires its actual original model, texture and idle-animation resources. There is no artistic fallback. Client render acceptance and GPU evidence are separate from server TCP evidence.

## What is original and what is NEW

The complete source inventory is 351 dynamic attempts, 138 anchors and 10 fixed herb records. Original `Number` is not promised live population. The original candidate predicate, native query and RNG have not been replayed. `SourceAnchorCyclePreviewV1` is explicitly NEW; it cycles original anchors without relocating, clipping or filling them. Exact source native int32 XY enters native root construction directly, never through a metric inverse conversion. Stationary direction0 and displayed direction(0,0,1) are explicit NEW policy, not reconstructed random facing.

The checked plan identity is `9744563b74c9ad6b32cca53c539eca9129119b029035dc76eaea6de49e05b5d0`, and complete source inventory identity is `3b2f7785a5bc0128106f7131504ebae17786645d3c7b52634e03f6645eced4bd`. These are recomputed from the actual launch inputs, not substituted for validation.

At the tested inputs, 48 attempts miss the NEW display navigation and 303 actually allocate and attach: sort0 85, sort1 98, sort2 1, sort3 68, sort4 51. These actual run counts are not a generic promise. Failures retain attempt ordinal gaps and explicit phase/reason. Runtime UIDs are NEW scoped instance IDs, not template hashes or client prototype IDs.

Every admitted root uses the real shared budget/pool and stationary native factory. The uint template lookup key at +1380, int32 HP recovery gate at +14d0, WORD native initial level at +d6 and HP are separately validated by actual root readback. Each root has a NEW private occupancy shim. Membership is a NEW map-level region0 stable sampler, not the original 255-region world. Receipt identity includes actual root/FIFO/owner/creation/generation/pool index/world owner and epoch. Original APIs and the old1183 path are not repurposed.

The explicit budget reserves 351 dynamic attempts, 10 fixed records, four retained infrastructure fixtures and two players: 365 ordinary slots, 367 avatar capacity and 368 pool slots including sentinel. The four legacy fixtures remain owned internally for existing map infrastructure, but source selections never publish or know them. City map25 therefore commits an empty source-instance roster. They are not four additional GS105 monsters. Movement and portals use player/world/navigation authority, not these fixture NPCs.

## Wire and publication contract

2970 Begin, 2971 ordered Chunk and 2972 Commit are unused-opcode allocations independent of party1810. Auth/Resume carry optional SourceWorldIdentity; successful Auth echoes the exact identity and profile RuntimeMode. Null means old mode, not a wildcard. Source identity checks precede account creation and resume mutation.

The v1 roster is bounded to 32 templates, 1800 actual instances, 16 instances per chunk, at most113 chunks, at most32768 payload bytes per frame and at most1MiB aggregate roster payload. The digest writes explicit fields in canonical binary order with strict UTF8. Text rejects invalid UTF16. Clients must validate strict shape, duplicate members, exact local public templates, scope, order, count and final digest before committing any UID authorization. Duplicate, replayed, out-of-order, incomplete and mixed-map transactions cannot authorize a partial roster.

World epoch changes on population startup. Selection epoch is the actual per-peer whole-selection epoch and changes on selection/portal. The map44 transition retires old authorization; duplicate Ready does not rebuild a world or issue a second roster. Begin/Chunk/Commit queue after the normal Ready control prefix. Initial82 discovery drains only after committed roster publication, from accepted core frames, using the existing bounded MobileInitialNpcSnapshotQueue.

The sendGate transaction is credit → exact current source/selection/root/receiver state recheck → build actual82 → enqueue → mark known. Outbound queues remain at most64 frames/1MiB; no-credit retains bounded pending references, not built bodies. Live sampler discovery uses the same current-state and known admission. No mutable health/path sidecars are enabled for stationary source actors.

Raw82 itself has no generation or digest field. Server selection-stamp/ticket/write-start fences prevent queued old-epoch frames from starting after retirement; receiver current committed roster and async render-identity checks provide the other boundary. Do not describe raw82 as cryptographic replay protection or as self-identifying its generation.

## Validation boundaries

The source TCP probe `tests/SourceWorldTcp` references actual built Host/Shared/GS DLLs. It uses real loopback sockets, normal Auth/Create/Select/45/57, complete roster and actual82, two peers, repeated Ready, leave/reselect/resume, real accepted maintenance frames, and normal47/49 navigation/portal transitions. Reflection is read-only state observation and an existing outbound pause hook; it never teleports or mutates source roots/store. Captured source frames contain only bytes actually received from TCP, not generated client receipts.

Build, raw TCP, client facade, Godot actor resource loading and rendered-image evidence are distinct gates. A server-only pass must not be labelled client-loaded or rendered. Standalone planner and native-factory proof packages remain separately pinned; they are not replaced by this integration.

The literal `source-test-password` in the executed TCP test is deliberately public synthetic fixture input. It is only for loopback tests in fresh isolated temporary account/save directories, never for real accounts or an externally accessible service. Actual generated auth/session/token/save files are private runtime artifacts and are not part of this source checkpoint. This explanatory paragraph was added after server validation; executable test and product bytes remain unchanged.
