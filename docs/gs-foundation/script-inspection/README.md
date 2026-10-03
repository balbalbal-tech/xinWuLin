# Optional script startup inspection

This stage composes the committed byte-only `ScriptStartup` reader into Bootstrap and `GsConfigInspect`. It queries the same immutable `Recovered_GsFileSource` used by configuration/map/NPC inspection. It never creates a registry, validates a script source, executes Lua, invokes a callback, starts a world/player or claims original GS Init success. `ServerReady`, `ScriptsRegistered`, `LuaExecuted` and `CallbacksInvoked` remain false.

## Source contract and result meaning

Baseline commit: `0c18f9ee7dabf60e6ff044910629199fff54e47c`. GS source pin: `5988037fa7f800370581c30c23d3b12a37655a9c`.

The existing [ScriptStartup contract](../script-startup/README.md) supplies the implemented byte rules. The new adapter adds no script-business interpretation:

- Original manifest consumer `0x6f5de2`: rows 3..height, numeric column 4, 256-byte getter capacity; raw `\settings\static_script` prefix. Duplicates, case sensitivity and prefix near-matches remain visible
- Original `script_init` consumer `0xd78bd6`: rows 3..height, exact `Enable`, `Script`, `FuncName` header lookup. Named integer getter `0xf5ae5c..0xf5af19` uses capacity 32 and status 1; original nonzero gate `0xd78d61..0xd78d66` includes negative values. Script/function capacities are 128/64
- Disabled script/function fields are explicitly inspection previews. Original GS only called those getters after the nonzero Enable gate
- `\data\settings_s.pak.txt` is queried before `\settings\script_init.txt`. A fresh, explicitly NEW isolated ProvenColdStart selector is shared by these two stages only. It is separate from the NPC inspector's isolated selector and makes no claim about live GS warm state
- Selector file `\settings\xx_config.ini` is read through that same FileSource, projected only through its audited Main/Switch and FilePath_X API. Reports retain hash/origin, Switch, count and state; they never export original body, comments, arbitrary values or the full X_i list

`Complete` means each stage was classified/parsed within the inspection's supported limits. A `NotSupplied` stage is a complete classification of the caller catalog, so both missing tables may still give Complete=true. `ScriptInspectionSucceeded` additionally requires script_init to be ParsedPlain or EmptyTable. No inspected candidate means a registered/loadable/executed script.

Known statuses stay separate:

- `NotSupplied`: no matching entry in the configured loose/mounted sources; not an observed original OS file-open failure. The optional manifest does not initialize the selector in this case
- `ParsedPlain`: selector actually selected the plain parser; a header-only table can have zero data rows
- `EmptyTable`: an opened zero-byte table, including a transform-selected empty stream; it is not a missing source
- `UnsupportedSelector`: unknown selector observation or selected transformation; bytes are not sent to the plain parser
- Decode, expected selector hash/projection, parse, row or output-budget rejection: explicit failure, no replacement source or plain fallback. Already-observed selector state is retained even if parsing fails

The supported failure policy reports both stages independently, using the shared state already observed. A malformed manifest can fail the overall inspection while a following script_init is separately inspected; this is an inspection policy, not a claim that original GS continued startup under every such failure.

## Actual source differences

The actual package and explicit loose table are different profiles, not assumed same-version:

| Selected script_init | Bytes | SHA256 | Data rows | Call candidates |
|---|---:|---|---:|---:|
| settings package member | 155 | `5cff54e112ce8bd35648e7c003bb46f22a1c124b438d9a4d43b27496872e9bb8` | 2 | 2 |
| explicitly supplied original loose | 156 | `1451eca5343a5ec271ac054ebd0e9612361825c199685e177087b2d39859ee72` | 2 | 0 |

The optional manifest is NotSupplied in both actual input profiles. Manifest parsing tests use explicitly synthetic bytes and never substitute that fixture into the actual report. A runtime copy of the original loose table with the first Enable changed from 0 to 1 produces one candidate and a different reported hash; original input files stay unchanged.

A table's verified observation is built from the selected bytes and their computed SHA. This proves internal content consistency of the snapshot, not independent authenticity or agreement with the loose GS pin. Source identity/origin is retained. The selector default expected hash is the previously pinned original hash; an explicit caller hash is labelled as caller-selected evidence, not a new original-authority claim.

## Public entry and explicit inputs

Optional library parameters append `ScriptStartupInspectionRequest? scriptRequest` and bounded `IEnumerable<SuppliedInput>? scriptLooseInputs` to `Recovered_ConfigBootstrap.Inspect`. With no request the new report is null and previous behavior is retained.

CLI options:

```sh
GsConfigInspect --package-config ORIGINAL_SERVER_PACKAGE_INI \
  --pak 5c646174615c73657474696e67735f732e70616b ORIGINAL_SETTINGS_PACKAGE \
  --script-startup \
  --script-loose 5c73657474696e67735c7363726970745f696e69742e747874 EXPLICIT_SCRIPT_INIT
```

`--script-loose VIRTUAL_PATH_HEX FILE` permits only script_init, the manifest and xx_config; at most three bindings. `--script-selector-sha256 HEX` permits an explicit expected selector identity. Both require `--script-startup`; script inspection itself does not require map or NPC inspection. Existing map/NPC options can be used at the same time.

All loose bindings, across every input kind, are checked for the same separator-normalized virtual path before FileSource construction; CLI checks before any disk reads. NPC and script cannot each bind xx_config to potentially conflicting files. Bind it once and both inspectors see that same FileSource entry. Original exact-path then ASCII-lowercase source rules remain unchanged; this guard does not add a case-folding override policy.

Exit 0 requires the configuration read and every requested inspection to succeed; exit 2 reports unsupported/incomplete/read outcomes; exit 64 rejects invalid arguments or explicit disk input problems. Read success does not start a service. No virtual path becomes a System.IO filename. Host files come only from explicit caller CLI arguments. The sequential symlink check is not an atomic hostile-filesystem sandbox; this CLI expects supplied ordinary files.

## NEW safety bounds

- At most three script loose entries, collected with Take(4), even for an infinite enumerable
- 64 KiB selector, 128 selector paths; one MiB per script table, 10,000 data rows plus two headers and existing one-million dense-cell limit
- 128 KiB aggregate projected raw field bytes across manifest and init; JSON hex encoding expands these bytes. A failing table emits no partial rows or candidate counts; an earlier complete table stays visible. Budget rejection preserves the successful selector decision/state when already available
- Existing per-source and aggregate 512 MiB supplied-catalog bounds remain; CLI enforces per-binding and remaining aggregate size before allocation
- Package table limits apply after a bounded FileSource member decode, whose existing cap is 32 MiB. Row checks are the reader's preflight; output limits happen after the reader constructs its bounded result. These are not total heap/work bounds

No worlddb or derivatives, original GS, original Lua, credentials, external network, directory scans or hidden runtime caches participate.

## Recorded validation

- New integration: 8 scenarios / 48 assertions; CLI 31 checks
- Existing Bootstrap: 10 scenarios / 54 assertions; CLI 17; direct ELF witness 23
- Existing MapInspection: 8 scenarios / 97 assertions; CLI 17
- Existing NpcInspection: 7 scenarios / 52 assertions; CLI 32
- Every old entrypoint was actually rerun independently against the revised composition; no old assertion was loosened
- All builds: zero warnings and errors. Final test run left the pre-existing stage documentation bytes unchanged
- Independent source review: resolved findings, no remaining blocker; this review did not independently execute tests

## Reproduce and historical hashes

Use the installed official .NET SDK. `GS_BASE_REPO` optionally identifies the baseline repo when validating an independent staging tree; it defaults to the current repo after integration. Tests snapshot the eight committed reader modules into runtime and compile against that snapshot.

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
bash tests/GsConfig.ScriptInspection/run-tests.sh
```

New acceptance reports and regression artifacts go under `runtime/gs-config/script-inspection`. Existing Bootstrap/CLI projects retain their `runtime/gs-foundation/bootstrap` build paths, and each independently run old entrypoint uses its existing runtime subtree. All outputs remain under runtime, including full runtime regression results. Archived evidence stays unchanged. Old Bootstrap, MapInspection and NpcInspection run-tests entrypoints are also executed independently; their only source change is adding ScriptStartup to their dependency snapshot lists. The old assertion sources are unchanged.

[baseline-changes.json](baseline-changes.json) records the baseline commit and old/new hashes of modified existing files. Old stage manifests deliberately remain untouched and identify their historical commits; they are not claims about the new composed source version. [evidence](evidence/) stores compact new results, dependency hashes and regression summaries, not repeated full 540-region reports. `files.txt` is the exact delivery whitelist and `SHA256SUMS` verifies that delivery.
