# Actual TCP kills, turn-in and cold Store recovery

This pass closes a verification gap, not a newly demonstrated production defect.
It adds a reusable real-Store cold-open regression and records a successful run
of the existing unmodified TCP task chain. No production rules were changed.

## Observed gameplay chain

The unchanged `NormalGenericKillWireSmoke/Program.cs` ran against the matching
formal Host Release DLLs on loopback TCP with absent fresh fixture directories:

- Default fresh Career1 source eligibility was rejected; no qualification bypass.
- Career2 completed source1204 via actual NPC capability, original condition pages
  and exact final ACK, then submitted once for70 experience.
- Source1205 prerequisite/Accept succeeded without an acceptance reward.
- Twelve actual cooldown-respecting attacks produced three durable source1087
  deaths and server credited3/3. Natural player death and normal revive occurred.
- Explicit source NPC Submit granted the original200 reward, total270. Replayed
  old Submit was rejected without duplicate reward.

All45 TCP checks passed. This uses actual Host packets, combat and Store APIs,
not injected success replies or fabricated HP/kill/XP events. It is not Godot Main
or recent client-component integration evidence. The existing test opts into its
isolated native-navigation catalog and trusted fresh test creation policy.

## New cold-open regression

After the TCP process exited, `NormalGenericKillColdRecovery` independently opened
its completed career2 Store twice using the ordinary production save API.21
checks passed: both task/source identities and completion phases, Talk1/1 and
Kill3/3, three distinct post-accept source deaths, exactly two unique source/instance
bound70/200 receipts, and persisted earned/available270. The second independent
open preserved root hash, revision, character and receipt identities.

The test rejects missing fixture directories before opening, never calls a create,
repair, migration, reward or mutation API, and does not print/read authentication
secrets itself. The production save API performs its ordinary validated load.
This is clean cold recovery, not process-crash/fault-window injection.

## Build and resource evidence (cloud Linux, 2026-11-08)

- The successful formal Host Release output's86 DLL hashes were rechecked against
  the preceding8384-file dependency audit with no differences. The original TCP
  source matches that build tree. Host/server/shared/runtime/config inputs remain
  unchanged from base b40e2c8. See input-verification.json and the linked prior
  `../task-store-continuity-verification/dependency-match.json` audit.
- Only the TCP test source and new cold test source were compiled against those
  DLLs. **Host was not rebuilt.** Both builds passed with zero warnings/errors.
- The unchanged existing run_bounded.py and Store limits were retained:
  build120seconds, run180seconds, total1024MiB, process768MiB, existing .NET heap cap.
  All four executions exited0 with no bounded_failure.
- TCP build3.52s, group peak339608KiB. TCP run91.99s, peak584528KiB.
- Cold build3.26s, group peak326700KiB. Cold run8.02s, peak499964KiB.
-32GB remained free. No stopped/denied resource operation was retried, no full
  Client build ran, and no user save was used. Runtime logs delivered here contain
  the PASS evidence; fixture tokens and private save files are not committed.

Reproduce the TCP suite per its existing README, with an isolated test-only project
referencing the verified Host DLLs if avoiding a Host rebuild. Then follow
`tests/NormalGenericKillColdRecovery/README.md`. The result JSON files preserve the
exact bounded commands. Stop on guard failure rather than changing limits.

Branch stacks on `task-store-continuity-verification-20261108` at
`f42439b877cce868cad7b80aae60df3d6fe41d87`, not directly on main.
