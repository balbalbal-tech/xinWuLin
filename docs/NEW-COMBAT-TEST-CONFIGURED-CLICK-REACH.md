# NEW configured double-click approach reach

## Actual issue and scope

The previous client planned a stop at .35 projected units and considered .45 in
range, relying on the historical server minimum of .5. Existing NEW `TargetRange`
settings can narrow the server limit to .1. Thus a normal double-click could stop
outside the configured range and send a cast which the server correctly rejected.
This change consumes the actual configured range in the existing planner; it does
not add AI, attack automation, original spell semantics, collision ownership,
new opcodes, damage or skill admission.

## Compatibility is explicit, not silently assumed

- Default and every effective minimum >= .5: `CombatApproachReach` is null, omitted
  from JSON, and Reply remains **V1**. Existing .35/.45 planning and fallback rings
  are unchanged. Tests compare old wire bytes and old/new navigation endpoints.
- Only an explicitly narrowed effective minimum < .5 produces a nonnull hint and
  **Reply V2**. A matching updated client is required. Previous strict clients
  reject the new envelope; this is a deliberate fail-closed boundary, NOT backward
  compatibility with narrow-range settings. Requests, opcodes and skill-stream
  versions remain unchanged.
- New clients require exact pairs: V1/no hint or V2/finite `.1 <= hint < .5`.
  Explicit null field, unknown/duplicate field, invalid number and wrong-version
  combinations are rejected. Null-state error replies remain V1.
- No save fields, migration, configuration/hash changes or capability grants.
  Existing narrow-rule saves retain their exact rules identity; they now require
  the matching V2 client to consume their state. Deploy client/server together.

The Host derives a **conservative minimum** of its existing `TargetRangeLimit`
across currently learned, already `Executable` catalog members. Unknown/passive/
unlearned entries cannot increase admission. An empty set emits no hint and grants
nothing. This is not the selected skill's individual reach: long-reach skills may
be approached more closely than necessary. The actual cast still revalidates its
own range, nav, ownership, skill, costs and revisions on the server.

## Planning and ownership

The hint uses the existing NEW projected-map XZ units, not metres or recovered GS
units. Null uses the exact legacy floats/rings. For a narrow hint, the planner
reserves .05 below it for the maximum arrival distance, then searches three rings
inside that distance with at most 48 candidates. It keeps the existing .10 NEW
center-exclusion disk and complete nav/path/LOS checks. If there is insufficient
safe spacing, automatic double-click approach is explicitly refused with a local
message. This does not alter manual skill casting or widen the server limit.

Already-in-range no-move handling remains historical behavior, including a player
already overlapping the target center. The change does not repair pre-existing
overlap. Every newly planned moving route still checks center clearance on every
segment; there is no target-center fallback or teleport.

`MapLoader` still admits this attack adapter only on client map10008 (NEW combat
map GS105). Pure nav samples on maps25/8 do not create runtime admission there.
The pending click captures the same nullable hint used by planning. Arrival uses
that captured value; a changed hint retires the intent. Dispatch still occurs once,
only after the accepted movement is saved/stopped and the existing cast gate passes.
No uncertain command is retried. Server/client world-sync scope comparisons include
the hint, preventing old omitted rows from being reused under changed planning data.

## Verification boundary

- 52 pure checks: actual learned-rule consumer, default V1 wire parity, old-client
  V2 rejection, new envelope/version/domain/duplicate guards, world-sync cache
  scope, original nav positive narrowed plan, .1 negative, 25 legacy nav endpoint
  parity vectors, real server Q16 endpoint quantization, and stopped arrival to
  one-shot dispatch with policy-change retirement.
- Independent navigation review: 645 assertions over pinned maps25/8/105; moving
  paths retain nav/center clearance. These are algorithm fixtures, not added map
  admission or actual movement gameplay.
- Complete client source compile with Godot SDK (no engine), all 1111 baseline
  source inputs through published27b3 checked by Git blob; independent output/obj
  directories. This precedes the separate cbcdd6b QA-probe publication; final
  combined-root publication verification is a separate record. Shared
  and Host are complete single assemblies, not shadow copies of model classes.
- Final client build retains `NuGetAudit=true`, writable audit/cache locations and
  only NU1900 exempted from warnings-as-errors. It finished with 0 warnings/errors.
  The earlier readonly-cache failure and explicitly audit-disabled diagnostic build
  are separate retained logs, not a claimed audit pass.
- Host component build uses root's explicitly frozen, not-yet-published V18 combined
  source plus this overlay. This is not claimed to be remote-main runtime validation.

No engine, network, cast/damage/RNG, original Lua/GS execution, deployment, user save,
GPU/endurance or pixel testing was performed for this change.

The strong-typed pure fixture accesses internal client classes. Its **complete
verification-client** build adds only `InternalsVisibleTo(Jianxia2.BusinessHost.Tests)`
metadata; the production client project/API is unchanged. Do not mistake that
verification DLL for the distributed client. `VerificationInternals.targets` can
be injected into an isolated full-client build via MSBuild
`CustomAfterMicrosoftCommonTargets` (keep separate output/obj directories).

Run the portable check against matching Host and that verification client:

```sh
dotnet build tools/CombatTestConfiguredClickReach -c Release \
  -p:ConsumerHostDirectory=/absolute/Host/output \
  -p:ConsumerClientDirectory=/absolute/client/output
dotnet tools/CombatTestConfiguredClickReach/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll \
  server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz \
  tools/CombatTestConfiguredClickReach/legacy-wire.json
```
