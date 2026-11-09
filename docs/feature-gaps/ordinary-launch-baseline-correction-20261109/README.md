# Ordinary launch documentation correction

This correction is pinned to already-published main `b40e2c87871573553ad2340f415fc12a3b67d7a2`, not an unmerged development candidate. It changes documentation only. The historical 1206 evidence remains available and its results are not promoted into a new full regression.

## Verified chain

- `client.bat:18` and `server.bat:18` both invoke `scripts/Start-ConfiguredWorld.ps1` with All31Combat, All31SourceMotion, ManualLevel and CharacterDirectory.
- That script's line 325 selects `runtime/characters-ordinary-instance-damage-fresh-v3` as the CharacterDirectory default parent. Lines 386 and 479 use the child namespace `ordinary-training-damage-careers-v3-guides1206-1209`; line 386 describes schema14 NEW careers 1/2/3 with fixed model1011, not restored original career attributes/skills.
- `server-business/Online/New_ConfiguredWorldEntry.cs:12–23` prepares that same child under the supplied parent, preserving old directories. Lines 112 and 119 select the ordinary six-task binding and training namespace. `DefaultGenericQuest/NewDefaultGenericQuestStartup.cs:22–25` loads `ordinary-guide1206-1209-source-deployment.v2.json`.
- The published deployment contains exactly quests 1204 through 1209. Its presence alone is not six successful gameplay tests. The separate published `docs/qa/ordinary-guide1209-six-task/README.md` and `evidence/final-complete-state.json` record the career3 chain 1207/1208/1209 with three canonical rewards 70/200/650. They explicitly preserve the failed K0 observation and limited recovery and do not claim new-domain complete career2 regression, all tasks, Windows or GPU acceptance.

## Corrected claims

Root README and the FEATURE-GAPS introduction still described only careers1/2 and the older named-1206 save. README additionally called 1207/1208 pure-test-only. Those were stale descriptions, not failures of the new code. The corrected text distinguishes default **parent**, actual child namespace, explicit SaveDirectory behavior, old evidence and later career3 evidence. Original career semantics and full models/skills remain unproven; the current domain is explicitly NEW.

No directories, tokens or saves were accessed or changed for this audit. No startup script, game code or original resource was modified. `verify.py` reads exact Git blobs from b40e2c878, checks the cited launch/data/evidence facts, and records their hashes. This is static source/document validation, not a rerun of historical tests or a Windows/BAT launch.
