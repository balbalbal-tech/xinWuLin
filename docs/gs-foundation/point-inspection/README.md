# Optional original-GS integer point inspection

This integration adds bounded point queries to Bootstrap and `GsConfigInspect`, reusing the committed [WorldMap.QueryGsPoint contract](../world-map/README.md). It returns original static Barrier codes and raw MapTrap IDs with independent knowledge states, original loader results, selected-source provenance and request-local cache statistics. Movement remains `NotPerformed`; no script, entity, service, world or network starts.

Baseline: `7b9a921a27ea47634bff5301d73597dd6c28b906`. Original GS package pin: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Explicit input and provenance

`GsPointInspectionRequest` accepts 1..64 immutable `GsInspectionPoint` values. They are signed 32-bit **GS integers passed directly to QueryGsPoint**. There is no Unity/client grid interpretation or implicit Lua wrapper `<<5` conversion. Duplicate points remain in caller order.

CLI uses repeatable `--gs-point GS_X GS_Y` together with existing explicit `--map-id 100 --server-count N --effective-server-indices ...`. Invalid, missing, fractional, signed32-overflow and 65th point inputs are rejected before any host file is read. No prior snapshot/file import option is added.

```sh
GsConfigInspect --package-config ORIGINAL_SERVER_PACKAGE_INI \
  --pak 5c646174615c73657474696e67735f732e70616b ORIGINAL_SETTINGS_PACKAGE \
  --pak 5c646174615c6d6170735f732e70616b ORIGINAL_MAPS_PACKAGE \
  --map-id 100 --server-count 1 --effective-server-indices 1 \
  --gs-point 46320 88048 --gs-point 46320 88049
```

The optional Bootstrap `pointRequest` uses the same immutable FileSource as configuration/map/NPC/script inspection. A narrow internal overload of MapInspection hands out the `Recovered_MapDescriptor` constructed from the actual map_list/worldset/wor bytes in that inspection. It is never rebuilt from public report fields or a saved JSON file. The old public MapInspection signature and behavior remain available.

Assignment mismatch returns a classified `points_not_queried` result with zero results/cache reads; it does not query even an outside point. Metadata failure likewise prevents descriptor publication. The existing Map100 integration's **2,048-region candidate cap remains a descriptor gate**: larger metadata is unsupported in this adapter even for a single point. This is narrower than the standalone WorldMap API.

Once that metadata/assignment gate passes, the accepted descriptor remains available if the independent full-map member traversal encounters a rejected region or stops early. A point query then reports its own actual result. The tests include an early bad region (0,0) stopping full-map inspection while a later requested healthy loose region (1,0) still returns its own code and hash. This does not turn the full-map result into success.

## Knowledge, completion and execution

Results are the existing immutable `Recovered_MapPointQuery` records, without relabelling integer codes:

- Resolved: each source-derived field is independently Known; code 0 is only a source return code
- OutsideMap: original static code 255 is Known, MapTrap is NotApplicable; no point source read
- RegionNotObserved: both fields NotObserved, limited to the supplied FileSource catalog; not a claim of original OS open failure or a reason to create cleared grids
- SourceReadRejected: both fields Rejected; FileSource exposes no selected decoded bytes/origin on extraction failure, so the adapter fabricates neither a digest nor an origin
- RegionFormatRejected: both fields Rejected and the actual selected byte hash/origin remain available; no later-package or valid-package replacement for a bad loose member
- PriorStateRequired: short present files retain Known Barrier 0 and MissingPrior MapTrap. This adapter never supplies a prior, including after cached repeated queries
- CoordinateUnsupported: source signed arithmetic/index safety boundary stays unsupported

Original field loader returns remain separate from knowledge. A field cleared by a loader returning 0 can be Known zero; that is not a successful movement decision.

`Complete` means all requested point outcomes were returned, including explicit unknown/rejected/unsupported outcomes. Assignment mismatch is completely classified but returns no point outcomes and is unsuccessful. Metadata/descriptor unavailability is incomplete. `PointInspectionSucceeded` requires every requested result to be Resolved or OutsideMap. CLI exit 0 still requires configuration and every other requested feature to succeed; a successful point cannot mask a failing full-map traversal. Exit 2 reports unsupported/incomplete read outcomes and exit 64 reports invalid arguments/explicit disk input problems.

All query records and the enclosing report state Movement=NotPerformed and ScriptExecuted=false. DynamicBarrier and PathPlanning remain Unsupported. No code is called “walkable”, “admitted” or given permission semantics.

## Bounds and input safety

- Request collection uses Take(65), even for infinite caller enumerables; public values are copied
- Each request gets a fresh WorldMap query with at most 64 cache entries and 262,144 owned grid-array bytes. No cache is shared across requests, inputs or source labels
- Cache source-read statistics count only point queries, not the separate existing full-map inspection
- At most 64 point member-read attempts can occur; repeated unobserved/rejected/short members are cached within that bound
- Existing WorldMap accepts at most 8 MiB per decoded region; FileSource may first decode an existing bounded PAK member up to 32 MiB. These are post-decode acceptance bounds and **not** a total allocation/work budget. Failed queries are bounded by request count as well as cache, not interpreted as absent
- Existing map/catalog/CLI resource caps remain. No new arbitrary disk path or file binding is introduced. Existing `--map-loose` accepts explicit audited virtual map paths only, and no virtual path becomes a host filename
- CLI expects caller-supplied ordinary files; the existing sequential symlink check is not an atomic sandbox against hostile concurrent filesystem mutation

No worlddb, original client mapping, original GS/native execution or Lua execution participates. The existing standalone WorldMap exhaustive source proof remains in its own published evidence; this integration does not repeat its entire map corpus.

## Actual source checks and controlled edit

The compact acceptance includes:

- GS (46320,88048) → static code 1; (46320,88049) → code 0 from the same original triangle member SHA256 `12e266b9610bce61e101c3cbee1c61832a1a4d93218afb6a7203318dc3a96c02`
- GS (41983,89760) → (41984,89760), across region (81,87) to (82,87), retains raw MapTrap `0x3d72c6a5`
- Outside point (0,0) → original code 255 with no point source read
- An unobserved region is selected from the **current runtime map traversal**, not an archived evidence JSON
- Six ordered points including a repeat yield three point source reads, two hits and 12,288 owned grid bytes
- The own C# test extracts the exact live triangle member through the existing PAK reader, edits a runtime copy of one section-0 cell to raw `0x12`, and supplies that explicit loose file to a fresh library/CLI run. The result becomes code 2 with the edited byte hash. Original packages remain unchanged

Only requested point records, source summaries and necessary controls are recorded. Full 540-region results regenerate under runtime, not duplicated in this stage's archived evidence.

## Recorded validation

- Point integration: 7 scenarios / 46 assertions; CLI 25 checks
- Bootstrap regression: 10 scenarios / 54 assertions; CLI 17; direct ELF witness 23
- Map regression: 8 scenarios / 97 assertions; CLI 17
- NPC regression: 7 scenarios / 52 assertions; CLI 32
- Script regression: 8 scenarios / 48 assertions; CLI 31
- All four old composition runner entrypoints actually executed independently; their eight assertion source files are unchanged
- All builds passed with zero warnings/errors. The README hash was unchanged during the old-entrypoint test run
- Independent source review found no blocker; it did not independently execute tests

## Reproduce and historical evidence

Use the installed official .NET SDK. `GS_BASE_REPO` optionally points to the baseline repo for separate staging validation and defaults to the current repo after integration.

```sh
export DOTNET=/path/to/existing/official/dotnet
export GS_BASE_REPO=/path/to/repo
export GS_PACKAGE_INI=/path/to/inputs/gs-authority-source-texts/server_package.ini
export GS_SETTINGS_PAK=/path/to/inputs/gs-packages/settings_s.pak
export GS_MAPS_PAK=/path/to/inputs/gs-packages/maps_s.pak
export GS_SERVERLIST_PAK=/path/to/inputs/gs-packages/serverlist.pak
export GS_NPC_TEMPLATES=/path/to/inputs/gs-authority-source-texts/settings/npcs.txt
export GS_NPC_RESOURCES=/path/to/inputs/gs-authority-source-texts/settings/npcres/普通npc资源.txt
export GS_NPC_REPLACE_OLD=/path/to/inputs/gs-authority-source-texts/settings/npc/npc_replace_name_old.txt
export GS_NPC_REPLACE_NEW=/path/to/inputs/gs-authority-source-texts/settings/npc/npc_replace_name_new.txt
export GS_SCRIPT_INIT=/path/to/inputs/gs-script-registry-source/settings/script_init.txt
bash tests/GsConfig.PointInspection/run-tests.sh
```

New acceptance reports and generated regression projects use `runtime/gs-config/point-inspection`. Existing module/CLI projects retain their established runtime build paths. Every test only writes runtime; archived docs/evidence do not regenerate automatically. No prior frozen stage manifest is overwritten.

For this bounded integration the four old runner dependency lists are minimally extended with RegionGrid and WorldMap; no general runner refactor is mixed in. Their assertion sources remain identical. Each old runner is also executed independently against this composition. `baseline-changes.json` records old/new hashes of existing modified files against the stated baseline; earlier manifests identify their own historical commits. `files.txt` and `SHA256SUMS` define this stage's exact delivery.
