# Reproduction and evidence

## Files and what they establish

- `source-bindings.json`: six production and nine QA files, exact final tested bytes and five bfac preimages.
- `tested-inputs.json`: hash-only list of all 3,299 original runtime inputs (812 source/project/scene; 2,487 resources), with the single r3 QA override. No private origin paths or resource payloads.
- `validation.json`: 39 passing scopes, five producers, 4,615 assertions, two retained r2 failures and actual r3 diagnostic observations. Original raw logs/results and PE/PDB remain in the execution archive; their hashes here identify them. Hashes alone are not a substitute for those raw artifacts when independently repeating their audit.
- `r2-to-r3-qa.patch`: the only r3 change, within the held helper. Reverse it to recover the exact r2 QA source. The final twelve other new cases were not rerun on r3; coverage is explicitly two-producer.
- `tests/OrdinarySkillPendingRecovery/verify_release.py`: source/evidence consistency verifier. Pure Python; does not build or launch SDK, Host or Godot.

From repository root, run:

```sh
python3 tests/OrdinarySkillPendingRecovery/verify_release.py .
```

An optional `--runtime PATH --producer r2|r3` checks all 3,299 frozen original input hashes against a separately materialized original runtime. This is for archive verification; it does not claim the repository contains every historical test runtime input.

## Build and scene entry points

Original executions used .NET 8 and Godot Mono 4.6.3, fresh Rebuilds, no inherited bin/obj/.godot outputs, serial jobs and isolated HOME/XDG directories. A rerun produces a new producer identity; do not reuse old PDB or old PASS logs. Provide the original source assets and map/station/profile/placement/skill audio dependencies from the repository/runtime input list. A directory containing only C# is not a complete runtime.

Example after preparing an owned, complete checkout and an appropriate resource guard:

```sh
dotnet build client/Jianxia2.Client.csproj -t:Rebuild --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false
"$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 --path client res://QA/OrdinarySkillPendingRecoveryProbe.tscn
"$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 --path client res://QA/OrdinarySkillQuest283InteractionProbe.tscn
SKILL_XUANMING_CASE=held-world-first "$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 --path client res://QA/OrdinarySkillXuanmingProbe.tscn
```

Pending and 283-interaction expected positive markers: `SKILL_PENDING_RECOVERY_PASS checks=500`, `SKILL_QUEST283_INTERACTION_PASS checks=658`. The new scene takes exactly one `SKILL_XUANMING_CASE` per fresh process:

| Case | Passing assertions | Producer |
|---|---:|---|
| cast-busy | 103 | r2 |
| retire-state | 80 | r2 |
| retire-world | 87 | r2 |
| retire-ordinary | 90 | r2 |
| retire-active | 94 | r2 |
| foreign-world | 68 | r2 |
| depart | 172 | r2 |
| return | 135 | r2 |
| death | 61 | r2 |
| fatal | 40 | r2 |
| path-fatal | 40 | r2 |
| preflight-missing | 77 | r2 |
| held-world-first | 108 | r3 |
| held-actor-first | 108 | r3 |

Each successful run must exit 0 and have one `SKILL_XUANMING_PASS` marker matching both its case and the actual `PASS SKILL_XUANMING` line count. No unexpected engine error/warning. Two held r2 failures exited 1 after 77 PASS lines each; they are not successes.

`preflight-missing` requires removing only the owned runtime directory entry `client/assets/characters/npc_10052.gltf`, then restoring identical bytes. Never edit an immutable shared hardlink inode or remove the source asset. It is unsafe to run this case against the user's active checkout. The historical guard used a separate owned runtime, verified source inputs before/after every stage, and restored the link in finally. The nine native resource matrix runs use `XuanmingPresenceProbe.tscn` and the already published `tests/XuanmingPresenceValidation/verify_native_matrix.py`; all nine distinct processes and restorations must be verified together.

The other current regression scopes and counts are enumerated in `validation.json`: feedback 141, ordinary UI 18, life compact/native 41/69, skill envelope/visual 67/467, quest gates/UI 565/20, travel gates 67, audio component/native 40/84, facing 142. Portable suites are `tests/FactionTravelClient` (118), `tests/Quest283Client` (239), and `tests/XuanmingPresenceClient` (34), each from its own fresh build. Published existing scene entry points are unchanged.

Keep 3 GiB sampled owned-session RSS and 1 GiB minimum free disk limits, preserve every failing run, and terminate all owned descendants before releasing a shared SDK slot. These operational requirements are not runtime performance guarantees. New SDK execution requires its own current execution authorization; this document does not grant a slot.
