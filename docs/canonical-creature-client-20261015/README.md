# Canonical Creature client: bounded opt-in profile

## Result and scope

Four production files connect the existing ordinary registry/receiver/actor adapter to the actual Mobile facade and Business scene. Profile `new-mobile-ordinary-creature-v1` admits one known Creature (GUID Uid 24849, TypeId 10), separately from the Hero. Default/bootstrap profiles are unchanged. This requires the paired canonical server production changes identified in COMBINED_INPUTS.json.

The profile accepts the known prototype 1116/model 4075, fixed direction (-1,0,0), equipment tuple 0/3035, no master/attachment, lifetime -1 from initial creation, and received uint age. Fixed display heading and weapon do not implement dynamic rotation/equipment. Unknown fields are not relabeled as recovered defaults. Server state/default differences belong to the explicit NEW controlled policy.

44 creates the sole entity scope; the actual geometry callback attaches that exact scope before original empty45. 42 and the existing Hero82 must precede Creature82. Repeated82 keeps creation identity; 83 removes it. 43 retains the old map/scope and admits removal; 44, local leave/logout, EOF and connection retirement discard scope and pending actors. Existing adapter identity checks protect old async completion/finally. Loading/AwaitingEnter83 is validated then no-op on the empty scope. Local tokens do not distinguish delayed same-connection wire83/42/45.

## Normal visible use

Use a built Godot .NET 4.6.3 client with the existing verified assets/imported resources, native dependencies, and paired server. This is a direct program/scene entry; this package does not add a one-click BAT/PowerShell launcher or claim existing script allowlists support this profile.

The server also requires the existing `business_lua` native bridge before it can reach the listener; the .NET build does not copy this library automatically. There is no native-library CLI argument or `JIANXIA2` native-path environment setting in this entry.

- Linux: the production CLI smoke was verified with `LD_LIBRARY_PATH=/tmp/jianxia-runtime-dependencies-20261014/native-build`, containing the verified `libbusiness_lua.so`. For your installation, set the corresponding verified native directory in the same shell before the server command, preserving any existing search path:

```sh
export LD_LIBRARY_PATH="<verified-native-directory>${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
```

- Windows: use x64 PowerShell, .NET 8 and Python, plus the matching existing x64 `business_lua.dll` and its dependencies. Following the existing launcher preparation, first run the repository ABI/version probe (which checks x64 PE, required exports, Lua 5.5.1 and bridge API versions):

```text
python <repo>/tools/modern_lua_business/probe_native.py --library <verified-native-directory>/business_lua.dll
```

Require probe success. Place that verified DLL beside the exact `Jianxia2.BusinessHost.dll` you will launch, in the selected Debug or Release output directory; if a different DLL is already there, review it rather than overwriting it blindly. Add the verified native/dependency directory to this process's `PATH` before launching the server. This Windows preparation follows the existing scripts and has not been Windows-tested for this new profile. The old bootstrap/repeated launcher profile settings do not select this profile; use the direct server command below after native preparation.

Start the normal server executable (replace placeholders with absolute paths):

```text
dotnet <repo>/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll --mobile-bootstrap-profile new-mobile-ordinary-creature-v1 --mobile-bootstrap-projection <repo>/docs/mobile-bootstrap-godot/godot-static-projection.json --business-data <repo>/server-business/ModernLua/data/npc-learning --maps <verified>/maps_s.pak --data-dir <absolute-new-ordinary-save> --adventure-navigation <repo>/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz --port 9001
```

Use a new separate save directory. The server creates/checks its exact profile marker; unrelated/old-profile saves and extra gameplay/import flags are rejected. Then launch the visible Business scene:

```text
<Godot-mono-4.6.3> --path <repo>/client res://Business/Business.tscn -- --business-world-profile mobile-decompressed-bootstrap-v1 --mobile-ordinary-creature-v1 --business-port 9001
```

Register/login, create the offered male1011 character, select it and enter. Geometry readiness sends45 automatically and the real server supplies Hero/Creature82. The visible NPC has its actual mesh, name and position. Hero movement and combat are disabled; no NPC HP bar is implemented. Creature state is process-owned and resets on server restart. The local stdin health/retire controller used by QA is a separate test executable, not a production network command or a required normal-user entry.

## Validation

- Synthetic TCP console: 45 checks per Debug/Release; existing map-transition regression 82 per Debug/Release. Explicit invalid admission and retirement boundaries are included.
- Synthetic TCP + actual Godot: 14 checks, including pending-load refresh, same-instance44 retirement, 83/same-GUID recreation and EOF. This probe injects its fixture facade and is not authentication evidence.
- Actual Host + actual Godot: 10 checks using real UI method calls for registration, character creation and selection; no authentication/selection state injection. Geometry45, Hero82, ordinary82, same scope, actual mesh/name/ground-projected position are verified. A local test-only server transaction changes HP100/100 to0/120; actual leave/reselect discovery carries dead state into the Actor and age5959→8565 ms. Actual Ready/known retirement sends83 and removes the Actor. This is component verification, not a pixel screenshot or manual mouse-click test.
- Seven affected manual-Compile projects build Debug with zero warnings/errors. Six only add three existing ordinary source links; MobileEntityLifecycle also requires the existing HP protocol project and state source. Official preimage comparison proves those links were absent; an old-baseline build was not performed.
- Godot Debug and ExportRelease build with zero warnings/errors. Real Host/engine both exit0; engine ERROR/WARNING count is zero. Verified1872 imported resources are reused.
- Final physical binding:62 distinct PE/PDB pairs,287 duplicate copies,1226 physical documents;2942 Godot-generated virtual document checksums are recorded but are not independent physical source verification. Actual Compile manifests are compacted to672 unique inputs.
- No compiled client mutation campaign was run in this batch. Server timer/mutation tests are separate evidence; synthetic timer behavior is not substituted for them.

Four earlier failed attempts are retained in DIAGNOSTICS.json; none count as PASS. The first four final manual builds predate the isolated EntityLifecycle project-reference repair and remain valid because their inputs were unchanged. First-round synthetic results and final real-Host results are distinct runs with the same frozen production v3 sources.

## Evidence boundaries

The official project inventory covers all445 tests projects plus selected complete non-assets trees (753 project bodies total). The assets subtree recursive listing was truncated and is not a claim of full repository project coverage. Ten Networking glob projects automatically include the ordinary files. Five historical docs/preimage projects remain untouched.

SOURCE_PINS, COMPILE_INPUTS, FINAL_AUDIT, PDB_DOCUMENTS, EXECUTION_LOGS, TEST_RESULTS and COMBINED_INPUTS bind the bounded result. Original source studies and the server policy describe recovered contracts separately from NEW compatibility choices. No original GS binary was executed.
