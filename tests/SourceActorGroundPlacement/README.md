# Source-ground parent-local placement contract

This opt-in production contract resolves source XYZ through the existing
SourceGroundSampler, adds the original actor presentation compensation (+0.29),
reflects source Z, then converts map-local -> world -> actor-parent-local.
ActorView.UpdateState consumes parent-local Position. Network coordinates,
navigation, movement and server contact are never modified.

MapLoader.BindActorGroundPlacement captures the sampler already admitted by
MapLoader's complete bundle-identity validation and its current map ID. Replacing
or unloading that sampler invalidates the binding even for a same-ID reload.
The existing authenticated connection/map-epoch owner must supply ownerCurrent;
no new epoch counter or externally supplied integer is treated as authority.
TreeExiting of either node irreversibly retires the binding, including removal
and reattachment without an intervening query. An observed false or throwing
owner check also retires it. Missing ground, nonfinite coordinates, singular
transforms and foreign viewports produce no grounded-position fallback.

This API is opt-in. It does not change existing MapLoader.RenderActorPosition,
mount the NPC guide adapter, or claim ordinary-world terrain integration.

## Verification boundary

The lightweight native fixture source-links the actual production core and
SourceGroundSampler, references one existing Jianxia2.Shared assembly, and reads
the real 10001_wulingmeng ground.json.gz from the task worktree. That export is
an original mesh collider with Y=0, not a generated navigation plane. Its source
scene hash is cce9df58b6824c7305b8d8481e316a09abb768b16a4e1a4755cebb6ab84e2f43.
The original source query is Y+1 down by ten units, with the existing layer,
trigger and backface policy retained.

The fixture exercises actual Godot Node3D transforms, translated/rotated/
nonuniformly-scaled parents, owner retirement, removal/reattachment, missing
source ground, ray distance, invalid coordinates, singular parents, and
foreign viewports. The owner predicate is a test fixture, not a TLS epoch.
The MapLoader bridge is statically reviewed only: full map rendering, actual
same-ID MapLoader reload, real TLS epoch delivery, NPC Actor/input integration,
and full Client build are NOT validated by this fixture.

prepare.py records exact source/assembly/ground hashes without copying map art.
Run only under the established shared runtime.lock and original 120-second,
1024-MiB-group/768-MiB-process guard. Start with at least 2.25 GiB free, retain
at least 2 GiB, and limit generated stage output to 12 MiB. This test is not a
retry of the stopped login scene or frozen four-leg map target.

## Final result (2026-11-09)

19 checks passed cleanly in the final run: build 0 warnings/0 errors, no engine
ERROR lines. Original guard: 3.76 seconds, group peak 313608 KiB, process peak
165604 KiB, no bounded failure. Both stages together remain below the 12 MiB
output budget, and post-run free space remains above 2 GiB. See evidence/ for
exact source/dependency hashes, final project and guard receipts.

Earlier attempts are retained, not counted as successful coverage: r1 failed
before Probe when Godot's default user directory was unwritable; r2 had 18
passing assertions but exposed signal-disconnect errors on rejected construction;
r3 failed compilation because a preserved Probe source was included by the
SDK default glob. The final candidate tracks actual signal subscriptions,
subscribes once when map equals parent, uses explicit compile inputs, and sets
all Godot XDG data/config/cache paths inside the writable test stage. The runner
rejects native ERROR lines even when the engine returns exit 0.
