# Optional NPC-definition inspection through the selected GS sources

This slice connects the committed ConfigurationSelector and Npcs readers to Bootstrap / GsConfigInspect. It uses the same immutable FileSource and freshly queried Map100 raw records. No forensic report JSON is runtime input. It does not start a world, NPC, Lua interpreter, login, network service, original GS or Unity presentation. `ServerReady`, `NpcCreated`, and `ScriptsValidatedOrExecuted` remain false.

## Source profiles change the answer

The fixed source repository pin is `5988037fa7f800370581c30c23d3b12a37655a9c`. For the explicit original inputs, both complete source profiles resolve38 fixed map records into20 template hashes and20 resource keys:

| Selected four-table profile | Paired matches | Names changed | Queried candidates |
| --- | ---: | ---: | --- |
| settings package members | 38 | 38 | one candidate for each queried key |
| four explicitly supplied loose files | 38 | 0 | one candidate for each queried key |

The complete template catalogues still contain36 package /26 loose repeated-hash groups. They are reported, not guessed away. The38 records are fixed pre-creation records across36 regions, not all dynamic/random NPCs. Their runtime map digest is `1e284d7c516a527de429cbada69a7003d1fc664af80a023981670d5d10731391`.

`SourceProfile` is derived from each selected table's actual `Origin.Kind`, not from a caller label. A mix of loose and package inputs is explicitly mixed. Every table reports its exact virtual query bytes, selected origin, content size/hash and selector decision. Equal filenames or source identifiers are not a version guarantee.

The four exact original table paths are `\settings\npcs.txt`, `\settings\npc\npc_replace_name_old.txt`, `\settings\npc\npc_replace_name_new.txt`, and the ordinary resource table with authoritative GBK-byte path hex `5c73657474696e67735c6e70637265735cc6d5cda86e7063d7cad4b42e747874`. Text identity remains byte-exact; no whole-table GBK/UTF-8 conversion is introduced. Source row numbers are provenance, not template IDs.

The CLI test modifies one explicit loose `npcs.txt` copy at a row verified against the live raw template name, changing only its `NpcResType` to another observed valid resource key. A new inspection returns that new resource row and a new source hash. The eight original input files remain byte-identical. The changed file is clearly an explicit NEW fixture, not a pinned original table or cached report.

## Selector evidence and data handling

The selector file is queried as original bytes `\settings\xx_config.ini`. Its original1717-byte content hash is `56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5`. The existing projection retains only `[Main]/Switch`, `[FilePath_X]/Count` and allowed `X_i` values. This integration reports only the control fields/counts, source hash and decisions; it never exports original body, comments, unrelated settings or cryptographic material. Tests deny an unrelated synthetic marker both as plaintext and hexadecimal.

A new inspection creates one explicitly labelled **isolated fresh ProvenColdStart model**, shared across the four table decisions. This is not a claim about a live GS process's warm state. Exact original table-query bytes are passed to the selector without case/separator/whitespace normalization, even though the separate file opener has its established path handling. Successful initialization is cached for that model and not reset per table.

The default expected hash is the previously verified pinned selector identity. An explicitly selected NEW selector requires `--npc-selector-sha256` with the caller's expected hash; the report labels that basis `caller_supplied_expected_hash_not_original_authority`. A matching caller-supplied hash establishes byte consistency, not original-GS authenticity. A hash mismatch or malformed projection is unsupported, never a KnownOpenFailure.

No supplied selector observation means Unknown/Unsupported. This adapter does not invent deployment-wide absence or use the original known-open-failure plain fallback. A missing target table gets its own catalog-scoped observation / TableOpenFailed. `UnsupportedTransform` is never passed to the plaintext parser. `EmptyTableSuccess` likewise does not make a complete NPC definition profile. The integration requires all four tables to be observed, nonempty and selected plain before constructing definitions; that is a disclosed NEW completeness requirement, not a replacement for the original optional replacement-table failure behavior.

## Reference resolution and completeness

Name replacement uses the committed paired same-row, double-hash plus double-exact-byte comparison and first-match semantics. “Matched” and “changed” are counted separately. Template lookup uses recovered name hash and retains all candidates, with no extra exact-name filtering that could hide unresolved collisions. Resource lookup is an exact-byte reference join and retains all ten raw resource cells plus raw template weapon/default/init-script cells.

Candidate groups are shared by hash to avoid repeating identical output for each fixed record; resource lookups are cached by exact resource-key bytes. These immutable per-inspection optimizations do not choose a collision winner. A missing template/resource is scoped to the complete selected table, not a global absence claim. An ambiguous or missing reference can finish the query (`Complete=true`) while `NpcInspectionSucceeded=false`. No model existence, script registration, Lua validity or runtime NPC success is inferred.

Report records preserve the map record index/region/file-offset/source hash, original and replaced names, paired source row, name hash and resolution status. The current map record digest links the compact result to its live input; the new frozen evidence does not duplicate the full540-candidate reports. Output-budget failures retain only complete record/group prefixes. Resource-key counts are derived from retained candidate groups, never partially built discarded groups.

## Bounded explicit inputs

NPC loose bindings are a separate collection of at most5: the four exact tables and selector file. The library observes at most6 items before rejecting an oversized/infinite enumerable. CLI validates the complete option set before file reads, requires an explicit NPC request plus explicit MapId100/ServerCount/effective indices, and permits no new directory scan. Configuration or PAK virtual paths never become host paths. The previous accidental `servercfg.ini` exclusion and documented ordinary-file/sequential-symlink limitations remain; this is not a hostile-filesystem sandbox.

NEW integration budgets:

- selector64KiB /128 declared or kept paths
- each definition table2MiB; base+map+NPC input bytes still total at most512MiB
- each parsed table10000 rows, within the existing parser's1,000,000 dense-cell limit
-64 candidates per hash,1024 candidates in total; over-limit collisions are rejected without truncating/picking a winner
-4096 raw bytes per output cell and512KiB aggregate raw bytes represented by hex

CLI file-byte budgets are checked before content allocation. For a PAK member these narrower byte limits are checked **after one bounded FileSource extraction**, whose existing limit is32MiB per member; at most the selector plus four fixed table queries occur. Row limits are checked after the existing bounded KTab parse. None of these is described as a total-process heap or pre-decode work cap. Mechanical Unsupported fields disclose those boundaries. Aggregate tests cover a failed second group after a completed first record, and17 hashes ×64 candidates hitting the1024 total cap without corrupting the retained prefix.

## Run

Keep the existing four package/config inputs and explicit map selection, then add:

```sh
--npc-definitions
```

For the explicitly supplied four loose tables add their virtual path bytes and host files:

```sh
--npc-loose 5c73657474696e67735c6e7063732e747874 "$GS_NPC_TEMPLATES" \
--npc-loose 5c73657474696e67735c6e70637265735cc6d5cda86e7063d7cad4b42e747874 "$GS_NPC_RESOURCES" \
--npc-loose 5c73657474696e67735c6e70635c6e70635f7265706c6163655f6e616d655f6f6c642e747874 "$GS_NPC_REPLACE_OLD" \
--npc-loose 5c73657474696e67735c6e70635c6e70635f7265706c6163655f6e616d655f6e65772e747874 "$GS_NPC_REPLACE_NEW"
```

No NPC option preserves existing bootstrap/map behavior. NPC inspection requires a complete selected runtime map; a no-match or failed map is explicitly not inspected. CLI exit0 means every requested read-only inspection succeeded,2 means unsupported/incomplete/unresolved inspection,64 means invalid CLI input. None means ServerReady.

## Final verification

New NPC tests pass **7 scenarios /52 assertions and32 CLI checks**. Existing bootstrap10/54 +CLI17 and map8/97 +CLI17 pass unchanged. Both old runner entry points were also executed independently after their minimal dependency-list updates; bootstrap additionally passed23 original static ELF checks. All four new build graphs and independent runner builds report0 warnings/0 errors. The independent technical review is resolved; no original GS or Lua execution occurred.

## Reproduce and stage history

Set the existing official `DOTNET`, the four explicit bootstrap file variables (`GS_PACKAGE_INI`, `GS_SETTINGS_PAK`, `GS_MAPS_PAK`, `GS_SERVERLIST_PAK`), and the four NPC file variables above, then run:

```sh
bash tests/GsConfig.NpcInspection/run-tests.sh
```

`GS_BASE_REPO` identifies the committed baseline during separate staging, and defaults to the current repo root after integration. The script snapshots the seven named committed dependency modules, then reruns unchanged bootstrap/map test Programs and their original CLI scripts against the revised Bootstrap. NPC-specific tests follow. Outputs, full transient map results and edited fixtures remain under `runtime/gs-config/npc-inspection/acceptance`; tests never rewrite old/new docs evidence.

The old bootstrap/map runner changes only expand their dependency snapshot lists to include the now-required committed Maps/ConfigurationSelector/Npcs projects. Their test source and assertions are unchanged. Historical stage manifests remain tied to their own commits and are not rewritten. `baseline-changes.json` records the baseline commit and old/new hashes of modified files; new integration checksums describe this stage only.

Frozen evidence is compact: scalar regression summaries, input/dependency hashes, the two NPC profiles, the concrete template-edit comparison, and review. No packages, full tables, selector body, scripts, or duplicate540-candidate archives are added. Build paths are normalized to `<repo>` / `<baseline>` in recorded logs. See the preceding [selector](../config-selector-dotnet/README.md) and [definition contract](../npc-definition/README.md) for original source addresses and independent decoder/reference evidence; this slice is their bounded integration, not new original-GS execution proof.
