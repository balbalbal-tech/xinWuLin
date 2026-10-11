# Actual field105 default-sword batch

The original UI flow completed 648 game checks, nine CombatTest commands and three ordinary Move requests. All six coordinator stages passed. Host and Client exited0 naturally, with ECHILD at2026-10-11T13:00:39.627473Z. Total coordination time was262.47 seconds; the combined live stage took100.68 seconds within its480-second budget.

The source default sword (genre0/detail2/particular14219, 无我道人之四象法剑) stayed equipped. There was no post-grant equipment or item mutation. GS78 dealt50 to the white target; GS126 missed with0 damage against the gray target; GS127 dealt372 to the black target. Each skill used its own original HUD slot once, with current target identity/revision and an observed saved movement stop. The Miss was retained without another cast. MP70→69→68→67 and Stamina100→99→98→97 were observed before normal return restored resources. Player HP3000→3000→2999→2998 includes the two real retaliations.

The stopped-save audit confirms49 instances,44 occupied bag slots,5 worn items,20 free bag cells,990 of each potion and no potion use. Nine actual buffers and separate admission evidence stayed byte-identical. Three Client and14 Host PE/PDB reports, plus all bound input metadata, matched before and after. Stamina relies on actual Client Saved observations and pinned rules; the old combat events have no Stamina field. Readback is not cold reconnect or a full independent combat-ledger replay.

These are NEW single-impact proxy results. Original action/effect playback for these three skills is unbound; receipt watermarks advanced without replaying historical35/36 visuals. Headless results do not certify pixel appearance. This producer is different from the historical sabre and Mingjiao builds. Counts from those runs or independent audits are not added to648. GS39 remained held and was not attempted.

## Reproduce from the corresponding validated source release

Build Client with its .NET8/Godot4.6.3 mono setup, and the existing CombatTestHost harness with tests/CombatTestNuGet.Config. Configure the original data fixture, maps_s.pak and LD_LIBRARY_PATH for the verified Lua library before launching Host. Use a new isolated save/output and dynamic loopback port0. Read its actual ready.json port.

Launch res://QA/CombatTestSkillBatchLiveProbe.tscn with --headless --audio-driver Dummy --path client and tail -- --business-port PORT. Set COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT and COMBAT_TEST_LIVE_HOST_OUTPUT to fresh independent output/ready-stop directories. Set COMBAT_TEST_BATCH_MANIFEST to tests/CombatTestSkillBatchManifest/manifests/sword-three.json, COMBAT_TEST_BATCH_COVERAGE_INDEX to tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json, COMBAT_TEST_BATCH_COVERAGE_DATA to docs/combat-test-all-skills-coverage-20261011/COVERAGE.json, and COMBAT_TEST_BATCH_ITEM_CATALOG to server-business/Online/CombatTestItems/Resources/catalog.json. Use the exact published input bytes. Credentials stay in memory.

Keep the480-second total live limit including ready30, normal stop15, one actual attempt, unchanged source/runtime identity, both actual exit0, no engine hard errors, natural owned-process release and complete stopped-save audit. Do not resend an unknown submitted command. A newly compiled reproduction produces new evidence; it is not this historical DLL result.
