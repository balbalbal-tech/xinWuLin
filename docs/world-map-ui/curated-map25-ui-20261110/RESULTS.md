# Visible map25 source-curated, read-only NPC subset

Native first attempt PASS204 on1920x1080 and560x1080; pure source/matching layer previously PASS481. Counts are separate stages, not685 full-client assertions. This UI candidate builds on published zoom-query View329434b8 and the exact tested WorldMapCuratedNpc helper.

## User-facing behavior

The default remains All configuration and existing role filters remain. A new “原版精选（泉州·只读）” mode is enabled only for map25. It explicitly says the51 verified candidates are a partial source subset, not the complete original list. Only exact current catalog matches survive, using original spawn.entry to MapNpcshow.Id with nonplaceholder and isShowMinimap/show source evidence. It does not misjoin MapNpcshow.mapid or rename from MapNpcshow.name. Display names remain current matched character names. NEW stable spawn-ID ordering breaks equal-inorder ties and retains all instances.

In this mode, left and right clicks only locate/highlight the static map point. They issue no NPC walk, coordinate walk or portal request. Ordinary all-mode behavior is unchanged. Source membership is not permission. Unknown/unrestored maps disable the partial mode and keep the full configuration directory; missing source data is not classified as original hidden=false. Reset restores the default full directory.

## Actual native evidence

Each width checked native51-row source order, source-mapid2/prototype1138/spawn22611 remaining in map25, partial-scope notice, selector geometry, exact/no-match query, reset, disabled unsupported-map mode, and retirement of the prior all-mode callback and old owner. A real physical left click in ordinary mode emitted exactly1 NPC event per width as a positive hit test. Subsequent curated physical left/right clicks located the configured point and emitted zero additional NPC, coordinate or portal events. The observer does not dispatch these events to Main/network.

Mode selection and query change explicitly call actual control signals; this is real View binding plus physical row clicks, NOT a popup-menu keyboard test. It does not claim OS input, rendered pixels, all maps, complete Main/Host or online acceptance. The fixture uses65 map25 NPCs from the existing source export with synthetic local entity/record identities; the separate pure481 stage proved all51 match the actual packed population catalog projection.34 source pins and compiled PE/PDB/module identities are verified.

## Resources and integration

First runtime15.8s/group447204KiB/process263816KiB, peak2,428,928B, exit0; build0 warnings/errors. Original60s/group768MiB/process512MiB/32MiB plus disk preflight2415919104B/stop2281701376B and shared runtime.lock remained. Inputs/assets unchanged before/after; final34 sources rechecked and shared lock independently reacquired/released. No failure or limit occurred in this native target. Earlier65/59/127 evidence was not overwritten.

Combined whitelist includes the frozen481 pure/source package plus this204 UI package and a helper-install mapping. Apply integration.patch only to the two pinned production files and install the already-tested helper. No other production changes belong to this feature. The historical pure481 WorldMapEntitySearch source is frozen separately because the UI adds an enum value/branch; do not misreport that earlier pure run as compilation of the new UI branch.

The exact native project contains absolute cloud source paths and requires verified existing donor/toolchain; source-basis preserves32 original production files. It is not a portable clean-clone runner. Publication includes text logs with build paths, not binaries/assets/player saves/credentials or worlddb input. Actual compiled artifacts remain local with SHA identities. Future replay must use a separately verified matching fixture, not overwrite these attempts.
