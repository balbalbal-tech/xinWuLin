# Full GS task configuration, version 1

This is lossless source configuration, not a promise that all tasks are executable.
The deterministic importer authenticates four original GS tables by size, SHA256 and Git blob identity, decodes CP936 exactly like the existing catalog, and preserves all numeric rows, original line numbers, cell order and empty cells. Main 1272, condition 1870, prize 1648, dialog 3756.

Generate from the existing StarterStory Resources directory:

    python tools/source-task-configuration/generate.py --resource-root server-business/Online/StarterStory/Resources --pins tools/source-task-configuration/source-pins.json --output server-business/Online/StarterStory/Resources

`source-task-configuration.v1.json.gz` is consumed by GsTaskSourceCatalog through SourceTaskConfiguration when present. Every property and every row/cell must match the authenticated original tables before any configured table is published. Missing file preserves the old path. A present corrupt file fails closed. The existing NEW content override and whole-task condition/action compiler remain downstream and unchanged. No runtime admission, listener, task bitmap or item semantic rule is widened.

`source-task-provenance.v1.json.gz` is an authoring/reference graph, not an admission document. It preserves exact main raw cells and expressions, reference source line sets, and all dialog row locations. Missing and ambiguous references remain explicit, as do unsupported expressions. Actual conditions/rewards/dialog contents are the corresponding full configuration rows, not inferred substitutes. NPC names remain raw strings and sourceContact stays null until an explicit full-origin contact binding is available. Source script execution and generic task runtime readiness are not implied. Never map NPC names or UID to an exact source contact automatically.

Next integration: ingest the full placement inventory's origin keys as candidate evidence and add explicit contact selection and supported semantics, keeping unresolved/ambiguous rows blocked. No 261–263 special cases.

Validation performed for this batch: loader compilation with warnings as errors and independent original-source-versus-config schema/integrity read. Full Host compilation also passed with isolated obj/bin and the unchanged published dependency assemblies; transitive content-copy recursion was disabled for this compile-only build. GUI, listener and regression execution are deferred under the user's configuration-first instruction.

Both exports use deterministic gzip (mtime zero). The real reader caps compressed input at 4 MiB and decoded JSON at 16 MiB. Schema applies to the decoded JSON.
