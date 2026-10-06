# NEW shared snapshot admission

The online owner still reads and writes at most 8 MiB. Independent section limits
do not establish that limit: actors, histories, training and wanted state coexist
in the same snapshot. A source effect must not discover aggregate exhaustion only
when its subsequent save fails.

`OnlineSnapshotCapacity` checks the real indented combined serialization before
an effectful entry. It retains, for every actionable canonical assignment, one
future terminal invocation: 64 KiB of whole-snapshot space and 64 actor bytes.
The lifecycle service also retains 32 KiB in its own section for each such owner.
An assignment is actionable while it is not recovery-fenced and task 1100 is 1,
timer 500 is running, or region 600 is registered. Idle and completed imported
profiles have no autonomous callback reservation.

Acceptance must admit both its current invocation and its newly active future
reservation. Timeout and confirmed cancellation can spend their own reservation;
they still preserve every other owner's reservation. Their fail-stop fence is
set before source execution, so failure cannot authorize a second attempt at the
same terminal operation. Replacing a lifecycle receipt uses the exact projected
journal/recovery-proof size, including its nesting indentation.

Other admitted growth is bounded as follows:

- NPC entries: 256 KiB, covering eight events of at most 24 KiB each, extra
  indentation, the existing 512-byte actor allowance and bounded scalar growth
- Trusted movement: 4 KiB, including its actual position event and pending
  map-entry receipt
- Legacy wanted dialogue and turn-in: 64 KiB each, including their existing
  32-KiB invocation allowance and nesting/shared scalar growth
- Account registration: 1 KiB
- Training: the exact proposed combined serialization, before checkpointing
- Stopped imports: the exact proposed combined serialization, before replacement

The production NPC owner checks shared capacity after any required safe history
archive, so a rotation that frees room can proceed. The standalone NPC constructor
keeps its prior optional-host behavior. Training remains its existing staged NEW
transaction: rejecting a proposal does not alter its durable state. A shrinking
training proposal may reduce an existing capacity deficit. No original source
effect is rolled back, replayed, simulated or reordered by this policy.

This conservative admission policy can refuse new dialogue/menu work even when
its particular successful output would be smaller than the reserved upper bound.
An existing timeout retains its own slot after unrelated admitted work; a fresh
cancellation menu may need additional transient room, while confirmed cancellation
can spend its owner's terminal slot. Previously created crowded saves remain
readable within the old 8-MiB cap, but an already deficient old snapshot is not
claimed to contain reservations that were never enforced. Safe history rotation
and shrinking staged operations remain available to reduce that deficit.

The final writer limit remains a corruption/bug guard. It is not the admission
mechanism, and failed physical writes still retain the accepted source prefix and
existing retry/fail-stop behavior.
