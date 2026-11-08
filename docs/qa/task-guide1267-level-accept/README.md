# 1267 acceptance survives a same-root upgrade after Genesis

Base: a8a8e535622b9dbf4134466b361a550dd7b0043f. Fixed dependency excludes the separately developed schema17. No schema, manifest, older profile or independent recovery policy change.

The combined store retained a level-equality check in ValidateCombinedAccept even though its own actual manual-level ledger could advance between Genesis and acceptance. That rejected an otherwise eligible player at the original publisher. Replace equality with a no-decrease check, consistent with the combined chain's later actions. Current root projection, identity, generation, source, original contact, transaction hash and source eligibility checks remain intact. The existing validation-only projection does not create a persisted replacement transaction.

The new test uses actual1207 talk/submit and70XP, actual upgrades2/3, original NPC native timed movement, Genesis, then actual upgrade4 and acceptance. It verifies stale projection/contact rejection, exact acceptance pages, one Active instance, duplicate rejection, unchanged equipment and70XP, and exact cold history recovery. No guide reward is issued.

Before: actual production source build8.03s,0warnings/errors; runtime26.58s,18checks then ordinary acceptance assertion failure. After: build4.76s,0warnings/errors; runtime26.82s,25checks pass including cold history. Each used the unchanged120s/1024MiB total/768MiB process guard; no guard fired. All86 formal DLL pins matched. Build compiles all actual Store and GenericQuestCore sources plus source binding; unchanged formal dependencies are pinned by dependencies.json.

No fullHost/Client build or UI/TCP run. No old saves migrated; no GS261–267 hook or reward authorization opened. Prior protected timeouts were not rerun. Only source, test and bounded evidence logs are committed; temporary fixture roots remain outside Git.
