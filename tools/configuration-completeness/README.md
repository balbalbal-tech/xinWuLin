# Cross-catalog configuration completeness

This command checks configuration identity and references, not game acceptance. It does not start a Host, listener, GUI, Lua script, player, inventory or save. Configuration import success never changes runtime admission. Item configuration is checked only with the explicit --include-items option; otherwise it is reported not-requested-not-checked.

Build the data-only probe with the repository SDK:

    dotnet build tools/configuration-completeness/ConfigurationCompleteness.csproj -c Release -m:1

The project links the existing production task configuration reader/reference index, NPC presentation reader, skill coverage reader/relation index. It does not copy their schemas or widen their rules. Its local immutable carrier types are the task source row and the three-integer item descriptor key used by the linked production readers. Neither carrier supplies parsing, admission or item behavior. Monster strict and unlinked importers and the existing map authoring verify CLI are invoked unchanged.

Run from a complete checkout containing all locked configuration batches:

    python tools/configuration-completeness/check.py --root . --dotnet /path/to/dotnet --probe tools/configuration-completeness/bin/Release/net8.0/ConfigurationCompleteness.dll --map-verifier tools/source-map-authoring/bin/Release/net8.0/SourceMapAuthoring.dll --map-definitions /path/to/pinned/definitions --map-binding-index /path/to/explicit-binding-index.json --output /path/to/configuration-report.json

The map verifier must be built from tools/source-map-authoring/SourceMapAuthoring.csproj. Its existing verifier requires the pinned definition inputs and explicit private binding index; those are not silently substituted with an earlier receipt. A missing input, unexpected hash, duplicate JSON property/key, unknown source ID, changed row, or bad cross-catalog reference causes a nonzero exit. Unresolved source semantics are not validation failures: they remain explicit unknown/blocked fields in the report. No success report is emitted after a failure.

inputs.lock.json fixes this reviewed snapshot's exact artifacts and linked reader sources. Every listed file is authenticated before dynamically importing the existing Python verifier. Bundle readers additionally enforce their own encoded/decoded pins, budgets and reference rules. Updating a catalog requires a reviewed lock update, not an automatic trust-on-first-use refresh. Build the probe from those locked sources; externally supplied executable paths are trusted tools, not data from the catalogs.

Cross-checks include exact revision:mapId sets, NPC full source-row IDs versus monster template IDs, all fixed-record origin identities, source field equality of every task NPC candidate, original task row line/name provenance, task source pin/Git blob equality and skill source/reference identity. Map aliases remain separate map IDs. Unlinked source records remain unlinked; same-name candidates never become authorized contacts.

The report separates imported configuration, unknown mappings, blocked source/runtime readiness and runtimeAdmissionGranted=false. Existing separately admitted gameplay remains unchanged and is not counted by this command. The reference report covers693 maps,4952 NPC rows,461 dynamic records/32933 anchors/3814 fixed records,1272 tasks and2895 skills. Known gaps include691 unknown client-map associations,4952 unknown source-model mappings,62 unlinked map components,22 missing task references/38 uninterpreted task expressions/104 missing dialogue keys, and3 unresolved numeric skill references. This is complete inventory accounting, not a claim that all content is playable.

The base lock contains136 real source/configuration inputs (including the item reader source), plus33 optional item inputs (one parts manifest and32 configuration-data shards). Transient __pycache__, compiled DLL/PDB, bin and obj build outputs are never source inputs. The explicitly declared chunks/*.bin files are pinned configuration bytes, not build binaries. The coordinator disables Python bytecode-cache writes and uses a fresh temporary cache prefix before importing the strict readers, so stale adjacent bytecode is not consumed either.

## Optional sharded items

Build after installing the final item configuration batch. The probe embeds the same parts manifest and32 chunks under the exact logical resource names used by SourceItemConfiguration.Current. Add --include-items to the Python command to verify the external manifest/chunk pins, invoke that unchanged production reader, and report source coverage and tuple ambiguity. No old monolithic gzip path is used. Both source revision and the embedded reader's manifest/part/aggregate/decoded hashes are checked.

The optional reference report contains195 inventoried files,193 byte sources,179 decoded tables,14 preserved opaque-byte sources and2 explicitly unavailable sources;94395 physical rows and38339 numeric descriptors. There are30247 distinct descriptor tuples and7646 tuples with multiple source rows. FindAll retains all typed source-path/line/hash candidates; this command never calls RequireUnique to select a winner and never grants, equips, uses or issues an item. These gaps and ambiguities are configuration facts, not inferred zero values or default assets.
