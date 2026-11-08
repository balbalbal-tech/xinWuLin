# Guide1267–1269 Host source-binding prerequisite

Depends on `task-guide1267-core-admission-20261108` at `f30cffaa9f2f1e7f7583415df090fbb0915aa50f`.

## Implemented

`server-business/Online/ReviewedGuide1267/NewGuide1267SourceBinding.cs` provides an independent immutable Host-side binding compiler. It closes the three admitted Core definitions against the exact original NPC source artifact, verifies both source roles and identities, and preserves original NPC names/3D positions and the4/2/1 ordinary acceptance pages with their group IDs, line IDs, text and hashes. Placeholders are not expanded and pages are not acknowledged or executed here.

The input is snapshotted, size bounded, SHA-256 pinned before gzip decoding, and decoded under a12MiB bound. It cannot select arbitrary task IDs or substitute coordinates. The deployment remains constrained by the prior Core admission and original prerequisite/reward/landmark pins. The bound identity includes the independent profile, deployment, NPC source identity and complete immutable bound records. Input arrays are never retained.

NPC contact coordinates are static original data, not player position evidence. No player position, root, receipt or quest completion is fabricated. This function deliberately creates no execution capability or session.

## Scope and next step

This is the Host-binding prerequisite requested before independent persistence, not a live task deployment. Normal Host startup, old six-task binding, Store creation/opening, recovery, schemas and client protocol remain unchanged. A new explicitly separated fresh-root contract plus real authoritative movement/transactions is still required. Existing save data must not be imported or migrated implicitly. No old TCP run was repeated and no resource guard was loosened.

## Reproduction

Source the existing cloud toolchain, then use the original120s/1024MiB group/768MiB process guard:

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-host-source-binding/build.log -- dotnet build tests/Guide1267HostBindingReview -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-host-source-binding/run.log -- dotnet tests/Guide1267HostBindingReview/bin/Release/net8.0/Guide1267HostBindingReview.dll "$PWD"
```

The test project includes the actual new Host binding source and references the real complete GenericQuestCore project. It does not reference an old Host DLL, replace dependencies with stubs, build the whole Host/Client, or start Host, TCP, Store or Godot.

## Recorded result

Actual new binding source and complete Core dependency compiled with0 warnings and0 errors.28 assertions passed against the original source review, including exact roles/coordinates/pages, cross-profile refusal, foreign/empty/oversized inputs, target substitution and caller-buffer ownership. Build5.02s, runtime0.50s; original guard reported no bounded failure. The runtime observed95,440KiB peak RSS. No real transaction or cold-store claim is made.
