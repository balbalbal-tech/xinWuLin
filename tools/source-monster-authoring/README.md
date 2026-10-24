# NEW full-source monster configuration authoring

This is a configuration importer/exporter, not a population activation entry point. It reuses the exact existing GS `SourceSpawnCatalog`, `Files`, and `Pak` source parsers. No original server, Lua scripts, sockets, saves, model-name inference, or coordinate projection runs.

Build `SourceMonsterAuthoring.csproj` with .NET 8. Invoke its executable with four absolute arguments: original loose source root, maps_s.pak, effective-map-catalog.json, output directory. The source root contains maps/map_list.ini, settings/npcs.txt, and settings/npc/npc_replace_name_{old,new}.txt. Input bytes are SHA256-pinned in the output manifest. The inventory must match the actual map-list key set and each original stem.

Import/verify exported configuration using `python3 verify_configuration.py OUTPUT`. The reusable Python `import_configuration(root)` function validates file pins, duplicate JSON keys, map coverage, template row bytes, cross-references, native integer positions and disabled runtime flags. It never starts gameplay. Generated data lives at `config/source-monster-authoring/`.

## Stable identity and schema 1

- Every document identifies `schemaVersion: 1` and `sourceRevisionSha1`.
- `templates-NNN.json`: `sourceTableSha256`, exact 54 `headers`, and `templates[]`. Each row retains `templateKey = npcs:{tableSHA256}:{physicalLine}:{rawRowSHA256}`, `rawTemplateName`, `rawNameGbkHex`, source `nativeLookupHash`, 54 `sourceCells`, and raw row SHA256 without CRLF. Blank names and duplicate names remain separate rows; empty-name native hash is 0. No winner is guessed.
- `placements-through-NNNNN.json`: up to 32 `maps[]`, keyed by `sourceGsMapId` and source revision. This joins the separate map-authoring catalog without inventing a client map binding. Parsed maps retain original stem/rectangle, source witnesses, sort operands, dynamic records and fixed region records. Regions without fixed NPC records are summarized by `regionCoverage`; no nonexistent bytes are fabricated.
- Dynamic record `nativeCandidateAnchors[]` retains source `index`, `fileOffset`, `x`, `y`. These are candidate source positions, not promised spawn placements. Native sort/anchor selection remains separately described by `sorts`.
- Fixed rows use `nativeX`/`nativeY`. Both record kinds retain display name, raw template resolution/candidates, script text/raw hex, record hash/offset/index, source virtual path and SHA256. Origin key is `gs:{mapId}:{virtualPathGBKSHA256}:{sourceContentSHA256}:{fileOffset}:{recordIndex}`. Dynamic/fixed consumers must retain the record kind as well.
- Every unresolved map remains present as `BLOCKED_STRICT_SOURCE_PARSE` with its precise reason and original inventory witness. A strict failure does not become a zero-monster success.
- `coverage.json` separates imported source counts, blocked maps and runtime enabled count (always zero). `manifest.json` hashes all output shards and inputs.

The current explicit reader compatibility allows only an existing Main section with absent NpcSorts to mean zero dynamic sorts. Other missing fields, duplicate sections, missing source bytes and unresolved names are not silently repaired. Unknown client models stay null and runtime activation stays false.

## Explicit recovered loose source overlay

A fifth optional argument supplies a separate loose-source root. Only `origin: loose` entries explicitly listed by the pinned effective-map inventory are consumed. Every file must exactly match its recorded byte count, SHA256, and Git blob SHA1 before it enters the ordinary loose-before-package adapter. All listed witnesses are required when this mode is selected. There are no map-ID exceptions and no guessed encoding transforms in the importer. Materialize the original verified bytes before invoking it.

Use `pack_configuration.py RAW_OUTPUT FRESH_COMPRESSED_OUTPUT` for deterministic gzip shards. It preserves all counts and exact source identities, recursively splits map groups until each compressed blob is at most 200 KiB where a single map permits, and records encoded/decoded hashes and lengths. The strict importer reads either raw or compressed bundles with a 32 MiB per-document decoded limit.
