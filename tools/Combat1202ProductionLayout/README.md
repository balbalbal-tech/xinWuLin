# Sparse production-layout compilation check

PASS: immutable component files copied according to their manifest target paths, with every byte count and SHA256 checked before copying and all 113 files rechecked after compilation. Full Quest1201 component (70 files) comes from the root 347-file publication manifest, not from development fallback paths. Core, aggregate and health components contribute 20, 20 and 3 files respectively.

`stage.json` records exact input manifest hashes, per-file hashes and Host project pre/post hashes. `resolved-project-graph.json` is actual `dotnet msbuild -getItem:ProjectReference` evaluation for all six transitive production projects. Every dependency resolves inside `layout/`; no path override properties were supplied. Frozen fallback expressions remain in original project text but were not selected. SDK/framework files are external toolchain, not project dependencies. NuGet sources are cleared.

`WorldCombatCore.build.log`, `CombatQuestAggregate.build.log`, and `CombatHealthReplication.build.log` each report zero warnings and zero errors. `result.json` summarizes these checks. Linux dotnet SDK is the existing pinned recovery SDK selected by `cumulative-compile-20261025/env.sh`.

The separate `overlay/server-business/Online/Jianxia2.BusinessHost.csproj` and `host-project.patch` append only two ProjectReferences to the actual frozen root Host project: WorldCombatQuestAggregate/store/CombatQuestAggregate.csproj and CombatHealthReplication/CombatHealthReplication.csproj. Original 23 references and all other bytes are preserved; final count is 25. Root must independently validate/apply this overlay. Full production Host compilation, native Windows and engine acceptance are NOT_RUN here. No Git,9007 or frozen source edits.

Reproduce staging: `python combat1202-production-layout-check-20261026/stage.py`. Source the SDK environment, build each of the three layout projects with this directory's NuGet.Config, then run `python combat1202-production-layout-check-20261026/check_graph.py`. Build logs must be saved under the names above.
