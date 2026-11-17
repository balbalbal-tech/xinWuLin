# GS42 missile 55: current-source trace and safe stopping point

This follow-up records a current-main trace of the original missile fields and
the repository's matching initialization/movement slices. It does not change
skill behavior or claim that the current NEW Wuying three-impact contract is
the original missile implementation.

## Original GS facts

The source is pinned to `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.
The local originals are byte-pinned in
`docs/active-skill/gs35-source/source-manifest.json`:

- `settings/skill/skills.txt`: 470245 bytes, blob
  `965d2b04a914b5aa486dfa7ddb920beb4487b56d`, SHA256
  `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`.
- `settings/skill/missles.txt`: 23463 bytes, blob
  `d25c89285a1a86bfbe222ca75333d10b6f28d59d`, SHA256
  `1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870`.

Decoded source rows show GS42→188, GS188→189, and `MissleID=55` for 42,
188, and 189. Their raw `MissileWaitTime` values are 5, 3, and 3 respectively.
The earlier pinned missile-row audit records that template 55 has Type 0,
LifeTime 2, Height 60, Speed 0, MoveKind 0, collision and damage W/H of 9/9,
and AutoExplode 1. `ZSpeed`, `ZAcceleration`, `Param1`, `Param2`, and
`DamageNumLimit` are empty strings. The original GS42 L1 script sets
`skill_missle_num=3`.

These are source values only. No native unit conversion for `MissileWaitTime`
or `LifeTime` is established here. The empty `DamageNumLimit` row does not
provide a numeric limit or establish the runtime default. The root's three
missiles are not evidence for three NEW ordinal damage events.

## What current code proves

- `components/MissileCreationSlice/MissileInitializationPrefix.cs` reproduces
  two bounded native field-selection prefixes after allocation and slot
  resolution. It chooses template DWORDs or `Virtual20` values according to
  supplied skill-byte flags. The first prefix stops at `6a4d55`, before the
  later caster-attribute operation. It is not a loader for table row 55 and
  does not establish which source columns/defaults populate the remaining
  runtime fields.
- `components/MissileMoveSubstep/MissileMoveSubstep.cs` models supplied
  observations for the `e250ba..e2523c` movement branch. Type 2 bypasses the
  terrain/collision observation branch. Other types require terrain
  observation; a nonzero collision-check argument requires a collision result,
  and a missing result stops at `CollisionUnknown`. This component invokes no
  terrain or collision query and commits no position or damage. There is no
  verified mapping here from the GS55 table's Type 0 to the runtime
  `Template20` value or collision-check argument.
- `server-business/Online/ActiveSkills/StationaryMissileLifecycle.cs` returns
  `ProbeCollision` under an accepted-Core frame clock. It does not perform a
  collision test, select a target, or settle damage. The Wuying v2 scheduler
  remains its documented 0/300/600 ms single-target ordinal policy; those
  values are not derived from the GS missile-wait fields.

## Test result and limits

Ran the existing `tests/MissileMoveSubstep` project against current main:

```text
checks=82183, passed=true
scope=explicit-observation move-substep, no runtime calls
```

This verifies only the supplied-observation movement helper and its branch
arithmetic. It does not test missile 55, an original template loader, a real
collision callback, target selection, a hit limit, or Wuying host behavior.

## Delivery decision

No safe gameplay patch is supported by the available closure. Turning these
source fields into projectile timing, collision hits, or a per-cast target cap
would require missing template/default semantics and a proved Wuying call path.
The current Wuying v2 contract is deliberately single-target; replacing its
three ordinal meanings would require a separate versioned contract and its own
authoritative replay/HP/resource integration. No admission, identity, capture,
or existing security gate was changed in this review.

The next evidence needed before an original missile implementation is a
byte-pinned template reader plus the exact writer/default path for the blank
`DamageNumLimit` field, followed by a demonstrated Wuying call path to the
allocation and collision consumer. Until then, keep the existing NEW policy
clearly labeled and do not infer original hit counts from the blank field or
the missile-row dimensions.
