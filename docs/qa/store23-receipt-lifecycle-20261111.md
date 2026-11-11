# Store23 pickup receipt lifecycle QA — 2026-11-11

Scope: two additive sources in the All31ManualLevelAggregate Store assembly and
the independently runnable `tests/OrdinaryGroundPickupObservation` project. Existing
Store23 policy, schema/manifest, schema14/22 identities, portable replay project and
Host/UI routes remain unchanged. No player-facing integration is claimed.

## Verified batch

- All10 libraries, new entry and external verifier were freshly compiled as12
  separate assemblies. Actual PE/PDB/MVID/source/resource/dependency verification
  covered378 sources and15 public resources.13 stages exited0; two existing CS9236
  information messages remain. This is not a complete MSBuild/default-analyzer pass.
- The separate runtime passed14 exact argument/path/input negatives and one actual
  Store/Core fixture. It used5 real attacks, including one legal miss, and29 budget
  events (one startup plus14 before/after pairs).51 named checks completed.
- Primary11/foreign2 commits were independently verified. Revision6 binds death
  and offer; revision7 binds pickup receipt and the single31827 inventory increase.
  Revision8 is real player death,9 is warm dead-map Resume in the same open Store,
  lease and combat instance, and10 is real Revive. Foreign inventory/offers stay empty.
- Actual receipt recovery closes the lost-reply case; NotObserved never clears
  Unknown. Older observations cannot roll back confirmation. Same-life dead reads
  work; cached observations after epoch/new-life/owner retirement are rejected.
  Explicit retirement is sticky and does not turn an unresolved write into rejection.
- Runtime elapsed10.58s; final output2,297,856B; largest business file175,854B;
  peak sampled RSS283,856,896B. No overage was observed. Input/SDK postflight matched,
  final process scans were empty, and the shared execution lock was released.

## Boundaries

Historical confirmation is not current session authority. The external loaded
identity check and positive fixture ran in different processes. Cold Open only
verified history and rejected the old ticket; no cold owner Bind/Resume was tested.
Real I/O faults were not injected. New-life rejection includes the production-required
prior new epoch, rather than isolating only a life field. No Host, wire, UI, reconnect,
concurrent transport, Windows runtime, or capacity128/4096 stress was validated.

The temporary deterministic map3/prototype1184 -> one arrowhead31827 rule remains
NEW behavior, not an original drop rate/table. Training1009 and quest claims stay
separate. Finite capacity and failure boundaries remain unchanged. The60s/16MiB
window,256KiB business-file observations and RSS sampling are not kernel quotas or
hard write prevention; there is no synchronous ACK gate. Failures preserve roots.

The new project's README gives repository-relative build/run commands and exact
input-byte requirements; ordinary MSBuild commands themselves remain untested.

Evidence SHA256:
- Build result: `3934dc72f07e4ff76216e75300c2b8edf58df88735074009fcbc4f60784a780d`
- Build receipt: `440f30e691af29b5f4c231c4e5fcdb895bb5ac09355247b4c130cd508e64d12a`
- Runtime result: `2289fe9490af5702fe9121784e2cc231e1b8180541b25251d129ff9e0bd51f8b`
- Runtime matrix: `62f9c50de0a627edb3b662b9a706e4ec6b3f466d290da10cc54e79f215db62a9`
