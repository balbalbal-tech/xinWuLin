# Optional NEW proactive detection: bounded implementation handoff

This is a proposed implementation contract, **not implemented or enabled**.
Do not describe it as restored original GS AI. The source-backed GS finding is
that the admitted registry3 strategy actively searches without a current target.
The following single-owner modern-server projection is an explicitly NEW rule.
No store/schema/save/XP/quest changes are required by this feature.

## Isolation

- Add a separate partial alongside NewMapScopedFieldAiController; retain current
  component tests and default outputs. Do not edit GenericCore/Store or quest code.
- Use one optional server-only configuration, enabled=false by default. Limit to
  the current v4 explicit field bundle and exact canonical policy objects. No
  automatic enable on all maps, static NPCs, readonly actors or undead rows.
- Configure vision range and acquisition interval in current server world units
  and milliseconds. Reject invalid/nonfinite/nonpositive values and vision>leash.
  These numbers are NEW, not direct conversions of GS vision600/interval18.
- Do not write a guessed GS template ID, native UID/index, faction or raw memory
  offset into MonsterRow. Existing Unity identity remains unchanged.

## Smallest useful behavior

Observe only the exact authenticated owner player already served by this bound
map controller. This is a one-candidate experiment, not a full multiplayer region
scan, nearest-target implementation or reproduced GS tie ordering.

On a due acquisition check for an eligible live Idle monster:
1. Recheck exact server gate/lease/connection/mapepoch/life/current acknowledged
   roster and current finite player pose using existing TryOwner/Synchronize.
2. Verify actor remains live, exact canonical identity/generation and navigable;
   attack policy exists; no pending windup/strike and no retired/reentrant state.
3. Require player alive, within explicitly NEW vision and source-spawn leash and
   a valid authoritative road path/segment under existing navigation constraints.
4. Record a separate aggro source and acquisition time and enter Chasing. Never
   fabricate a Committed PlayerAttack, call Core.Attack, mint XP/damage or label
   the event LastHit. LastHit must continue to mean a real committed hit.
5. Reuse existing movement/contact/one-use strike and damage authority AFTER their
   existing guards. The new decision may not issue direct HP, bypass cooldown,
   use stale pose, force-arrive or refresh expired target ownership.

Use an explicit AggroSource enum or equivalent immutable reason (PlayerHit vs
NewProactiveAcquisition). If existing conditions require LastHit>=0, factor them
through an exact validated aggro timestamp without changing the default hit-only
branch. Default-off path must remain byte/result-equivalent in old tests.

Specify before coding: acquisition expiry duration, optional re-acquisition delay
following return/death, behavior when player leaves sight but remains within leash,
and whether a real hit renews active aggro. Choose/document these as NEW rules;
do not infer GS-return-home semantics from Escape9. Bounded suggested first rule:
new acquisition has the existing configured aggro duration, successful real hits
renew it; leaving navigation/leash ends it; reacquire only after returning Idle
and the next configured check. Use monotonic clock and no catch-up loop.

## Required implementation tests

- Disabled option: every existing default scenario/result unchanged.
- Idle→Chasing without player damage only when enabled and exact due owner/actor.
- Dead/readonly/static/undead/foreign policy, wronglease/mapepoch, unacked roster,
  playerdead, stale/reentrant/retired, nonfinite/offnav/out-of-sight: no acquisition.
- Exact vision boundary explicitly specified; no claim it equals GS strict integer
  Manhattan. At most one acquisition per due check, no unbounded repeated scan.
- No PlayerAttack/Core.Attack/XP/store writes during acquisition. No forged LastHit.
- Captured owner/pose/generation changed before consume: fail closed.
- Player hit and proactive reasons cannot double-trigger impact/cooldown.
- Respawn/transfer/reconnect resets transient observation only according to existing
  fresh-root rules; no old-save migration or additional persistent ledger.
- Actual Host protocol and actual Client should show approach without first attack;
  then real existing one-use strike may produce damage. A pure test is not this
  actual proof. Keep root's full build/Host/engine serial reservation rules.

Root owns final integration/publication. Keep this optional feature isolated from
ongoing family interaction and durable quest work. The current 1510 windup feature
must be retained, not overwritten by an older parent.
