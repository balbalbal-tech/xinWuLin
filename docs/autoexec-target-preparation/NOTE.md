# Complete original autoexec target preparation

This closes the first original oldSys external target, `\script\global\autoexec.lua` / `handle_event`, using New_IsolateExternalVmTargets.Prepare and the actual retained Lua function reference. It neither invokes main/handle_event nor creates NPCs, registers watches early, or binds an incomplete eight-root set.

The finite byte-path reader contains84 exact original resources. SOURCE_PINS.json records their fixed GS5988037fa7f800370581c30c23d3b12a37655a9c Git blob OIDs, lengths and SHA256; every raw file was reverified before freezing. `.gitattributes` marks these Lua resources `-text`. Source bytes, function bodies, Include and Import calls remain intact. Chinese GBK dependency paths stay raw bytes and never pass through a lossy UTF8 path decoder. ASCII case/slash normalization selects only the explicit byte catalog, with no generic filesystem traversal.

The literal graph has148 original nodes and274 edges, including function-body dependencies, and no unavailable exact originals. Sixty-four nodes use existing published globalfunctions/mission/team/tail/QHT/kuafu/offline/YP/logout/tong/equip readers;84 use this catalog. The two settings gem resources were recovered from fixed official content by reversible encoding and accepted only after exact Git OID equality. Existing KTabFile, original shared INI/refcount owner, fresh task globals and explicit no-Player construction owner are reused. No synthetic gameplay callback replaces a missing dependency.

Forty-seven counted fixed Lua4 syntax adaptations are recorded in FIXED_TRANSFORMS.json: table iteration, local vararg packs, four captured-local occurrences in activity_kill_npc_task (the captured source variables are not reassigned), and exact unknown string escape conversion. They are bound to source hash and occurrence counts, not a general source translator. Original business function execution semantics beyond this preparation remain outside the validated scope.

The actual activity_normal_head top-level construction loads the verified VnOnlineMain.ini through the published configuration cache. It then reads GetEventCount and each GetEventOpen through the actual immutable online_activites.txt owner. All168 source Open cells are zero, so every original gf_CheckEventDateEx call takes its first branch. This does not claim open-event dates, Player state or execution are implemented. No fabricated zero event count or WriteLog no-op is installed.

## Validation

Driver75379 completed naturally with exit0 and Debug0 warnings/errors: actual source-reader preflight covered all148 nodes, with READER_GAPS0. Driver5514 then completed naturally with exit0 and Debug0 warnings/errors: full original root construction and6 checks passed, including actual function capture/stable VM identity, uploaded kuafu/bitlib and tong/3v3 dependencies, refusal to bind the incomplete set, and retired-owner rejection. Root main and all handlers were uncalled.

Validation compiled this exact reader and fixture against the already built, independently verified EventConfigurationBinding dependency assembly and native library32e28b538a826e6440f300484398e2833f698d65d5f15f00d6ed3f60efeb1090. BuildProjectReferences=false avoided rebuilding the same dependencies; the reader was compiled into the fixture assembly for that isolated run. Published packaging uses the normal BusinessScripts ProjectReference and places the same reader in BusinessScripts. No Windows or full Host regression was run.

Earlier attempts are not passes:14800 stopped at an omitted published QHT resource directory in the temporary test tree;16040 stopped at the then-unbound second INI diagnostic path. Both naturally exited134. Missing resources were restored and the independently verified second-INI/event-owner capabilities were used for the successful5514 run.

## Reproduction and dependencies

Publish module-login-construction-leaves and event-configuration-binding before this batch. All other fixture readers and resource catalogs were already published. Build tests/AutoexecTarget/AutoexecTarget.csproj and run its DLL with server-business/ModernLua/data/player-events as its sole argument, using the matching fixed_module_lua and business_lua libraries. An optional second argument is a JSON array of hex byte paths for reader-only preflight. This batch modifies no shared production file and adds no native ABI.
