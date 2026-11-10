# Footer refresh hidden-control fix

Old production baseline:17 observational assertions, session31335,exit0/6.27s. It reproduced both issues through retained callbacks captured from live controls: hiding the empty bag but keeping logical state open allows finally Render to reopen it without a read; opening1009 details hides the source footer but leaves parent visible, so the retained footer callback sends an extra read. This is NOT natural/physical delayed-input proof.

Single-hunk external candidate: actual view/source tree visibility checked before try; existing owner Observe/loading and request stay inside try, preserving finally Render for owner retirement and request failures. No permissions, item mutations, protocol, storage changes or all-generation callback guarantee.

Candidate24 assertions passed, session33431,exit0/5.52s,group390552KiB/process357136KiB,no guard limit,0build warnings/errors,no runtimeWARNING/ERROR. Both defects blocked; actual pointer normal footer works after returning from detail; actual connected managed Action request exception preserves finally Render; mismatched owner retires without request/revival. The exception test directly invokes Callable.Delegate Action to capture the intentional exception, not engine signal exception propagation.

24 explicit compile-source identities verified (22production+2fixture).55pins match after run, baseline24preserved files+SHA unchanged; candidate29files includingPE/PDB saved.16source/copySHA and distinct-inode postcheck successful,original_exit0. Cumulative44,548,096bytes includes both runs/evidence, unchanged64MiB90s1024group768process, original disk/sharedlock. Lock released. No reruns of896 or previous composition.

Synthetic actual client protocol admission for empty/1009 inventories; no Store/TCP/fullMain/online acceptance. New view candidate is outside formal repo. Static exact-hunk composition on previously approved View guide/refresh chain is recorded separately; no combined runtime for that newly composed file. Do not overwrite unrelated View hunks when applying.
