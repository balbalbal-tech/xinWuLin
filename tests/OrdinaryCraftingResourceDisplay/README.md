# Current crafting resource feedback (NEW presentation)

Sending an ordinary crafting read/start/cancel retains the last saved state while setting a pending request. The existing controller passes that state with busy=true; CraftingFresh separately checks saved confirmation, character generation and actor/player revisions. This patch does not change that controller or any permission.

Current resource figures (stamina value/bar, learned level and recipe experience) are shown only for !busy && fresh && the existing exact two-recipe Known contract && selected recipe match. Otherwise show — or 待确认; the empty bar means unknown, not confirmed zero. Selected recipe name/cost remain finite NEW local definition labels.

A confirmed server Pending is different from an unresolved client request: when saved/fresh and not busy it retains confirmed resource display. LastReceipt, completed/requested queue counts, cancellation availability, submitted queue intent and current manufacture timing are untouched. No inventory-capacity inference, new use permission, stacking or healing.

Validation passed: full actual GameUi.OrdinaryCrafting plus the existing 22-source complete bag/SourcePrefab dependency closure against official GodotSharp, never load API output. Small pure projection checks for confirmed/unknown/old/mismatched source, server pending and history/queue preservation. Native layout/network remain unverified.

## Verification record

2026-11-14: 197 frozen input pins; complete actual Craft UI + complete 22-source bag/helper/DTO/SourcePrefab closure, official GodotSharp 4.6.3. API compile / pure compile / pure run all exit 0; total 1.822 seconds; three process groups empty and all leaders reaped. Input hashes unchanged. API assembly was never loaded. Five API warnings: four external facade fields, one pre-existing unreferenced OrdinaryCraftingOpenRequested event; pure compile had no warnings.

Pure Program.cs compiles with actual OrdinaryCraftingResourceDisplay, OrdinaryCraftingQueue, OrdinaryCraftingProtocol plus the Versioned base and standard global imports. It verifies fresh resource values, busy/stale/null/unknown-policy/recipe-mismatch withdrawal, confirmed server-pending display, unchanged receipt and queue intent. This does not execute real UI or cancellation handlers; their unchanged lines were reviewed.

The reused domain closure is pinned to published 6d0c5ec0; modified Craft UI is based on c9bb27c9 blob 639ef25eca78702096053b0e83372d9d570b6cb1. No production dependencies in that closure are modified by this patch. Final native layout/input and network acceptance remain pending.
