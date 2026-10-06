# Wanted lifecycle coordinator

This executable tests the canonical new-host profile, authentic officer menu, acceptance,
cancellation and actual clock-driven timeout. It does not execute the original GS or Lua VM.
The source assembly and ordered-row coverage are independently tested by
`tests/WantedLifecycleSource`.

Run with the repository's .NET 8 SDK and newly built protected Lua library:

```sh
LD_LIBRARY_PATH=/absolute/path/to/wanted-lifecycle-native \
  dotnet run --project tests/WantedLifecycle -- /absolute/path/to/repository
```

## Authority and new-host policies

- `WantedLifecycles` is exclusive with `Wanted` and `WantedTurnIns` for each actor. It owns
  every task key 0 and 1100 through 1115, reputation and complete held inventory. Cash uses
  the existing gameplay actor wallet. No network input can initialize these values.
- A trusted stopped-server import explicitly supplies all 17 task values, access codes,
  36 nonpositive mission slots, calendar offset/observation, player sex, reputation,
  verification observation and inventory. State 0 is idle; explicit trusted existing state 2
  can turn in. Active state 1, assignment objects, targets and trigger imports are rejected.
  This is initialization of known state, not a reconstruction of missing player values.
- Switch 26 is instantiated from the verified source configuration. The source menu owns
  callbacks; opaque menu tokens bind actor generation, profile generation, profile revision,
  actor revision and expiration. Requests cannot name callbacks, targets, maps or RNG draws.
- Every accepted invocation first persists an operation identity and revision. Every host
  mutation/random draw then persists its pending effect before execution and its actual
  result afterward. An interrupted operation is never replayed. The latest receipt is
  bounded and rotates; old requests stay stale, so journal retention does not eventually
  disable otherwise healthy profiles.
- Timer 500 is a real owned registry entry with monotonically allocated handle, registration
  ID, running state, UTC start and UTC deadline. The new policy is exactly 1800 wall seconds,
  including offline time. The server polls and catches up on restart. Dispatch becomes fired
  durably before source execution, so interrupted expiry never repeats its punishment.
  Original tick units, offline behavior and original dispatch order remain unknown.
- Region 600 registers the selected source map and its verified rectangle callback. Only
  an actual authoritative actor map change can dispatch it. Source `CreateKiller` reaches
  `CreateNpc`, which throws an explicit unsupported-world-creation error. It never returns
  a fake NPC index and never retries a fired region. Existing timer and safe officer cancel
  remain available. No spawn, attack, combat, kill or surrender is manufactured.
- Registry lookup of an absent/cancelled resource returns 0; removing 0 is a no-op. These
  are explicit new-host semantics, allowing source timeout/cancel to clean up a known
  partial acceptance. Fired resources retain their historical fired state, while they are
  no longer eligible for dispatch. No equivalence to unknown GS handle semantics is claimed.
- Acceptance has no fee. The real exact five-argument warrant addition can normally fail
  for capacity; source ignores that return and retains the accepted quest. Deletion uses
  the existing explicit new-host held-instance policy. `RawStatus` is never interpreted as
  native `+0x74`, whose original-created warrant provenance remains unresolved.
- A failed idle officer, help, exit or acceptance invocation before task1100 becomes1
  can preserve a bounded, entry-tagged proof of its read/random/task/message-only prefix.
  The classifier permits only each exact entry’s source effects, including failed
  daily-limit/cooldown rejection Talk, initial menu Say and help Talk. A fresh authenticated officer choice may retry from that
  known inactive state; the failed request itself remains consumed. The proof survives
  later menus and is cleared when the fresh attempt succeeds. Active or interrupted
  terminal effects never qualify for this recovery.
- TimeOut and Task_CancelConfirm preserve different original effect orders. Punishment
  subtracts `min(reputation,2)` for nonnegative reputation, and leaves negative values alone.
  A failed cancellation, timeout or turn-in is blocked after its durable effect prefix;
  retries cannot repeat penalties or rewards. Source errors remain source errors.
- Each invocation reserves lifecycle metadata, shared actor scalar growth and the complete
  8 MiB snapshot before changing state. Shared admissions retain 64 actor bytes, 32 KiB of
  lifecycle metadata and 64 KiB of snapshot room per actionable active profile. Timeout
  and confirmed cancellation may spend their own slot; new acceptance allocates a slot
  before source effects. A detached profile projection accounts exactly for retired
  journals and retained failure proofs at their real JSON nesting depths. Other menus
  can refuse when transient room is exhausted while the autonomous timeout retains its
  reserved room. Explicit ready state2 without live resources has no autonomous obligation;
  a fresh turn-in may refuse before effects. Trusted profile admission also keeps its
  existing conservative per-profile import headroom. Replies are checked against the
  actual 65,531-byte frame.

## Focused coverage

The tests cover complete/atomic imports, unknown state, authentic time/map/switch/level gates,
all four draw bounds, selected data, distinct resources, timer-before-fresh-acceptance-time
ordering, actual warrant/no fee, replay/restart, cancel/reaccept, offline expiry and negative
reputation, unsupported world callback, explicit existing-completion turn-in, daily/cooldown
boundaries, full/existing inventory, every acceptance checkpoint failure, interrupted timeout
reservation and reentrant saves. Any counts in a run log refer to assertions in this new host,
not original-server parity.

Latest focused run: **368 assertions passed**, with zero build warnings/errors. See
`results/report.json` for observed source, tested assembly and native-library hashes. The added
regressions cover real rejection Talk checkpoints, failed initial menus/help/exit,
restart, fresh-request recovery, stale old tokens, and retained terminal lockout.

The persisted map-entry seam additionally validates the actual stored receipt object,
actor/profile ownership and generations, monotonic revision bounds, map-domain membership,
and the exact registered region identity. A captured transition can dispatch after the actor
has subsequently left the map; unchanged actor revision must still agree with the entered
map. Expiry takes precedence when already due. Thirteen malformed binding variants are
rejected without mutation, and the genuine captured receipt dispatches only once. Whole-store
receipt retirement and live network delivery are verified separately by the integration owner.
