# Latest client-consumer fixes: independent final-combination verification

**PASS** — actual 1113-source Godot client build, NuGet audit enabled, **0 warnings / 0 errors**. No compiler/API stubs, product-project edits, Shared rebuild, engine/UI/game-network/Host/Lua/GS/save/deploy, or Git operation.

## Exact scope

The existing isolated project `npc-configured-click-reach-20261026/client-build/Client.csproj` and its `.godot/mono/temp` outputs were reused. The original project was saved first as `Client.before.csproj.txt`; the final project is `Client.final.csproj.txt`. `project.diff` contains exactly three existing `Compile Include` substitutions and one added helper `Compile`:

1. `Business/BusinessMain.CombatTestClickAttack.cs` → the ready independent book selector from `verify-combat-reply-route-20261026`.
2. `Networking/MobileBootstrap/MobileBootstrapClient.Starter261.cs` → the menu lifetime/submit second-tick integration from `task-mobile-menu-lifetime-20261026`.
3. `Business/CombatTestItemIconCatalog.cs` → the **revised three-alias** source from `repair-equipment-presentation-revised-20261026`.
4. New `Networking/MobileBootstrap/MobileStarter261SessionLifetime.cs` → the pure lifetime helper from the menu packet.

All 1112 previous source inputs were verified against the prior final inventory before preparation (no exemption was needed). All 1112 original source files and all four new candidate files were verified unchanged afterward. The resulting project retains 1109 previous inputs and has 1113 explicit inputs. Published QA probe inputs and the prior NPC reach implementation remain as pinned by the inventory.

The seven embedded resources, three explicit reference DLLs, project properties and verification-only `InternalsVisibleTo("Jianxia2.BusinessHost.Tests")` are unchanged. The friend-bearing DLL is **not a distribution artifact**.

## Build and identity proof

Exact invocation: `build-client.sh`; exact output: `client-build.log`; exit code: `client-build.exit`. It uses `cumulative-compile-20261025/env.sh`, existing NuGet cache/data paths and `-p:NuGetAudit=true`. No `WarningsNotAsErrors`, `NoWarn`, failed-source ignore, or other warning demotion/suppression was added. The restore graph independently records audit enabled (`direct` mode), warnings-as-errors and no project references in `restore-audit-evidence.json`.

- Client DLL SHA256: `06a7599002de5a30cf439d9a4ac506a0e2f7a67d737eee507cfb9387a2d056f7`
- Client PDB SHA256: `f2d6344cb87b022ad7f229ac494249ece2b0d433c967d13a2c66b65799f5d4af`
- Reference DLL SHA256: `675eddfeb8c547da0c777e1206c2c646de2901ab2bada80089d3fdbce53f6df8`
- Actual root Host SHA256: `4454662de4971a03082bbce6bf3b9c0df6a953aaa569daad6521680ff9402150`
- Actual root Shared SHA256: `a20377f24af6425b9001384339c4531e4fc1aafe223ff06c84d89d88b9ac6ae8`

Before/after DLL/PDB/reference hashes are in `artifact-hashes.before.json` and `artifact-hashes.after.json`; explicit reference/resource hashes are in their paired JSON files. Client runtime copies match the three actual reference inputs. Host/Shared and observed server assemblies did not change. `ReadOnlyBladeAudit20261026` and every non-client server DLL are absent from the client assembly references and output; no server folder/DLL tree was copied. The build itself updated ordinary referenced output copies in its existing output directory.

The read-only BCL metadata auditor verifies the DLL CodeView/PDB identity, all physical document hashes, inclusion of every explicit source, no self-assembly reference, and preservation of the friend metadata. It does not load or run the client assembly:

- **1116 physical documents**: 1113 explicit sources + 3 compiler-generated files, all matched to on-disk bytes.
- **2105 virtual Godot-generated documents**: separately listed with their PDB-declared hash and algorithm. They are not physical files and their bytes were **not independently rehashed**.
- **0 mismatches**; assembly reference names match the previous full-client build.

See `pdb-physical-documents.json`, `pdb-virtual-generated-documents.json`, `client-pdb-summary.json`, auditor sources and auditor build/run logs.

## Boundaries and preserved history

This run establishes full compilation and source/binary integrity, not engine/UI behavior. Previously proven component tests (26 selector checks, 50 lifetime checks, 148 revised equipment assertions) were **not rerun**; their frozen files/manifests were checked unchanged. The original two-alias equipment packet remains untouched and is not a build input. The third texture is **repository-metadata-only**: PNG bytes/dimensions were not locally measured and there is no render claim.

The first preparation guard failed before writing the verification project because serialized XML element comparison included insignificant tail whitespace. It was corrected to a structural comparison; `prepare.initial.py.txt` and `prepare.initial.log` preserve the initial attempt. No compilation failed. Initial successful metadata-auditor logs were also retained when the extra DLL/PDB identity check was added.

`manifest.json` seals the evidence files without including tool build caches or binary copies. The final combination is independent of all frozen source packets. No product change or publication was performed by this verification lane.

## Reproduction

`reproduce.sh <fresh-output-directory>` requires the final isolated project still to match its snapshot, checks pinned source/reference/resource bytes, rebuilds using the same commands and writes new logs/PDB evidence only to a fresh output directory. It reuses the existing verification project output/cache paths, not a duplicate client/source tree. `prepare.py` is the recorded one-time linking step, **not** a general rerunnable preparer; it deliberately refuses to replace a non-original project.
