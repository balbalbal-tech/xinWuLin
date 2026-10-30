# NEW bounded ordinary-monster detours

This is a temporary reconstructed gameplay rule, not recovered original GS AI. The
single authenticated ordinary retaliation target still owns pursuit; no new aggro,
skill, damage, cooldown, healing, or save migration is introduced.

When the next direct movement step is obstructed, the server may request an existing
authoritative navigation path. A retained route has at most64 corners and48m total
length; every point and segment must remain within the existing12m source leash.
The actor moves at most0.4m each200ms tick and never spends the remainder of a tick
across a corner, avoiding a wall-cutting straight chord. Each step is independently
resolved again by authoritative navigation before the existing same-root pose commit.
Native maps keep the original source height. Experimental roads keep their existing
resolved-height rules.

A cache is scoped by map/epoch/instance/target identity/generation/player life and
expected last actor coordinates. Owner displacement greater than0.5m invalidates it.
Replanning is limited to once per1000ms. A blocked invalidated route waits idle until
that budget is available; invalid/no-path/over-budget geometry retires pursuit in
place. Source death, owner death, target replacement and session lifetime retain the
existing disposal/idle rules. Cached routes are not separately saved or migrated.

The1.2m stop requires a navigable line to the owner. This matters when wall-separated
actors are less than1.2m apart: they must route around the wall instead of stopping
forever. Existing retaliation line-of-sight rejection is unchanged. When approaching from outside the contact circle,
the route clips to a visible intersection with the1.2m circle. If pursuit starts
inside that circle but behind a wall, it instead stops at the first visible legal
step endpoint, which can be closer than1.2m (the real near-wall fixture reaches
0.11886m). This is a NEW point-agent rule, not original collision-radius recovery.
A1e-9 geometric epsilon avoids a microscopic residual movement at an exact
floating-point circle intersection. Near stationary heading follows the already
published authoritative turning rule.

## Validation status

Pure policy76 checks passed, including all cache scope fields, pose drift, duplicate
zero-length corners and independent path length/corner limits. A first pure run exposed the microscopic contact residual
and is preserved as a failure. Real map1 navigation candidates independently validate
both a4m blocked direct line with a7.6076m detour and a1.19m near-wall direct line with
a2.2331m detour. Real helper/native checks and actual Host results are recorded in the
final evidence receipt; no Windows or full-map visual acceptance is implied.


## Completed reconstructed runtime checks

Full Host forced Rebuild passed with0 warnings/errors in160.56 seconds. Final helper
real-native probes, maintained separately, prove both blocked candidates and cache
boundaries. The repository-relative policy wrapper actually runs76 checks; the
repository-relative Host test wrapper builds with0 warnings/errors (15.30 seconds).

The first near-wall TCP fixture reached visible contact but failed a sample-count
assertion because recording began only after awaiting owner movement, omitting two
pursuit steps. Independent navigation also showed source-to-final was directly
visible in that run. It is retained as failed exploratory evidence, not claimed as
a successful detour test, and no production behavior was changed to make it pass.

The final far-map1 TCP test records before issuing the owner's escape. It passed19
checks in30.09 seconds: source-to-final is itself blocked, the actual trajectory is
non-collinear and visits navigation corners, every step is legal and<=0.4m, the
maximum leash radius is4.655203m, and the final point is visible at1.2m. Monster HP75,
generation1 and source Y remain unchanged, and the wire endpoint equals the durable
same-root pose. Stable death/reconnect/revive lifecycle28 also passed in14.04 seconds.

Causal control uses the byte-identical final wire Program with the pre-detour,
near-facing Host source snapshot. It stops idle1.731569m from the stationary owner
and fails the same20-second post-escape reach condition (exit134,46.38 seconds).
The control and treatment configurations match all118 files; only two gameplay
source paths differ (new route helper and its Session consumer). Each execution's86
DLL dependencies match its respective separately rebuilt Host. Separate debug build
identities mean this is not a claim that only one binary file differs bytewise.

No Main animation, Windows launcher, multiplayer combat or all-map acceptance is
inferred. The1.19m near-wall component scenario may stop closer than1.2m after first
legal visibility, as explained above; no original collision radius was synthesized.
