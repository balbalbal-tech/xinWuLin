# Startup-only source-backed MP costs

## What changes without recompiling

The current catalog46 root execution set loads config/runtime-skill-costs.json once at process startup. The same final Shared, Host and Client DLLs can use a different manifest and corresponding cost-source files after a full restart into a separate new save. There is no generated C# cost table for these nine current roots and no catalog increment for a cost-data revision. No hot reload, historical-save migration or old-client compatibility is promised.

The active set is GS24/25/27/28/31/107/110/2359/2360. Existing full execution templates, including weapon, timing, cooldown, target and followup limits, remain compiled and exact. A manifest cannot add a tenth execution family, select arbitrary code or change a damage/child-skill rule. Bawang107 and Liuhe110 remain primary-only; their unverified children236/239 are not enabled.

## Source and deployment contract

Server configuration consists of:

- config/runtime-skill-costs.json, bounded to 64 KiB with exact properties and nine unique known roots.
- config/runtime-skill-sources/native/skills.txt, the full original GS server table, not a client extract.
- config/runtime-skill-sources/native/skillfunctions.lua and each selected Lua under its manifest path.

The full table is bound to GS commit5988037fa7f800370581c30c23d3b12a37655a9c, blob965d2b04a914b5aa486dfa7ddb920beb4487b56d and exact byte SHA256. Each allowed row is additionally bound to its exact table line and line SHA, original LvlSetScript path, original script blob/SHA and byte count. Original script/tree evidence was established in262; compiled execution-template metadata preserves those original pins. The Host rechecks all bytes and uses the existing bounded L1 cost reader at startup before opening BusinessStore. The Lua VM has bounded memory/instructions and no gameplay/IO API, and only its pinned helper include is accepted.

The manifest sourceProfile is either original-gs or NEW-test-variant. Original claims must match all original pins and costs. An isolated NEW-test-variant may change only its cost-source snapshot and explicit cost/pin data; the original table/helper and original provenance stay bound, while old damage sources are not replaced. Startup rejects cost values that do not equal the reader's actual result. Every source mismatch, missing file, unsupported cost mechanism and malformed config fails explicitly. There is no compiled default-cost fallback.

A deployed client reads only the bounded manifest. It never reads or executes Lua. For the Godot project, client/config/runtime-skill-costs.json is an external project data file; the build copies the selected root manifest there. Exported clients require that same config/runtime-skill-costs.json beside their executable/PCK. tools/package_runtime_skill_configuration.py copies the explicitly selected manifest to that destination without rebuilding DLLs. The entry point initializes the exact external path before networking/presentation creation; missing/invalid configuration emits SKILL_COST_CONFIGURATION_FAILED and refuses startup. The JSON is deliberately not a hidden assembly fallback.

Host uses AppContext.BaseDirectory/config/runtime-skill-costs.json. The Godot editor executable resolves res://config/runtime-skill-costs.json to a real project file. An exported executable instead resolves config/runtime-skill-costs.json relative to OS.GetExecutablePath(), because GlobalizePath(res://) is not a supported exported-file path ([official Godot4.6 documentation](https://docs.godotengine.org/en/4.6/classes/class_projectsettings.html#class-projectsettings-method-globalize-path)). Both paths are selected before networking creation. InitializeFromFile can repeat only the same content; a different second identity is rejected. Read data is immutable thereafter.

## Authentication, definitions and current saves

SkillCostConfigurationSha256 in AuthRequest/ResumeRequest/AuthResult is an exact manifest content identity, not a client-supplied cost. Host rejects a different identity before account registration. Client checks it in pure preflight, commits it once with all other authentication decisions, retains it through map changes and clears it on logout/disconnect/auth failure. Retired tails also bind the held configuration identity.

The generic definition wrapper binds the entire code-owned original template, manifest hash, source-script hash, source-table line hash and cost. Its complete definition ID contains the manifest hash. Matching checks all definition fields and the full digest, not a suffix-stripped or source-ID-only shape. Runtime debit instances are sealed, read from the same startup snapshot, and checked by reference identity; network clients cannot construct them. Current world hashes include the content identity, so another manifest cannot reinterpret an existing world or receipt. This deliberate fresh-world requirement replaces compatibility/migration work.

## Coverage honestly separated

- Nine roots are in this startup cost configuration:2359,2360,24,27,25,28,31,107,110.
- Eight more have local original Lua and verified L1 MP extraction but are not yet connected to this runtime configuration:51,2458,116,722,2374,2336,2337,2367. Their existing behavior is not advertised as converted.
- At this lane's copied baseline six lacked local original script bytes:35,36,38,39,41,46. A separate source-recovery lane subsequently recovered all six with Git blob/length matches. They are not added to these nine execution consumers:46 has an MP cost source (L1=8);35/36/38/39/41 have empty Lua cost attributes and original table gas defaults1/1/2/2/2. Do not interpret no Lua MP result as zero cost or unsupported skill. This candidate does not claim that byte recovery connects their gameplay. See the separate recovered-skill-sources lane for its final source audit. No failed GBK blob call was repeated in this lane.
- Three verified scripts are outside the ordinary MP extractor's mechanism:42,1056,2376. This means gas/Qi requires separate handling, not that original GS does not support them.

## Verified candidate, 2026-10-22

- Shared and Host full builds: 0 warnings, 0 errors. Final Client build after failed-startup physics fix: 0 warnings, 0 errors, captured exit0.
- Actual final Client DLL contract:122 assertions. Original and NEW same-DLL real TCP:181 assertions each, all nine roots have real positive damage. Both keep catalog46/world56.71 DLL/EXE files are byte-identical between deployments.
- Original final MP:100→59. NEW final MP:100→48. Only GS1074→9, GS1105→7 and GS242→6 costs change; the other six stay unchanged.
- Each root: actual187, exact188/193/194/195/176/197 phases, full-identity2961 witnesses, exact sealed debit, completed cold login and its own saved pre-impact cold cancellation. GS28/31 preserve both original followup impacts.
- Replay means the production StageAccept handles the exact durable operation/receipt without modifying the cloned persisted state. Separately, live CAS rejects a second debit. This does not claim that duplicating an arbitrary raw187 packet is an idempotent operation.
- Store/runtime transaction tests:38 assertions for original and38 for NEW, including insufficient MP, forged source/cost/digest, write-fault atomicity, durable-before-live order, repeated operation and CAS rejection. Cross-configuration cold read:2 assertions, explicit mobile_tumo_profile_incompatible with no migration or write.
- Official Godot4.6.3 Mono runs the real Business.tscn for60 fixed frames in isolated projects. Original and NEW each load the intended external identity as the first explicit bootstrap with0 errors. Missing external file produces only the intended SKILL_COST_CONFIGURATION_FAILED diagnostic, no MOBILE_UI_FAILED or physics NullReferenceException. An AppContext/bin default file is present in all three projects, proving the explicit missing project config does not silently fall back to it.

No visual GUI playtest or exported executable run is implied. The external-file packaging utility and exact file SHA were checked, but no export template/PCK/standalone exported runtime was exercised. Fresh independent RNG seeds naturally yield different damage rolls; unchanged damage means identical compiled damage code, original damage sources and non-cost templates, not numerically identical independent rolls.

The machine-readable result, nine-row matrix, binary ledger, build logs and TCP/Godot logs are in the lane evidence. The three initial failed MSBuild node-handshake attempts and earlier environment/font/physics failures remain present; only logs explicitly named verified and the successful final build are final proof. Final production source remains based on the pre-entry-delta262 snapshot; merge its hooks with the later root CLI/equipment startup delta rather than replacing the entire shared startup file.
