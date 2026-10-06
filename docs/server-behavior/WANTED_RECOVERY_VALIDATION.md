# Manual downed recovery: operation and validation

This feature implements the explicitly approved replacement-server policy
`new-manual-downed-safe-return-v1`. The [decision and replacement backlog](WANTED_RECOVERY_DECISION.md)
distinguish this policy from original GS resurrection behavior. The source
cancellation script remains authoritative for its task, item, trigger, message
and reputation effects.

## Using the bounded feature

Start the existing loopback business host with its verified lifecycle sources,
world-combat configuration and death sources, then add `--wanted-recovery`.
The option requires lifecycle and world combat. It does not change the default
demo or grant missing character, inventory, combat or map observations.
Once any capture or recovery record exists, reopening that save requires the
option. Omitting it fails startup before listening with
`wanted_recovery_required_for_loaded_state`, including for completed records.
This prevents an old mode from silently reinterpreting the recovery section.

The character must accept a new wanted assignment while genuinely alive at the
held officer site GS100/(1607,2970). Only that successful source acceptance can
capture this policy's trusted return point. Existing accepted assignments and
old downed saves without such a capture remain `wanted_recovery_return_point_unknown`;
there is no historical point import or automatic migration.

After a genuine zero-HP defeat, open the business recovery page from the wanted
combat or business screen. The page shows actual HP, position, task, reputation,
policy and save status. A recovery request sends only the five current revision
fences. The server derives ownership from the authenticated selected character;
HP, destination, currency, task values and rewards are not request parameters.
This first return adapter requires explicitly known no-party travel state and
the owned-NPC interaction domain. Unknown travel or an active party is unavailable;
it does not silently remove team members or invent group resurrection behavior.

Successful recovery executes the source cancellation when the task is still
active or waiting for turn-in, retires the owned encounter without death rewards,
returns real world membership to the captured station in peace mode0, and restores
the explicitly known combat-profile MaxHp. No silver is charged. Prior legitimate
EXP, items and other already applied effects are retained. Source reacceptance
timestamps and player attack deadlines are preserved.

An already cancelled or expired task does not receive another cancellation
punishment. Healthy actors cannot request this as a repeatable heal. Pending
arrival, death, warrant or interrupted source work blocks admission; a recovery
does not erase unfinished legitimate reward work to make itself succeed.

## Failure and restart behavior

The independent recovery journal stores the accepted fences and phases
`Reserved`, `Cancelling`, `Cancelled`, `Cleaned`, `Returned`, and `Completed`.
Isolation is persisted before effects. Old enemy attacks, target requests,
dialogues and competing source drains for that character cannot progress during
a pending recovery.

Source cancellation preserves its actual ordered prefix. A partial or ambiguous
source invocation becomes explicitly blocked; restart does not blindly replay
the reputation penalty or invent completion. A failure before the source
invocation is durably reserved can retry the still-unreserved cancellation.
Once that reservation is durable, even a crash before the first Lua instruction
is ambiguous and remains blocked.
Later NEW cleanup, return and HP phases resume from their persisted evidence.

If HP has already changed but the last save fails, the client displays the actual
full HP with `Saved=false`. It does not show a fictitious rollback. Checkpoint
retry persists the same accepted result and does not apply a second heal. On a
fresh process, the durable phase determines which later NEW effect remains.
Refresh reads and checkpoints state; it never silently resends an uncertain
recovery request.

The journal, aggregate snapshot, actor-data and revision budgets are checked
before source effects. These are NEW storage limits. The shared snapshot keeps
the existing process-reload guarantee: temporary file, flush and same-directory
replacement. No directory-fsync, power-loss or distributed transaction guarantee
is claimed.

## Validation evidence

The real recovery host passed33 scenarios/650 assertions, including all20
actual source-cancellation write-prefix failures, six NEW phase save failures,
separate authenticated OS-process reopen, retained earned effects and return to
play. The final continuation actually reaccepts a new source assignment, captures
a new safe point, travels with the real warrant and makes a new damage strike.

The pinned source computes a one-second reacceptance threshold despite its
five-minute comment/message. Genuine NPC cadence has already exceeded that
threshold by recovery; immediate reacceptance is therefore allowed. A separate
immediate cancellation test proves rejection before one second and eligibility
after advancing only the declared trusted fixture clock. The implementation
retains the actual source timestamp and formula.

Production Godot passed20 live assertions against the actual host: authenticated
selection, source acceptance/travel, NPC damage from the explicitly declared
HP1 fixture to zero, normal double-click-fenced recovery, actual actor-cache
updates, logout/relogin and fresh authenticated process reload. It does not inject
recovery replies, downed state or HP results into the live controller.

The client synthetic protocol results are separately described in
[WantedRecoveryClientAcceptance](../../client/QA/WantedRecoveryClientAcceptance.md).
Those seven suites passed1184 assertions on a clean build. They exercise packet
and navigation races independently of the real-host acceptance above.
Direct authority-unit downed setup is distinct from the real-host tests, whose
positive paths use actual source acceptance, source item travel and NPC damage.
Final authority units passed230 assertions/13 groups on a clean build. This includes
ordinary movement save retry with recovery enabled but no recovery in progress.
A genuinely
admitted and saved whole snapshot occupies5,061,230 bytes, with protected capacity
8,338,030 of8,388,608 bytes. Recovery refuses before effects and preserves both
memory and disk bytes. The separate902-record near1MiB recovery-section fixture
is section-schema-valid only: the existing lifecycle2MiB limit rejects that whole
synthetic aggregate. It proves the defensive section guard, not that this size is
reachable in a currently admitted production save.

Affected opt-out compatibility passed75 scenarios/2012 assertions: business683,
lifecycle464, combat97, warrant269 and ordinary experience499. The default server
also builds cleanly. This pass found and fixed an overly broad dirty-state guard
that had prevented ordinary movement-save retry in old modes. The narrowed guard
retains recovery isolation while preserving existing checkpoint/drain behavior;
the final recovery TCP/Godot runs use that corrected source.
The initial authority127 and intermediate140/223 reports are superseded by230;
they are not added together as independent coverage.

Final report entry points:

- [Authority and capacity](../../tests/WantedRecovery/results/authority.json)
- [Opt-out compatibility](../../tests/WantedRecovery/results/compatibility-final-20261006/summary.json)
- [Actual recovery TCP/Godot manifest and allowlist](../../tests/WantedRecoveryHost/results/recovery-live-evidence.json)
- [Real-host fixture, restart and failure qualifications](../../tests/WantedRecoveryHost/results/VALIDATION.md)

The production Godot checks are scripted and headless. This stage does not claim
manual button/layout acceptance, restoration of missing original UI resources,
new rendered recovery footage, original resurrection semantics or full gameplay
parity. Ordinary navigation, native medicine, manual level-up and original combat
attributes remain independent coverage items.
