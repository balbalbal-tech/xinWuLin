# Task 1269: reach the landmark after a real manual level upgrade

The combined schema 16 chain previously compared the GuideVisit observation level
with the level at acceptance using strict equality. That blocks a player who
accepts task 1269 at level 6, spends already-earned experience through the ordinary
manual-level Store transaction to reach level 7, then reaches original landmark 6.
The general Guide engine permits the current world projection, and submission
already rejects level decreases rather than requiring equality.

This bounded fix is limited to the schema 16 task 1269 GuideVisit validator. It
accepts the authoritative current level when it has not decreased; the original
minimum level, character/connection/career/sect/gender/camp, map/epoch, pose,
source target/radius, exact prior root, opaque capability, receipts and shared
CAS checks remain in force. It changes no XP/reward amounts or equipment state.
Task 1267's old independent recovery helper and task 1268 are unchanged in this
increment. No schema/profile manifest, old save, GS 261–267 hook or source data is
rewritten.

## Real component regression

The new test builds all actual Store sources and GenericQuestCore, links the
actual source binding, and references 86 hash-verified unchanged formal DLLs.
It executes the existing real task 1207 reward, manual upgrades, native timed
navigation,1267/1268 full submit chains, and equipment claim/equip/unequip.
After 1269 acceptance it performs the actual manual level 6→7 transaction, reaches
the exact original landmark 6 with native movement, confirms GuideVisit and
cold-opens the Store. It checks preserved prior rewards, equipment, spend
receipts and exact committed bytes, plus existing stale pose/CAS/replay negatives.

This is not a full Host/client build, TCP session or UI acceptance test. All
builds/runs use the unchanged 120 s/1024 MiB group/768 MiB process guard in serial.
The before-fix failure log is retained; a guard stop would terminate this test
rather than justify a retry or larger limits.

## Recorded results

- Before production fix: actual source build succeeded in 8.02 s; the fresh-root
  run passed 104 checks, including the level 6→7 upgrade, then failed the 1269
  Ready assertion in 39.85 s. No guard limit was hit.
- After the single validator comparison change: actual source build succeeded
  with 0 warnings/errors in 6.27 s;121 checks passed in 40.35 s, including a new
  stale pre-upgrade world-projection negative and full cold history replay.
- Peak groupRSS was 386084 KiB for the final build and 246636 KiB for the run.
  Both are below the unchanged limits. The final task remains Ready with no
  new 650 reward, total earned 1370 and the two original task rewards preserved.

The successful run fixes the demonstrated level-progress rejection. It does not
claim that cold-opened owners can resume all live task interactions, or that the
full UI/Host path is integrated. No earlier protected timeout was repeated.
