# Native combat event damage display

This focused .NET check exercises the production event-admission filters used by
the Godot client. Positive `hit` receipts may create a damage number, confirmed
`miss` receipts may create a miss label, and a source-bound 11017 cast receipt
may play its exact `act_d1_m1` clip. Other cast/lifecycle events do not create
damage labels. Sequence, actor and target generations, event timing, clip, and
damage bounds are checked before rendering.

The Godot Main consumes only newer receipts after world entry; retained snapshot
history is reconciliation and is not replayed. Every queued label remains tied
to the same map, zone, actor object and target life. Damage is read from the
authoritative NEW `NativeCombatEvent`; HP deltas never infer a number or alter
game state.

Native 11017 source data records `act_d1_m1` and stages `[0,500,500,0]`; the
current host emits a NEW transport receipt using a 500 ms impact and 1000 ms
action end. The client only starts/seeks the exact source clip for matching
receipts. This does not enable additional skills or claim complete original
combat presentation.

Run with `dotnet run --project tests/NativeCombatEventDisplay`. This checks the
production filter and compiles the full client separately; it does not execute
the Godot UI or establish original BattleTip visual parity.

## Executed validation (2026-11-17)

- The focused filter runner passed all 22 checks.
- `client/Jianxia2.Client.csproj` Debug build succeeded with 0 warnings and 0
  errors.
- Existing real-TCP `tests/NativeCombat` source11017 timing/authority scenario
  passed 90 assertions. This confirms the event field shapes used by the
  client against actual Host receipts; it does not exercise client rendering.
