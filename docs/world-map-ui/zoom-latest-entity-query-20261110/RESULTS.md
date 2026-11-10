# Preserve latest entity query during explicit map zoom

127 native component checks passed across six scenarios: zoom-in, zoom-out and fit, each with awaited TextChanged versus same-frame keyboard typing followed by a physical mouse click on the visible, unclipped zoom button. Every case retains #123 and the exact corresponding spawn result; movement/NPC/portal event counts are zero.

## Reproduced baseline

The original current32-source View closure includes the previously published Enter correction and PointWalk deactivation repair. First attempt built successfully and reached Godot. Starting from #9123, awaited #123 then zoom retained #123. Same-frame native #123 input then visible zoom click had zero TextChanged callbacks immediately after typing; the rebuild reverted to #9123 and its old result. Both actions made zero game requests. The expectation failed. This is not the directory Enter defect: it concerns the local entity query draft through explicit zoom. First source, observation, logs and PE/PDB are preserved.

The candidate adds only current _npcSearch.Text capture at the start of RebuildLocalZoom before the existing rebuild. No query interpretation, filter permission, point walk, coordinate input, route or request dispatch change. The existing center/outline restoration remains. Baseline32 sources were byte-pinned; candidate substitutes only this View, keeping the other31 unchanged. The Probe adds enabled zoom-out/fit to the original two-case matrix rather than weakening it.

## Actual limits

First6.02s/group418604KiB/process258348KiB, no limit trigger. Candidate9.03s/group411156KiB/process260488KiB, cumulative peak2,949,120B; 0 build warnings/errors. Both used original60s/768MiB/512MiB/32MiB and shared runtime.lock, preflight2415919104B/stop2281701376B. Source/asset pins checked before and after, loaded PE/PDB/source identities checked at runtime; final source33 rechecked and lock independently reacquired/released.

This is real Godot component keyboard/mouse/layout geometry behavior, not full Main, OS-level input, pixel acceptance, server/path/teleport or every possible query. The six cases use #123 versus #9123 and a controlled catalog, not all189 playable maps. Counts are not added to prior65/59/100 as a full-client result.

## Replay/publication boundary

Exact tested csproj has absolute cloud source paths.32 original production inputs are frozen under source-basis; the original Probe/project/source pins and failure evidence are retained. After integration, baseline paths no longer point to original View; recreate a separately verified fixture, never overwrite old attempts. Donor original assets/toolchain remain external verified prerequisites. This package is historical evidence, not a portable clean-clone runner.

Whitelist contains only source/test/record text; logs include internal build paths. It excludes PE/PDB, assets, caches, player saves and credentials. Binary identity hashes are included, and actual artifacts remain locally preserved. Production patch application and Git writes belong to the coordinator.
