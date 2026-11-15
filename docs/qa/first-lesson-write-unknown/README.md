# First ordinary lesson: uncertain write handoff

The first skill-35 learning transaction uses CommitStarterStory. An I/O or access failure after handing over its private proposal cannot establish whether durable replacement occurred, even if publication has not run. This change sets the existing ordinary-combat fault signal when either handoff occurred or publication began. It does not change successful learning, eligibility, request identities, receipts, or rewards.

Source review confirmed the configured host observes that fault in its sticky unpublished-state recovery checks and its store write-entry delegate. Subsequent writes from an uncertain live root are therefore blocked within this host configuration.

## Verification

Independent source review and Online type compilation completed. The compiler ran on 2026-11-15 at 12:51:23.657018 UTC for 33.734646 seconds, returning zero errors or warnings and two existing CS9236 informational diagnostics. All 1,245 pinned inputs remained unchanged; stderr and remaining process groups were empty.

Input manifest SHA-256: `4169cb3f19f73fc2d4baff8fa72fc6853507f844c12291fe2fc13cbe31f58195`. Output assembly SHA-256: `526556ccc54d785c89bcf77d1a8f4cab52fac9e60379919dfb8f87da0b9bc412`.

The compilation retains the published Storage and StarterStory handoff fixes. It excludes the separate, unpublished Growth/Crafting and BasicWeapon candidates, retaining their prior implementations.

The output assembly was not executed. No actual store, application, network session, or filesystem-failure injection was run. This is source and type verification, not full save/recovery acceptance. Standalone stores without the host recovery delegate are outside this conclusion.
