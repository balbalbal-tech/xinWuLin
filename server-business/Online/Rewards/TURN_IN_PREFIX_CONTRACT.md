# Wanted turn-in reward prefix: proposed host contract

Status: source-backed contract for integration review, not an implemented whole
reward transaction. Fixed source: GS5988037fa7f800370581c30c23d3b12a37655a9c.
Verified originals and reported blob identities are in the reward evidence manifest.

## Entry and ownership

Only an authenticated host-owned wanted-quest context may call this internal path.
The quest lane owns checking task1100==2, NPC/session admission and Task_Finish.
The reward lane must not repeat quest resets, daily completion, point accumulation
or quest-item deletion. No API accepts client-selected reward GDP, random draws,
money amount, task owner or a client-reported death.

The outer script emits its turn-in Say before calling KillerAward. That Say is
outside this reward prefix. In KillerAward there are three GetTask1110 reads:
one initializes an unused level local; two more compute unused level²×80. The
EXP call is commented. Do not award that experience. These are original reads,
so a literal interpreter must not eliminate their potential host errors.

## Ordered host calls

1. GetFreeItemRoom(). If its result<1, do not query weight. Otherwise evaluate
   GetMaxItemWeight() then GetCurItemWeight(), and test their difference<100.
   These are source predicates; values must come from real inventory state.
   No guessed one-slot-per-stack model or invented weight100 item is allowed.
2. If the predicate fails, call Talk(1,"", the exact text below), then return0
   from KillerAward. There are no Earn/Rep/random/item calls in this branch.
   “为确保大侠的财产安全，请确保有足够的空位！”
3. If room/weight passes, gf_Modify("Money",20000) calls Earn(20000), formats
   the amount through gf_GetMoneyString and returns1. Its own Msg2Player branch
   is suppressed for Money. Do not invent a success popup or a second credit.
   Earn's result is not checked by this script; it must not become an invented
   transaction-success test. Errors still stop at the actual host call.
4. ModifyReputation(10,0). Its result is likewise unused. This happens AFTER Earn
   and BEFORE the reward draw. If it raises, do not draw or add an item.
5. ClauseRandom.giveClause sums all active subclause weights (10000 here), draws
   random(1,10000), then walks cumulative weights. table.maxRand is not used by
   this particular ClauseRandom implementation. Exactly one active row is chosen:
   - 1..4400: 陨铁, {2,2,8,1,1}
   - 4401..8400: 陨铁碎片, {2,2,7,1,1}
   - 8401..9400: 九转回魂丹, {1,0,32,1,1}
   - 9401..9500: 陨铁精石, {2,1,1009,1}
   - 9501..10000: 杀手令, {2,1,195,1}
   All counts are1. This is a scripted turn-in reward, not a monster ground-drop
   table. Commented rows are not active. The token is reachable here even though
   its separate killer death branch is unreachable.
6. The selected literal row enters Clause2.giveClause then current Clause2:giveItem,
   aliased/overridden by Clause3. No new/preprocess/default constructor is used on
   this direct path. gf_AddItemEx checks a pure YouXiaLing identity predicate,
   which is false for all five selected GDPs; supplied item names avoid GetItemName.
   For the first three rows, gf_AddItemEx calls AddItem with13 arguments: the five
   supplied values and eight nils. For the last two rows it calls AddItem with4
   arguments. A missing fifth argument is not permission to invent its value.
7. gf_AddItemEx stores and returns AddItem's nRet,nItemIdx without transforming
   them. Its nRet0/1/2 logging bodies and result message are commented. Do not
   assume “0 is failure” or declare success from that return without native proof.
8. Clause3 next evaluates absent Item[5], which is nil on the inspected direct
   path. `nil ~= ""` is true, so it calls SetTask(tonumber(nil),0).
   STOP: native handling of this nil argument is currently being verified.
   Do not remove it, substitute task0, set a fake default string, or call the
   whole reward complete. Include/global-redefinition behavior is a separate
   full-load proof requirement, not supplied by this bounded call-path audit.
9. Only if step8 returns normally: format empty szNotice, evaluate GetName while
   substituting `$n`, send no Msg2SubWorld because the resulting string is empty,
   and return through the clauses/KillerAward. No success return value is tested
   by Task_Finish. Its later quest resets/daily/points/delete belong to that lane.

## Partial effects and replay contract

This source is not atomic. Room-check return0 is ignored by Task_Finish and does
not by itself stop its later completion actions. A thrown host error is different:
it stops the call at that point. Earn or AddItem may already have produced effects.

For a NEW durable host implementation, each accepted request needs a host-issued
owner/generation/quest-instance identity and a stable receipt. Persist the observed
effect prefix, source stop point, selected draw and item API outcome together with
the actual state they describe. Reject stale owner/generation/quest-instance input.
Never mint a new receipt to retry an uncertain Earn/AddItem, and never regenerate
the reward draw when resuming the same accepted operation. Save failure must be
explicit; an in-memory effect is not proof of a durable receipt.

The exact transaction/journal implementation is integrator-owned NEW behavior.
This document does not claim that existing Store persistence already implements
it, nor that journaling proves original GS failure or crash semantics. Until the
actual host APIs, nil boundary and durable prefix strategy are supported, expose
this as an internal evidence/test seam rather than a successful user-facing claim.

## Required ordered-host tests

- Room0 short-circuits both weight reads and every reward effect
- Room1 with remaining weight99 fails; weight100 passes
- Missing room/weight state rejects explicitly without silently defaulting
- Earn exception: no reputation call, draw, item or task call
- Reputation exception after Earn: observed prefix retains Earn, no later draw
- Draw endpoints1/4400/4401/8400/8401/9400/9401/9500/9501/10000 map exactly
- Invalid draw rejects; native random behavior is not inferred from an invalid draw
- First three rows preserve13-argument AddItem; final two preserve4 arguments
- AddItem exception cannot reach SetTask or outer task reset
- AddItem returns0/1/2 are retained without invented success/failure meaning
- The nil SetTask call is observable; unsupported semantics cannot report complete
- Duplicate/stale/cross-owner requests cannot credit money, reputation or item twice
- Reload/save-failure tests distinguish observed in-memory and durable prefixes

## Death-plan integration warning

KillerDeathRewards.PlanGuardedRewardSuffix is an eager pure reference projection.
It receives a post-ModifyExp level and consumes suffix draws before any real host
effects occur. It must NOT be used as a live executor that pre-reads the future level
or pre-consumes draws across a potential host error. A real execution adapter must
read GetLevel and draw random only at the source call sites, stopping immediately
on actual errors and keeping the observable prefix. The current pure tests certify
the projection, not this unimplemented effectful adapter or live death attribution.
