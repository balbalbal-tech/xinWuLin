# Real live-rabbit earned282 fixture preparation

This is an independent .NET 8 source-only fixture generator. Its source author did
not invoke the SDK, start the Host, or run Godot. Compilation and runtime results
must be established by the coordinating runner. No main candidate or frozen
package was edited.

## What it earns

1. Register a fresh temporary account and create an ordinary male1011 character
   over production loopback TCP. Walk/contact/equip through the complete261–272
   chain, then genuinely kill all three training targets and finish273.
2. At the real martial teacher, use Open/Learn to obtain35 and explicit36.
   The production second lesson retains the first lesson's finite gas10.
3. Complete274–278 with a real owned solo team and accept279. Read the existing
   precommitted five-tail deck **without changing it** to choose five tail-bearing
   rabbits. This is white-box test setup, not player-visible loot knowledge.
4. Use four real basic attacks on the first tail carrier, then real35 casts until
   a natural source hit kills it. Preserve at least two gas. A run with no natural
   skill death inside that budget fails; it never changes RNG, gas, HP or receipts.
   All other tail carriers are genuinely killed and picked up through TCP.
5. Finish279,280,281; start recipe1 and wait for the real crafting scheduler;
   finish282 by consuming its actual product. Five non-tail rabbits remain HP50.
6. Export a level1 checkpoint; perform normal source-cost upgrades and actual
   source2024 timers; export level9 and level10 checkpoints.

All three checkpoints have real35+36 lesson ownership, a source-bearing skill
death receipt under NoviceHunting.Combat/LiveRabbit, completed282, five live rabbits,
and at least two gas. Total earned EXP is2920, because only five rabbits died.
Level10 residual EXP is348, not the all-ten-rabbits fixture's358. The generator
does not perform283 or alter the real headgear bag. The two reserved gas do not
guarantee two future skill kills: the consumer must respect naturally resolved
hits and the remaining finite resources. Basic attacks can create real additional
deaths without gas once allowed by the test scenario.

## Build and run (coordinating runner only)

Choose the SDK executable already used by your existing tests. The default
ProjectReference points at ../quest283-travel-compat-20261009/tree. Override it
with CandidateRoot when composing the final exact candidate elsewhere.

```sh
PREP=/workspace/scratch/82170c2f696a/quest283-live-fixture-prep-20261009
CANDIDATE=/workspace/scratch/82170c2f696a/quest283-travel-compat-20261009/tree
MAPS=/absolute/path/to/the/already-verified/maps
REPORT=/tmp/quest283-live-fixture-report-$(date -u +%Y%m%d-%H%M%S)
EXPORT=/tmp/quest283-live-earned-$(date -u +%Y%m%d-%H%M%S)
umask 077
dotnet build "$PREP/LiveFixturePrep.csproj" -p:CandidateRoot="$CANDIDATE"
dotnet "$PREP/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" \
  "$CANDIDATE" "$MAPS" "$REPORT" "$EXPORT"
```

The resource root supplied as the first runtime argument must be the same
candidate used in the ProjectReference. The report directory must be fresh.
EXPORT must be an absent or empty mode0700 **direct child of /tmp**, not a symlink.
Never select an old user save or a source/package directory. Build intermediates
and ProjectReference outputs follow the coordinating runner's usual SDK isolation
policy; the generator itself never edits candidate source.

## Private output and resumption

For each label earned282-level1, earned-level9, earned-level10:

- LABEL/save/business-world.json: exact committed bytes, mode0600
- LABEL/auth.json: private generated login and character ID, mode0600
- LABEL/fixture.json: private manifest, checksum, finite gas, survivor counts,
  timestampTicks and unixMs, written only after that checkpoint verifies

Compatibility layout:

- quest283-checkpoints/LABEL.json: exact same committed bytes
- quest283-checkpoints/LABEL-manifest.json: existing checkpoint schema plus live
  combat summary fields

Each checkpoint passes the actual bounded BusinessStore cold reader, full
validation, read-only Quest283Admission.PrepareAccept, and an authenticated cold
Host login on a disposable exact-byte clone. The exported checkpoint is not
rewritten by the cold Host. Use the manifest clock for a consumer's initial time,
and derive current revision/session fences through fresh live requests.

Only REPORT/report.json and PASS summaries are suitable for inspection outside
the private fixture directory. Do not print/publish any save, auth, or private
manifest body. A partial run may leave earlier valid checkpoints, but only
exit zero plus the final passed report establishes complete L1/L9/L10 coverage.

## Source provenance and review

- OrdinaryChain.cs and common Program helpers are reused from the existing
  quest283-atomic-v2-20261009 OrdinaryStorageHost source; unused mutable negative
  fault helpers and reflection-only diagnostics were removed.
- Harness.cs is the candidate's LiveRabbitHost framing/clock/Host harness, with
  the unused fault-injection helper removed. OrdinaryCombatEnabled remains true.
- Production client envelopes and the Host are source-linked from CandidateRoot.
- New Journey.cs, Combat.cs and FixtureExport.cs contain this narrower positive
  generator. They use no reflection, synthetic state mutation, direct gameplay
  service calls, import funding, seed resets or manufactured receipts.
- Fake time only advances the Host's TimeProvider; the real asynchronous Host
  lifecycle scheduler performs movement, source impacts, growth and crafting.

Static preparation checks are recorded in source-manifest.json. They are not a
substitute for the coordinating runner's SDK compilation or Host execution.


## Post283 promotion variant
Pass a fifth argument `basic-only` to earn the same complete282 and35/36 graph by five real basic-attack deaths, leaving LiveRabbit promotion absent. It retains five living rabbits and gas10. The compatibility suite then actually finishes283, returns, and performs the first real skill promotion and source-bearing death. This variant is separate from the already-run source-death fixture; no saved profile is transformed. Use the caller-supplied repository root, maps archive, fresh report directory and fresh private `/tmp` export. The private export contract is unchanged.
