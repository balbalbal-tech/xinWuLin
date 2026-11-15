# NEW ordinary single-encounter lethal training

## Status and entry

This document describes the revision's source implementation, not a completed gameplay acceptance test.
Shared, corrected Online and Client type compilation passed. The first Online attempt failed as recorded below.
No Host, Store, real network, Godot or native GS execution is claimed.

The entry belongs to the explicit ordinary Business profile and its own saved character domain.
It is not enabled by the default Configured launcher and does not import Configured player health or monster identities.
This delivery is scoped to a new ordinary character in a new save, with genuine task273 history, existing sparring enrollment and a current V2 practice target.
It does not undertake migration or acceptance testing of older saves.
The existing owner, selected connection, generation, equipment, stopped-position and activity checks remain authoritative.
Begin and Resume require GS100; permitted read/terminal operations also cover GS204 without granting travel permission.

## Explicit NEW rules

- One encounter per character ledger, at most 20 enemy hits, with a two-second opportunity interval.
- The selected target remains the existing complete V2 practice reference; this feature does not create another target HP authority.
- Each hit removes up to five current player HP. A lethal hit records HP0 and its DeathId at that same player/actor cut.
- End is an explicit alive-only terminal action. Death cannot be escaped by End.
- Revive explicitly consumes the matching death state once: HP0 → HP1 and encounter LifeSequence1 → 2, then terminates the encounter.
- Begin does not automatically activate attacks. Reconnection does not automatically resume them or replay missed damage.
- Existing phase1 retaliation sessions must already be durably closed before the new encounter begins.
- Once this ledger exists, phase1 Start/Resume are no longer available, including after revival.
- There is no new cash, EXP, loot, task reward, Gas refill, cast-sequence reset or increase to the existing 32-cast limit.

These are temporary NEW rules, not recovered original GS death penalties, resurrection coordinates, natural spawning or timing units.
The separate Configured health/revive and CombatTest respawn consumers do not authenticate this ordinary ledger.
The old frozen alive learning/promotion prefixes remain alive proofs; they are not rewritten to fit a currently dead player.

## Receipts, publication and unknown outcomes

Begin/End/Revive use one family-local nonce domain for the same authenticated owner/generation.
A replay must match the stored operation, target or encounter/death identity, life semantics and player/actor cuts.
The stored business digest does not certify every original wire byte: movement session and admission token are transient admission data.
Check can correlate an old command after reconnect; echoed token/session fields are not independent historical authorization.
A full-root validation precedes a committed/absent Check result. Absence retires that caller's admission before responding.
No uncertain mutation is automatically resent, and Changed projections do not resolve a pending unknown command.

Mutation stages a detached root, validates it and checks reserved revision/byte capacity before durable handoff and one publication.
A handoff/publication uncertainty latches Faulted into the host recovery and writer barriers; it is not reported as a successful save.
After a committed HP transition, movement handoff must match the same stopped session and actual receipt cut; failure enters recovery, not rollback.
Revive confirmation alone does not locally authorize movement: current character, movement and world projections must agree.

## Compatibility and evidence limits

The optional lethal ledger is omitted when absent; that representation does not extend this delivery to old-save migration.
The new HP projection is a required nullable wire group. Use matching client/server builds; unchanged legacy wire shapes are not claimed.
Its six authenticated totals distinguish sparring, phase1 damage, bandage healing, lethal damage and the one-point revival.
HP0 may be displayed by the bandage panel, but a dead character still cannot use a bandage.

Shared graph145ead: csc0, 464 input pins stable, 9.701303 seconds, one existing informational diagnostic; output DLL was not executed.
Initial Online graph f87: csc1, two CS1061 errors from namespace/member shadowing, 1275 input pins stable, 31.4434456 seconds, no output DLL.
Online successor8404 qualifies only those two crafting references: csc0, 1275 pins stable, 34.148145 seconds, two existing CS9236 informational diagnostics, no warnings/errors; DLL88328a97 was not executed.
The isolated Plan/health check compiled and passed: hit/death limits, exact revival/repeat rejection and grouped HP values; no history or authority was exercised. Its supplied csproj was not run and requires an explicit matching SharedAssemblyPath; it does not rebuild Shared.
Client11b85: csc0, 1884 pins stable, 67.792716 seconds, 12 existing CS9258 informational diagnostics, no warnings/errors; DLL333ce423 was not executed. No legal-root capacity, injected I/O failure, two-client, complete fresh-character route or native resurrection acceptance is claimed.

Source entry points: `OrdinaryLethalTrainingService`, `OrdinaryLethalTrainingHistory`, `OrdinaryLethalTrainingValidation`,
`OrdinaryHealthHistory.Lethal`, and the `BusinessServer.OrdinaryLethalTraining` and `BusinessMain.OrdinaryLethalTraining` partials.
