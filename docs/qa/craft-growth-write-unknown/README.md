# Growth and crafting: uncertain write handoff

The two production changes make an I/O or access failure after handing a private proposal to the commit callback fault the service, even when its publication callback has not run. A zero publication count cannot prove that durable replacement did not occur.

The ordinary host already observes both services through its unpublished-state recovery checks and the store write-entry delegate. The existing fault signal therefore prevents continued writes from an uncertain in-memory root until recovery. Successful commits, pre-handoff failures, request identities, receipts, rewards, and crafting rules are unchanged. The inaccurate growth comment claiming production I/O failures can only precede replacement is removed.

## Verification

Independent source review confirmed both handoff flags precede commit and both fault properties reach the configured host recovery and store write-entry checks. The combined Online type compilation completed successfully on 2026-11-15 at 12:46:52.575126 UTC (33.277350 seconds), with zero compiler errors or warnings and two existing CS9236 informational diagnostics. All 1,245 pinned inputs remained unchanged and no compiler processes remained. The output assembly was not executed.

Input manifest SHA-256: `0fff2d5aac6243d17c750c0c078a324b9040d78802b3330d9139b3c1cb71b31e`. Output SHA-256: `b82c66c9b5807c88a3f14883bfbfd565619c6087e0a046fadd35fde09d026d8b`. This build retains the existing BasicWeapon implementation and does not include the separate first-lesson candidate.

No real store, application, network session, or filesystem-failure injection was executed. Standalone stores lacking the host recovery delegate are outside this conclusion.
