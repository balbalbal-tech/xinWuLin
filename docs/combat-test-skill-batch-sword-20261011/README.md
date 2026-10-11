# Default-sword field test and exact GS39 normal-storage QA

The default-sword batch completed 648 game checks through the original NPC, ground and HUD controls in map105. GS78 dealt 50 to the white rabbit, GS126 missed once against the gray rabbit, and GS127 dealt 372 to the black rabbit. The original default sword 0/2/14219 stayed equipped; no equipment operation was sent. There were 9 CombatTest commands and 3 ordinary Move requests. MP 70→67 and Stamina 100→97 were observed before normal return/logout. All six live-coordinator stages passed, with natural Client/Host exit 0. Details and the stopped-save boundaries are preserved verbatim in `live/`.

These remain the project's temporary single-impact proxies. The original GS costs and special effects are not restored by these results; sword action/effect playback is unbound. The explicit finite 15 admission set describes executable QA strategies, not 15 skills newly tested. New skills 126/127 add actual observations; the baseline 78 result is retained even when a later skill misses. Miss never triggers another cast.

## Two actual Client producers

The real sword run used DLL 0b1749aa…8b9c, with 3 PE/PDB reports and 513 unique compiled handwritten sources (including the pure manifest Program). Its 9-stage producer also ran the exact current manifest pure suite: 370 checks. This package's pure source is byte-identical to that tested Program. Those 370 checks are not claimed as newly run by the later normal-storage producer.

The corrected QA source was compiled into DLL 38416979…f5f0, with 2 Client/Shared PE/PDB reports, 513 compiled handwritten sources and 8 verified runtime inputs. Its 8 bound pure Programs were not compiled. Production and resource bytes did not change. The gameplay controller is the same sword-tested source; the later QA delta corrects the GS39 witness and adds an isolated native probe.

The native probe passed 32 ordered checks using the actual production mesh factory, both original meshes (24 and66 normals), original vertices/UVs/indices, and one-bit corruption rejection. It then created the actual 1011/10025 models, bound 123 source tracks, and forced four standalone impact layers through the very same asset predicate used by the real witness. The probe's manual .06 advance belongs only to this synthetic test; it is not a measurement of live natural lifetime or a real Host Hit.

Godot 4.6.3 stores normals through octahedral uint16 pairs, including its non-compressed-attribute mesh path. The witness now compares the exact official encode/store/decode representation, with no tolerance. Positions, UVs and indices still require exact original arrays. The native readback bits of all 90 normals match the independent source model. Unknown storage policy is rejected even on the Miss branch. The evidence schema is `gs39-live-native-observations-v2`.

The first parent coordinator incorrectly expected a dotted version-display string. The actual runtime returned `4.6.3-stable (official)`. Its original overall FAIL remains retained; Client build and native 32 had already passed. An independent read-only audit checked the exact official version/header/executable and all 32 results, 90 vectors, four layers and producer identities. 127 synthetic consumer cases include version/build and altered-evidence rejection. A separately authorized admission-only run then completed on the same existing DLL, with before/after full PE/PDB and runtime verification. No compilation or native 32 test was repeated. This is not represented as one original three-stage PASS.

GS39 has not yet been tested against a real Host in this report. The corrected admission succeeded without constructing the business controller or sending a mutation. Actual39 needs its own fresh save and separately reported run. No result here certifies rendered pixels, sound, cold reconnect or original combo/rage behavior.

## Reproduction

Use the existing .NET 8 and Godot 4.6.3 mono project setup. Preserve the exact repository JSON bytes. From the repository root:

```
dotnet build tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj --configfile tests/CombatTestFeedbackNuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:NuGetAudit=false
dotnet tests/CombatTestSkillBatchManifest/bin/Debug/net8.0/CombatTestSkillBatchManifest.dll tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json docs/combat-test-all-skills-coverage-20261011/COVERAGE.json server-business/Online/CombatTestItems/Resources/catalog.json
dotnet build client/Jianxia2.Client.csproj --configfile client/NuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:NuGetAudit=false
```

Set `JIANXIA_WENSHU_NORMAL_R2_OUTPUT` to a fresh output directory, then run the normal probe with the verified Godot executable:

```
godot --headless --audio-driver Dummy --path client res://QA/WenshuNormalStorageProbe.tscn
```

Require exit 0, all 32 ordered assertions, matching stdout/result, no hard diagnostics and complete natural cleanup. The exact assertion order and source/artifact identities are in `BUILD_AND_SCOPE.json`.

For admission, use `res://QA/CombatTestSkillBatchLiveProbe.tscn`, `COMBAT_TEST_BATCH_VALIDATE_ONLY=1`, fresh `COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT`, and the four paths `COMBAT_TEST_BATCH_MANIFEST`, `COMBAT_TEST_BATCH_COVERAGE_INDEX`, `COMBAT_TEST_BATCH_COVERAGE_DATA`, `COMBAT_TEST_BATCH_ITEM_CATALOG`. They point respectively to the chosen manifest, the existing BATCH_SOURCE_INDEX.json, COVERAGE.json and item catalog shown above. The new manifest names are `sword-three.json` and `wenshu39.json` under `tests/CombatTestSkillBatchManifest/manifests/`.

Real sword reproduction additionally follows the pinned Host/data/native-library setup and original ready-port flow in `live/README.md`. Clear the admission-only switch for an actual run. Use a new save and output; do not resend any unknown submitted intent. A rebuild or new gameplay run produces new evidence and does not reproduce a historical DLL identity automatically.
