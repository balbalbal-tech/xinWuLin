# NEW discrete approach test (default off)

This is NOT recovered natural NPC AI, original movement speed, chasing/pathfinding,
attack selection, RNG, or a walking-animation implementation. No protocol added.
The existing client renders newer authoritative positions with `snap:true`;
heading and Moving remain unknown. Actual network/render/pixel behavior was not tested.

## Explicit fresh-world configuration

Omit `Approach` or use `null` to retain the old serialized rules/hash and fixed-spawn
contract. Opt in only while creating a genuinely new empty isolated combat-test
world, for example:

```json
{"Approach":{"PolicyId":"new-test-discrete-approach-v1","IntervalMs":2000,"MaximumMovesPerEpoch":16,"TriggerDistance":8,"StopDistance":0.5,"MaximumStep":0.5,"BirthTether":12}}
```

The creation-only world `ApproachRulesSha256` binds the **whole** rules hash. An
existing unmarked world, even empty, cannot opt in. A marked world cannot disable
or change rules on reload. Mismatch is rejected before writing; no save migration.
Unknown/duplicate configuration keys remain fail-closed. Null optional fields are
omitted in rules, world, and combat JSON; old default bytes were compared with the
previous Host's serialization, not merely a new self-roundtrip.

Distances are NEW map projected XZ units, not metres or recovered GS source units.
Bounds: interval 2000–60000 ms; epoch moves 1–32; trigger 1–12; stop .25–2 and below
trigger; max step .05–1; birth tether 1–12; all distances finite. Hard total history
limit 64 committed moves per owner, across every epoch/monster. Epoch budget is
shared across all 80 targets for that owner's existing combat epoch, not per target.
Neither budget/history is automatically trimmed. Existing snapshot/return capacity
checks can stop earlier. Default object parameters are 2 s/.5 units/16 epoch moves.

## Exact behavior / chronology

Each eligible timer transition chooses the lowest EntityId living monster for
which one direct, bounded nav segment toward the server-observed owner position
is admissible. No detour, attack, skill, facing, RNG, or new entity is produced.
Birth tether always anchors the immutable configured spawn. A .0001 projected-unit
reserve avoids Q16/float rounding overruns; final step/stop/tether checks remain
strict. The current online/readiness/owner gates apply. No-path attempts are
throttled as well as successful commits. Time/dead-owner/budget-ineligible ticks
do not clone. An eligible no-segment attempt may clone once per interval, but
never commits, saves or grows persistent history.

`Moves` is a nullable versioned journal. Each row records policy, epoch, receipt
cursor, timestamp, operation digest, before/after TestRevision, target identity,
generation, before monster revision, before/after Q16 position and
`ServerObservedOwner`. This owner position is a bounded **server observation input**,
not cryptographic proof of a historical player trajectory. The digest establishes
internal consistency, not authenticity against a party able to rewrite the save.

The approach transition itself never attacks or draws RNG. Its shared validation
path can deterministically replay already-committed cast history (including the
existing C# RNG), without producing a new attack or advancing the live RNG state.

Moves merge with existing respawn/population journals at receipt cursor and
TestRevisionBefore. Validation requires continuous unique revisions, unique
operation IDs, monotonic timestamps and complete cursor consumption. Replay invokes
the same selection/step policy and requires final Position equality, alongside
existing HP/revision/generation checks. New movement does not weaken null-policy
spawn checks. Geometry alone never authenticates the enabled current position.

Existing reset restores spawn positions but DOES NOT change Epoch, so it DOES NOT
reset movement budget. Existing travel-return/out changes Epoch. Total history is
retained across both. Existing respawn increments generation/revision and restores
HP without writing Position: in this NEW mode it visibly revives at the last
committed position, still tethered to original birth. No original respawn semantic
is claimed. Movement alone increments test and monster revisions, not actor/player
revision or combat-event/RNG counters.

## Atomicity

The existing Host `_gate`, private full-snapshot proposal, owner/reference/fingerprint
fences, capacity checks and `CommitCombatTest` are reused. The timer publishes one
preallocated test-player replacement only after durable save. Definite pre-replace
failure discards proposal; post-replace/uncertain failure latches global recovery
and forbids retries/checkpoint over stale memory until explicit reload. Existing
stale expected-TestRevision commands fail as before.

Added failures include `combat_test_approach_fresh_history_required`, rules-domain,
journal-shape/required and replay/segment-replay errors. Due/no-segment is an internal
no-op rejection, not an invented client command. Existing timer save/admission and
recovery errors continue to identify failed commits.

## Bounded verification

- 17 pure configuration/nav/budget checks, including 289 finite nav vectors.
- Focused isolated temporary fixture: default bytes; fresh-only rejection before
  write; actual new timer commit/replay; reset interleaving; cursor/timestamp/
  position/revision tamper rejection; stale command and scene fence; definite
  BeforeReplace failure with byte-identical disk/live state and retry; post-replace
  failure with unchanged live state, replayable durable candidate, locked retry,
  explicit reload; remote current-client projection/hash checks.
- Synthetic no-attack respawn fixture proves the unchanged-position contract and
  generic total-order shape. Full combat replay correctly REJECTS its fabricated
  death: this does not claim an admitted attack/death/respawn scenario.
- In the earlier 51-check fixture, setup receipts are only level-60,
  learn-all-skills, travel-out and reset-monsters.
  Generated C# catalog/scalar paths are used. Items/SourcePrimary are absent,
  ActiveSkills/CombatSkills empty; no cast/resolve/RNG/Lua/native source execution.
  NpcLearningService.Validate is shape/JSON sizing, not a service/VM constructor.
- A separately authorized subsequent fixture adds 29 checks in one legal C#
  scenario: move → three existing generic single-impact casts (skill2107, no
  SourcePrimary/equipment/Area, default rolls 82/97/68) → legitimate death → due
  respawn → same-time/same-receipt-cursor later move → full replay and exact cold
  reload fingerprint. The existing deterministic C# RNG is used only by those
  three casts; respawn/moves preserve its state. This does not alter or retroactively
  expand the earlier 51 no-cast fixture / 17 pure checks. No original skill script
  execution or original skill semantics are claimed.
- One source-linked Host assembly; portable PDB verifies all changed classes and
  source hashes. No old Host model shadowing. No resource-tree copy.

No broad gameplay acceptance, networking, real user saves, deployment, old GS/Lua,
GPU/endurance or visual animation testing is claimed.
