# Ordinary StarterStory per-phase reserve validation

## Bounded correction

Parent: `b761e6f320a68d0e44b9b3f3cc6c5291931d9bec`. The only production change is `server-business/Online/StarterStory/StarterStoryService.cs`.

Ordinary Accept now reads the compiled `AcceptReserve`; Finish reads `FinishReserve`. Previously the parser retained the two declarations but both ordinary admissions used fixed 3 cells / 50 weight. With the unchanged maximum weight 1000, a valid NEW configuration `3;1001` was wrongly allowed. Original defaults remain 3/50, equality passes, and a reserve is only a predicate: no cells, weight or items are deducted.

A separate NEW safety preflight walks the selected phase's ordered SourceItem actions before staging any effects. Each current ordinary SourceItem adapter grants one fixed weapon, one cell, weight 35 and one instance ID. It does not implement arbitrary configured item semantics. The same per-grant defensive check runs before mutation. Preserve these two checks together if the adapter changes. Existing b761 admission error ordering is retained; this is not a claim that all ordering matches original GS Lua.

No change to current TaskFlow/schema4, ordinary mobile0 overlay rejection, Quest283/293, shared3/50 constants, or the implementation of city/training/town/novice bounded fixed handlers. This ordinary profile is separate from the current source-map display profile. This fix does not explain map movement/display defects or make the whole task system configuration-driven.

## Actual validation

On the pure baseline closure, actual Catalog + ordinary Service + Store reproduced both acceptance and completion `3;1001` defects: 6 checks, status `BASELINE_REPRODUCED_IGNORED_RESERVE_NOT_FIXED`. This is known-bug reproduction, not a fixed-pass claim.

On the full one-file candidate Host rebuild, the same actual APIs passed 378 checks, status `PASS_ORDINARY_STARTER_RESERVE_ACTUAL_SERVICE_NOT_TCP_OR_GUI`. Host build completed with 0 warnings and 0 errors. Both closures independently passed 70-assembly PE/PDB identity and 1165/1165/1165 source/compiler/PDB-document coverage. The fixture itself passed 3-source PE/PDB checks; loaded Host paths, hashes and MVIDs matched the corresponding real runtime. Each phase exited 0 without owned process residue, and all 5307 frozen input pins and four protected inventories stayed unchanged. Actual runtime/source freeze SHA256: `046c79c3e7f26d2d393b90ee5fd9a5aa799b651e402d36bc24d7e866a6e60a6d`. The loaded receipt contains 36 total entries: 11 production assemblies, 1 fixture and 24 framework assemblies. It did not force-load all 70 production assemblies.

Coverage: separate phase parsing and malformed values; default/exact/one-below reserve boundaries; no-reserve/no-item cases; safe 0-reserve full-bag denial; one/multiple grants; cells/weight/last and exhausted IDs; unchanged entire live/durable state on denial; full ordered effects with Cash 50/Exp 10; existing condition/cash error priority; pre-handoff save/owner gate changes; actual Store BeforeReplace IOException with temporary-file cleanup and exactly-once retry; stale/fresh revision repeats and durable reopen without new writes or grants.

A first runner attempt stopped before any SDK call because its inventory guard confused the 1416 managed-input closure with the original recovery's four additional documentation/native inputs. All content hashes were unchanged. That failed result was preserved, then the guard was corrected with four exact, separately pinned paths and full positive/negative preflight checks. It was not a product-test pass.

Not tested: TCP requestId cache or login/owner concurrency, GUI, schema4 integration, Quest283/293 execution, original GS Lua execution, actual OS crash or real disk-full behavior. Injected synchronous gates and BeforeReplace IOException do not establish those properties.

The portable published project was separately rebuilt against the same candidate Host, without rebuilding Host: 0 warnings, 0 errors, 3.51 seconds for fixture build, then another 378 checks passed. The unchanged 70-assembly/1165-source Host identity was re-audited, the new fixture had all 3 source identities verified, and the loaded receipt again contained 11 production + 1 fixture + 24 framework assemblies. All four validation phases exited 0 without owned process residue. The combined 7010 input-pin checks and exact inventories matched before/after. This packaging run has status `PASS_PORTABLE_PROJECT_378_SAME_ACTUAL_HOST_NOT_REBUILT`; it is distinct from the original baseline known-bug reproduction and full candidate Host rebuild.

## Reproduce using the actual Host, never a copied policy

`tests/OrdinaryStarterReserve.Tests` contains the byte-identical executed Fixture, Program and RuntimeProvenance sources. The portable project references a complete already-built Host runtime and does not build or replace it. Its package-path adaptation was validated by the separate portable-project run above. The original full-Host 378-check run and portable-project 378-check run remain separate evidence; neither is a TCP or GUI test.

Use a fresh byte-preserving checkout with `core.autocrlf=false` set before checkout. Do not re-encode or normalize the Service source. Setting this option after checkout does not restore already converted bytes; use a new checkout if needed. This is a reproduction-input identity requirement, not a change to production logic or repository attributes. Verify the exact Service bytes before selecting a mode:

    sha256sum server-business/Online/StarterStory/StarterStoryService.cs

Expected SHA256: baseline `b7e8840d5bc19b0dcc448d528bc78edfe9be9b73502e859f94d7d941bb0fe8db`; candidate `c82f94184887e56b9b41fbe7d80167a1a0bd970683538f1626f9c361b6a5657b`. The fixture rejects any other source hash.

Use a fresh private test environment. First independently bind the intended Host source to all of its actual binaries/PDBs. `HostRuntimeRoot` is the full 70-DLL output directory with matching resources; `SourceRoot` is its matching source tree. The source-file hash check alone is not binary identity proof. Use the original baseline build with mode `baseline`, or the patched build with mode `candidate`. Do not point either mode at existing saves, Auth data or production storage. OutputRoot must not exist.

Build with the .NET8 SDK and empty NuGet sources:

    dotnet build tests/OrdinaryStarterReserve.Tests/OrdinaryStarterReserve.Tests.csproj -c Debug --configfile tests/OrdinaryStarterReserve.Tests/NuGet.Config --disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false -p:NuGetAudit=false -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false -p:HostRuntimeRoot=/absolute/reviewed/Host/runtime

After building, create a NEW private execution directory. Copy all 312 files from the reviewed Host runtime, preserving relative resource paths, then overlay the fixture output only where existing files are byte-identical. Copy the reviewed native bridge there. Never point this at existing game data. References alone do not copy the 169 resources or native bridge.

Before execution, create a NEW provenance-config JSON outside the private execution directory with:

- `runtimeRoot`: absolute private execution directory (where the copied Host and fixture DLLs will actually load).
- `frameworkRoot`: absolute SDK `shared` directory.
- `assemblies`: `{ "name": "AssemblyName", "sha256": "..." }` for each of the 70 reviewed production DLLs plus `Jianxia2.BusinessHost.Tests`. The expected production hashes must come from the independently reviewed closure, not a different build.

Provide `RESERVE_PROVENANCE_CONFIG` as that JSON path and `RESERVE_PROVENANCE_RECEIPT` as a nonexistent receipt file. Supply the independently verified `libbusiness_lua.so` through the private runtime or `LD_LIBRARY_PATH`; no native binary is included in this source package. Execute:

    dotnet /absolute/private/execution/Jianxia2.BusinessHost.Tests.dll /absolute/matching/SourceRoot /absolute/new/OutputRoot candidate

Require exit 0, successful loaded-provenance receipt, expected result status and all checks, plus unchanged before/after input hashes. A process exit alone is insufficient. Fixture accounts are synthetic unusable test material generated only in the new private output; no authentication endpoint is exercised.

## Original GS authority and identities

Authority: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, not the truncated client worlddb table. The bundled ten original files were checked by byte count, SHA256 and Git blob ID without executing the Lua.

- [main columns 10/11](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/gtask/gtask_main.txt#L216-L218)
- [column mapping](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/task/global_task/gtask_data.lua#L54-L55)
- [reserve checks](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/task/global_task/gtask_head.lua#L434-L443)
- [room/weight predicate](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/lib/globalfunctions.lua#L300-L309)

SHA256 identities:

- Baseline Service: `b7e8840d5bc19b0dcc448d528bc78edfe9be9b73502e859f94d7d941bb0fe8db`
- Candidate Service: `c82f94184887e56b9b41fbe7d80167a1a0bd970683538f1626f9c361b6a5657b`
- Baseline Host DLL/PDB: `f5ea57d79c431404f0e18e19d04b00f5abb55fad7be959909d2852bb788b82c7` / `87ff321caa9a21adbf15838479f25fb1563b5c2a1ea11a4ac31da6d41af2b6d7`
- Candidate Host DLL/PDB: `366f40b165acbfde2356e3d8f951a046fd68c63ec0811f4d7dcaa358f5fead3f` / `caf6f3883e93212c203da36f677b0b384903fdb4a5d078c215fad2ec98eb1b30`
- Fixture.cs: `41c2da5b28af0fd06179071497f19fce1fda951e7beeb4fafe21879d98f19d81`
- Program.cs: `33000f8f3e47b11e48ac6b2dd53dbb564bd32b5ed68eef1dcab264d3b382fc82`
- RuntimeProvenance.cs: `affb37b0e9e54082c480ef7fc97719499c41e899c2f2b205a2b66641c955bbcf`

This change ships source/tests/docs only. No DLL, native library, original table copy, raw log, fixture save or authentication material belongs in the publication.

Portable validation identities:

- Portable project: `6a164a6eb40dab52a867bab7a1a44ce387e447937ab6dce385ae6848e94f1055`
- Portable input freeze: `464e334ca1fc330f5c0f947f695301a88507d55052e0333d5c1439cae47394e2`
- Portable result: `49a9c9baf71470f3b6e32ea79b5e7be6b82ab15277981544a3051c7d93d560cd`
- Portable fixture PE/PDB audit: `ec69598a8cd9f52d0bccf6b612f77aace1d4efe407f51fdcfebf48728135ca90`
- Portable loaded-provenance receipt: `e510d7f437169dd5f73cab8f5816f8da2b58e19b18386d5d20b80abcc12da49d`
