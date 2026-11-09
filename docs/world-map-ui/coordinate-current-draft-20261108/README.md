# NEW: fill coordinate draft from current position

Independent branch `cloud/map-coordinate-current-draft-20261108`, based on main
`b40e2c87871573553ad2340f415fc12a3b67d7a2`. No dependency on unpublished
exact-ID search, the entity-distance preview, or minimap branches. No merge to main.

The current map's existing coordinate row now has **填入当前位置**. This is a NEW
convenience, not a recovered original control. It fills editable X/Z with the
latest client-presented position when clicked. It does not send a walk request,
copy to the system clipboard, or track the player continuously. The player can
edit the values and must separately activate **前往坐标**. Existing server pathing
and rejection rules remain unchanged. No maps, profiles or travel permissions open.

The control uses the existing visible/detail/map/owner-epoch/generation guards.
Unknown, nonfinite, out-of-bounds and parser-limit-exceeding coordinates disable
it and are checked again on activation. It clears any armed movement activation.
Round-trip invariant numeric formatting avoids rounding an original-map boundary
outward (and avoids locale comma separators). Input remains within MaxLength=32.

## Verification

- 1,926 pure C# assertions passed over all 173 original map calibrations: exact
  lower/upper edges, centers, culture, wrong map, missing/invalid coordinates,
  broken calibration and parser limits.
- Eight static binding assertions passed: owner/visibility guard use, clearing
  armed request, draft/control update, disabled state and no dispatch in handler.
- Actual complete map View partials and their real source UI dependency closure
  compiled against Godot 4.6.3: zero warnings and zero errors. No source stubs.
- `git diff --check` passed.
- No full Client/server build, engine execution, interactive input/lifecycle or
  pixel QA was performed. The static checks do not simulate Godot signals. The
  previously failed full build was not retried. Engine QA remains pending the
  verified existing shared runtime lock. This is not full-game acceptance.

Both C# commands used the unchanged existing `tests/qa/active-click-current/run_bounded.py`
with timeout 120s, total 2048MiB, per-process 1536MiB, sequential execution.
Pure tests took 3.01s with peak group RSS 287080KiB; View compile took 3.77s with
peak group RSS 412192KiB. Guard logs/results are adjacent. Disk remained >2GiB free.

Commands (after sourcing cloud toolchain env.sh and setting its XDG_DATA_HOME):

```
dotnet run --project tests/WorldMapCoordinateDraft/WorldMapCoordinateDraft.csproj -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet build tests/WorldMapCoordinateDraft/ViewCompile/ViewCompile.csproj -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WorldMapCoordinateDraft/check_binding.py
```

Integration touches only `ConfiguredWorldMapView.CoordinateWalk.cs` plus a new
helper and isolated tests/docs. Existing map branches touching other View partials
have no intentional overlap; integration still needs actual combined review/tests.
