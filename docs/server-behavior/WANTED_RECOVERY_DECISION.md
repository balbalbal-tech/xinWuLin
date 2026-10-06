# Provisional downed-player recovery decision

Decision date:2026-10-06. This is an explicitly NEW replacement-server rule,
approved for the current bounded wanted-combat profile. It is not a reconstruction
of the original general `RevivePlayer` behavior or special-event revival rights.
Implementation and acceptance results are recorded separately.

## Approved player-visible behavior

- A genuinely downed player may request recovery manually after executable combat
  has stopped. A healthy actor cannot use this operation as a repeatable heal
- Restore the player's full, explicitly known combat-profile maximum HP
- Return to the server-validated safe site captured during the actual successful
  acceptance of that wanted assignment. The first policy admits only the held
  GS100 site `(1607,2970)`; arbitrary acceptance coordinates are not safe by default
- Charge no silver. Cancel the current wanted task and retain the original source
  cancellation reputation penalty: subtract2 when reputation is at least2, reduce
  nonnegative values below2 to0, and leave negative values unchanged
- Grant no recovery reward and do not claw back previously legitimate EXP, items,
  money or other already applied quest effects

The policy identifier is `new-manual-downed-safe-return-v1`. Enabling it is explicit.
Missing combat facts, missing genuine return-point capture and unsupported state
remain unavailable. Old saves do not receive invented historical checkpoints.

## Source versus replacement-host responsibilities

The pinned original `Task_CancelConfirm`/`TaskPunish` supplies the cancellation
effects and message order. Its already applied effects must survive failures;
recovery must not roll back the source prefix or blindly rerun an interrupted
penalty. Already expired or cancelled work must not receive a second cancellation
punishment. A current task awaiting turn-in may be abandoned by this NEW recovery
policy without granting the unclaimed turn-in reward.

Safe-point validation/capture, recovery eligibility, encounter isolation, full HP,
return travel and durable recovery receipts are NEW host behavior. The safe-point
record is bound to the actual owner, character/profile generation and acceptance
identity. It is not a client-supplied map or a trusted import pretending to be a
past capture. Capture requires an actually living, known combat actor at the
admitted station; a downed legacy actor cannot create a post-death checkpoint by
accepting a new task.

The server must keep owned enemy attacks and stale attack intents inactive during
recovery, retire the cancelled encounter without new deaths or rewards, and retain
the existing source reacceptance timestamps and combat cooldown deadlines. The
fight-state travel flag alone is not proof of being in or out of combat. No extra
immunity buff, automatic level-up, source death fee or guessed respawn delay is
introduced by this decision.

The actual shared actor position, map membership, wanted tasks, inventory, combat
HP and operation receipt remain server-owned. The client requests a revision-bound
operation and renders actual outcomes, including partial effects or an unsaved
prefix. Original UI assets and ordinary walking/collision remain separate gaps.

## Replacement and migration backlog

The finite source assessment is preserved in
[player-recovery-evidence/REPORT.md](player-recovery-evidence/REPORT.md). It identifies
ordinary medicine data, special-event revival, and new-character spawn coordinates;
it does not establish a general ordinary death-to-playable contract.

When a supported original or deliberately redesigned recovery contract is later
selected, version the policy and explicitly migrate its receipts/checkpoints.
The current saved recovery section has no independent per-record version; a
future policy/schema needs an explicit migration before these receipts are reused.
Do not reinterpret this policy's captures as original resurrection permissions.
Ordinary medicine timing/consumption, native death penalties, player-stat refresh,
manual LevelUp and full map navigation retain their independent coverage gaps.
