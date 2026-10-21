# First-slice quest action configuration, candidate 257

The verified original task rows' acceptance/completion references now compile
into ordered, immutable action rules. StarterStoryService consumes them instead
of dispatching EXP, cash, item, statistic and task-variable writes by task ID.
Cash-overflow and item-count admission are derived from the same rules. Original
source files/hashes, values, effect ordering, saved state and transaction owner
checks are unchanged. Whole-state proposals still commit atomically.

Supported grammar: positive action IDs joined with &, no duplicates/missing IDs;
Exp/Money positive Int32; Tv only canonical3359+1 and recovered3378=0; Stat only
MainTask_New1B/count1; Item only the existing recovered singleton descriptor.
Unknown kinds/modes/extra parameters fail closed. The default experience adapter
still supports only 10/20/40/80/160/300/500; parsed EXP37 is rejected at execution
without publishing partial effects. No capability gate is relaxed.

Current Mobile261 reaches this shared service but its wrapper separately pins
the result to10EXP and the growth publication domain to0..10. Therefore the
isolated EXP20/cash91 fixture demonstrates shared-service configuration, NOT
arbitrary Mobile rewards or newly playable quests. Prerequisites, objectives,
quest ID admission, later CityTour/novice handlers and generic item mechanisms
remain future work. Configuration driven does not require hot reload.

New tests use fixture-only reflection to vary compiled rules; production has
no unpinned override API. Both fixtures now use real CreateAdventurePlayer,
not manual state fabrication that omitted current TaskInitializationVersion.
Production initial-state validation remains unchanged. Tests cover default and
configured chains, cold reads, replay, overflow, commit failure, failure after
an earlier cash action, effect ordering/ID changes, invalid grammar and EXP37.

This overlay was reconstructed after the cloud reset at21:51UTC. Earlier final
run had no completion receipt and is NOT reused as a PASS. Fresh logs/results
are separate evidence. No Windows, original GS binary, commit or push is used.

Fresh verification after reconstruction (2026-10-21):
- Full Host + new configuration project: exit0, zero warnings/errors.
- New configuration/atomicity suite: 44 checks, exit0.
- Original StarterStory Program unchanged, fixture creation updated to production:
  108 checks, exit0; build zero warnings/errors. Covers legacy chain, canonical
  cold reads, authority/contact gates, inventory identity, rollback, cap/overflow,
  ambiguous commit and original-source tamper refusal.
These are cloud service/persistence tests, not Windows UI or Mobile wire sessions.
