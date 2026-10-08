# Owned GS35 → existing novice rabbits: client acceptance gate

Current native milestone: corrected native r3 passes98 genuine controller/input,
rendered-frame, replay and durable-state checks. Its continuous237-frame/7.9-second
MP4 and decoded-pixel proof are in `validation/live-rabbit-native-r3/`. The same
client DLL also passed the focused rabbit component346 checks with48 viewport
images. The older r2 functional pass exposed the raw-mode visible offset and
remains diagnostic-only; r1/r2 failures are preserved separately. Original rabbit
and effect source bytes remain unchanged. The same final client also passed 630 existing Luohan/practice rendered checks
and 68 parser checks. Final aggregate evidence is in docs/LiveRabbitCombat.

## Narrow client contract

- The server keeps `ActiveSkillState.Target` as the existing practice authority.
  `RabbitTargets` is an explicit ten-target projection of the existing novice
  owner. Empty means this target scope is unavailable. Reading it grants no HP,
  gas, loot, experience, or progression.
- Every rabbit reference includes policy `new-owned-gs35-novice-rabbit-v1`, kind
  `owned-novice-rabbit`, character ID/generation, original279 admission revision,
  local ID1–10, target generation1, GS map100 and client map10025.
- Cast intent copies this exact reference plus current target revision,
  owner/position/cast sequence fences. It never submits damage, RNG, HP, EXP,
  rewards, or a render-local ID. The loaded actor ID is910000+localID.
- The existing novice view owns each monster10025 actor and its label. The skill
  view borrows it and retains the separate practice actor. Only the novice owner
  frees a rabbit. Clearing the skill adapter never destroys or duplicates it.
- Rabbit hit placement now uses the separately named NEW presentation policy
  `new-monster10025-hit-anchor-v1`, with fixed root translation
  [-.7100001,-.37,.050000012]. The original monster10025 `$hit/0` local
  [0,.0076,-.0255] is unchanged. This negates the first paired emitters’
  converted positions; later original relative bursts remain unchanged. The
  model10001-only correction is never reused. See
  `docs/active-skill/RABBIT_IMPACT_PLACEMENT.md`. No invented177/178 VFX.
- Live effects require saved, matching admitted events. Snapshot/relogin history
  reconciles terminal original pose; it never replays damage, death, or rewards.
- Active and hunting snapshots are reconciled by canonical player revision.
  Matching live rabbit death remains owned by its distinct Damage/Hurt/Death
  event sequence. A later basic reply uses the existing novice animation path.
- Basic changes advance player/position and rabbit facet while active-owner
  revision can remain unchanged. The accepted hunting reply supplies a bounded
  +1 handoff for the subsequent skill snapshot. Before promotion, only legacy
  fixed10 HP/lifecycle changes may retain fallback target revision1.
- Status expiry advances active/facet revisions only. It must match retained
  FetterApplied history and may not change rabbit HP, life, position or identity.

## Basic-attack failure outcome extension

`NoviceHuntingReply.Recovery` is optional and null-omitted. Its sole non-null
shape is an Attack2161 reply with Accepted=true, Saved=false, State=null and
code `rabbit_commit_recovery_required`. Version2 policy
`new-novice279-basic-recovery-v2` includes the exact typed target and expected
before-player revision. It asserts no HP, EXP, death, or loot.

The controller requires the still-current pending attack, epoch, owner,
generation, movement session, hunting token, target, before revision and279
admission. A match retires the entire existing connection and every producer;
it reports that server cold recovery and a fresh login are needed to verify the
outcome. Reconnecting to an unrecovered faulted host is not called a repair.
There is no automatic attack retry or cosmetic hit. A replay remains recovery-
only and cannot affect a newer/unrelated request or owner. A definitely
pre-replacement `rabbit_save_failed` result stays a rejected no-damage attack.

## Explicit NEW temporary input behavior

1. First left click on a living, server-admitted rabbit selects it only. The
   existing actor label turns gold and identifies the selection.
2. Clicking the original retained GS35 skill slot sends one skill intent.
3. A separate later click on the same already-selected living rabbit may send
   the existing basic-attack intent. It cannot run while a cast is pending.
4. Double-click/repeated mouse-down does not become an extra basic attack.
5. A click on a dead rabbit retains the existing server-authorized pickup path.

Each gesture remembers selected typed reference, active epoch, cast sequence,
player revision and target revision from mouse-down. UI release, drag, modal
changes, target death, stale generation/session and a new cast retire it. The
first selection gesture cannot fall through to NPC interaction or movement.
No new gameplay button, movement scheme, local damage or inventory code was added.

## Source-linked checks (executed during final integration)

Run sequentially only after root grants the process lease:

- `dotnet run --project tests/LiveRabbitClientWire/LiveRabbitClientWire.Tests.csproj -- validation/live-rabbit-client/wire-report.json`
- Existing `tests/OrdinaryCombatClientWire` regression
- Existing whole-cast parser/receipt and client build gates
- Host/client cross-wire fixtures from the actual integrated host, including
  cast admission, root HP1, child death, capped basic, pickup and status expiry

The synthetic wire suite exercises typed identity, malformed fields, legacy
omission, practice preservation, basic→skill refresh, pre-promotion prefix,
root49, child1, receipt deduplication, completed-cast status expiry, and v2 HP1.
It does not prove production arithmetic, durable transactions or rendering.

## Native viewport acceptance when the integrated host is ready

Use an isolated copy of an already legitimately earned male1 save containing the
saved GS35 lesson and original279 admission. Do not edit balances, seeds, quest
receipts or profile state. Preserve finite gas and the original ten-rabbit deck.
Start only the rebuilt supported host, never the old GS binary.

1. Record initial actor/player revisions, gas, inventory instance IDs, EXP,
   practice target and all ten canonical rabbit HP/life values from the host.
2. Login through production authentication and controller. Select/read the normal
   skill journal. Verify the retained original skill slot and original assets.
3. Use the existing ground-click movement flow to approach a real rabbit. Record
   the actual loaded rabbit instance ID and socket transform, source paths and
   hashes. The skill view must bind that same instance rather than spawn another.
4. Send real viewport mouse-down/up to the visible rabbit. Assert selection is
   visible; there is no basic request, no movement/NPC request, no HP/revision/gas
   mutation. Assert first click does not create any server event.
5. Exercise drag-return, repeated down, double-click, release over the skill UI,
   modal open/close during press, target death between press/release, stale
   generation and pending-cast gestures. No gesture may both select and damage.
   Stale packets are injected only in an explicitly isolated ingress test, never
   passed off as real host outcomes.
6. Use a separate later viewport click for basic attack. Capture the real host
   order: NoviceHunting.Reply → ActiveSkill.Changed → world. Verify one capped
   damage receipt, correct animation, exact +1 handoff, and continued ability to
   select/cast afterward. Keep a different untouched rabbit for full-HP GS35.
7. Start an actual native viewport recording before selecting/casting. Capture
   desktop window region only, plus wall-clock frame/event times. Click the
   visible original skill icon; do not emit its signal or call CastActiveSkill
   as a replacement for this acceptance input.
8. Verify one gas debit and one accepted Cast. Inspect original attack/chant,
   source11069 impact, original hurt/death clips and raw socket placement.
   Cross-check displayed HP against the host's canonical rabbit after each
   committed root/child impact. Confirm root400ms / child900ms source timing,
   allowing real frame/network delivery latency, rather than timing animations
   to a fabricated client damage result. Children177/178 stay logical-only VFX.
9. Test the actual source RNG outcomes in host fixtures: root49→HP1 then child1
   →HP0/+2EXP, root miss/child hit, root49 then interruption/basic1, legacy basic
   then skill, no-tail death, full bag, and no repeated death settlement. Do not
   force a visual run's random outcome by editing its save.
10. After a visible live death, verify no automatic pickup or quest reward.
    Explicit dead-rabbit click may pick up the original persisted tail card;
    task279 turn-in remains a separate existing action.
11. Retire/rebind the skill view, switch practice/rabbit targets, move, disconnect,
    and relog. The novice actor must remain owned by its view while borrowed;
    old session/epoch callbacks do not act on replacement actors. Relog shows
    canonical dead pose with zero historical chant/impact/death replay.
12. Stop recording only after actual rendered death/reaction frames. Keep raw
    frame timing, verified video metadata, key screenshots, exact executable and
    source manifests, server receipts and no-secrets runtime logs together.

Native r2 raw-placement evidence remains blocked and preserved. Corrected r3
now provides fresh actual video and decoded pixels: HP1 frame113, corrected burst
frame126, later authored burst frame130 and explicit pickup frame207. Four actual
first-pair samples matched the real socket separately from pixel inspection. The
NEW adapter preserves subsequent authored offsets. Never reuse the monster10001
offset or modify original rabbit/effect source assets.
