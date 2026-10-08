# Dormant canonical rabbit damage adapter

Status: isolated typed policy/component candidate. No production caller, automatic
scheduler, TCP opcode, player schema, active-owner schema, migration, client or
reward-publication path has been changed. Existing NoviceHunting v1 remains the
only loadable/saveable runtime schema; a composed mixed-v2 detached snapshot is
NOT yet accepted by the existing BusinessStore validator.

## Concrete adapter API

- `PreparePromotion(OnlineState, characterId)` runs full existing BusinessStore
  validation, then captures an immutable serialized v1 player prefix and typed
  promotion descriptor. It requires the existing ordinary male1 GS35 L1 lesson,
  matching actor/player/owner generations and maps, real novice279 admission,
  no pending whole cast and the exact unchanged practice-input profile. It
  neither changes the v1 version nor adds a field to an existing save.
- `PreparePromotionFromValidatedOwners(player, actor, owner)` is the focused
  component seam. It requires the caller to have already run complete store
  validation. It independently reruns unchanged novice v1 validation and checks
  owner/lesson shapes. Its focused tests use explicit synthetic owner fixtures;
  they do not prove complete normal-player learning/admission provenance.
- `AuthorizeTarget(player, actor, owner, localId)` reads the actual canonical
  `player.NoviceHunting.Rabbits`. It produces a versioned reference including
  target kind, actor and character identity/generation, original279 admission,
  local ID1–10/generation1 and GS100/client10025. It requires actual live HP and
  the existing canonical rabbit position within1.5. The original navigation
  segment and supported host movement session still require the host's checks.
- `PrepareBasic(...)` validates canonical history, rejects any pending whole
  cast, checks the independent700ms basic clock, and returns min(10, currentHP).
- `PrepareSkill(... authorization, actualCast, actualSlot, stageContext, now, transitionId)`
  requires reference membership in the passed canonical active owner's actual
  pending cast and slot, matched frozen typed target/cast/sequence/admission
  revisions and original position. It computes actual unchanged `LuohanSource`
  and `LuohanSubSelection` arithmetic with current canonical rabbit HP and the
  owner's actual RNG streams. No supplied packet damage is accepted. Root slot1
  is due accepted+400ms; child slot3 is due accepted+900ms. It returns both source
  traces, including selection and seeds, without changing the owner or RNG.
  `CaptureCanonicalStage` issues a process-local sealed context from the actual
  canonical graph and slot membership; PrepareSkill rejects missing, foreign or
  stale contexts. This capture is a composition fence, not a durable admission
  proof. The future host must issue it only after its authoritative saved-cast
  admission and session checks. Current runtime cannot admit rabbit casts.
- `ValidateCanonical(...)` replays the immutable v1 prefix under the original
  fixed10/700ms validator, then bounded typed v2 receipts in player-revision
  order. It re-evaluates source rows/selection/impact traces and validates actual
  current canonical HP, death revisions, EXP, basic clock and active RNG values.
  Replay also binds each receipt to the retained actual cast/slot, intent target,
  sequence, original admission revisions, due/resolution times, source/selection/
  impact traces, dispatch level and computed `CastId:Slot` ImpactId. A missing
  cast or replaced source trace is rejected. Before/after player and actor
  revisions advance exactly+1 per receipt. Active
  revision advances+1 for source stages and stays constant for a basic strike.
- `ValidateComposition(beforePlayer, beforeActor, afterPlayer, afterActor,
  beforeOwner, afterOwner, prefix, history, receipt)` validates both canonical
  sides and compares the complete detached player/actor composition with exactly
  the permitted HP/death/EXP/revision/clock delta. No inventory, quest, pickup,
  resource, position, player HP, unrelated-rabbit or actor-stat mutation is
  allowed by this damage adapter. It regenerates the expected receipt from the
  actual BEFORE inputs through the prepare gates, so a hand-built receipt cannot
  bypass pending-cast, range, ownership or timing checks. It additionally compares
  the exact active-owner delta: only revision, source RNG and that resolved slot
  may differ. Unrelated active state, gas admission/cooldown, practice HP, events
  or lifecycle changes fail this damage-only composition check. The future engine
  must compose its event/lifecycle proposal explicitly; this is not yet a full
  atomic engine/world transaction validator.

The prefix privately captures player, actor and active-owner bytes; promotion
metadata is derived from and rechecked against these immutable inputs. Copies
cannot alter the original prefix. Prepare/replay use TimeProvider.System as a
trusted future-time fence and cannot precede the legacy or typed history tail.

All returned records are immutable and contain facts/deltas, not a mutable HP
repository or a runtime Apply method. Production `StoredActiveSkillOwner.Target`
is untouched and remains practice authority. The future host must not copy rabbit
HP there. `monster_10025` and `raw-source-v1` are presentation provenance constants;
no numeric original GS NPC identity or10088 target is invented.

## Exact death and settlement boundary

Only canonical positiveHP→0 creates `RabbitDeathProposal`, with the same player
revision and capped+2EXP. Replayed dead targets, duplicate transition IDs and
repeated cast slots are rejected. Tail presence comes only from the original
persisted quota card. Proposed death is NOT evidence of durability. There is no
pickup, item creation, quest turn-in, inventory capacity bypass or reward callback
in this adapter. Legacy pickups/consumed-item provenance is validated in the v1
prefix and must remain unchanged by this bounded damage-only composition.

The finite bound is50 legacy+new basic hits, plus at most32 casts ×2 impacts.
The new receipt list is additionally reduced by its existing legacy-hit prefix;
no unbounded history or unconditional old50-total-impact limit is introduced.
The original cast/gas resource authority may impose a smaller remaining limit.
No gas is debited or refilled here. The upstream engine owns cast admission,
durable-admission gating, cancellation, pending-state validation and both RNG
streams. Its full source/slot/lifecycle validator must compose with this adapter.

## Required integration, deliberately absent

1. Persist a reviewed v2 promotion/typed-receipt schema and validated immutable
   legacy prefix. This in-memory prefix container has no new persistence loader.
2. Admit the typed rabbit target on the existing finite saved lesson/cast path.
   Existing practice validators still reject a rabbit cast; the tests construct
   prospective cast/slot inputs only to exercise this dormant adapter.
3. Use one private full-state atomic transition to combine active slot/RNG/events
   with canonical rabbit HP/death/EXP, receipt and player/actor revisions. Enforce
   navigation, live session epoch, dirty-store/global fences and saved admission.
4. Prove lifecycle/cancellation receipts across cold replay. This component does
   not infer cancellation from missing child hits; its live basic prepare gate
   reads `PendingCastId`. No callback may settle death after an independent save.
5. Extend the full validator/publication closure and emit loot availability only
   after durable replacement and complete publication. Each due stage needs a
   separate+1 transaction, even when both are overdue.
6. Add real ordinary-host TCP and filesystem fault-injection tests, migration
   regression, explicit pickup/full bag/279 turn-in, and borrowed-client actor
   lifetime/raw-source effect acceptance. None is claimed by this component.

The separate lifecycle candidate may consume the typed authorization, revision
fence and immutable delta, but this candidate does not modify its files.

## Intermediate-stage boundary

The exact owner-delta check intentionally forbids real stage-event emission,
completion/cancellation, fetter changes and world changes. It validates an
intermediate private damage stage, not the final `PreparedWholeTransition`
snapshot. A future atomic composer must validate this stage before adding its
separately validated event/lifecycle/world changes, or explicitly expand the
reviewed composition contract. None of these intermediate states may be saved or
published on its own. Current production validators deliberately continue to
reject them.

The validator additionally preserves the captured old active cast prefix and
practice target, and replays new admitted cast sequence/cooldown/gas debits from
the original finite gas balance. It checks retained caster map and canonical
rabbit range; original navigation-segment proof remains upstream.

Promotion metadata records the current canonical capture revision. It does not
allocate or persist a new promotion revision; that belongs to the future reviewed
v2 schema/admission transaction. The bounded history disallows unrelated EXP,
quest or inventory changes after its frozen prefix. A broader live owner must
compose those other modules' histories rather than relax this gate implicitly.
