# Independent numeric animation oracle fixture

`curves.json` is pinned by the verifier to SHA256 `4e467e6d96aa2a161992912d3bb3b15b8465fd58436c856c10d1ce3dc26a0132`.

- Hero:123 original act_k1_m1 tracks /41 paths, original Hermite tangent interpolation, Unity→Godot position Z reflection, rotation(-X,-Y,Z,W) normalized. No attack alias substituted. Exact source key tail1.0666667 retained.
- Wulai: original hit_181/die_267 each120 tracks; actual imported glTF retains99 tracks/33 paths, explicitly missing7 Nub paths/21 tracks. Each retained30fps key independently matches original Hermite + reflection within1.35e-7. Runtime comparison uses glTF LINEAR vectors/shortest quaternion SLERP, not an assertion that all original120 tracks are played.
- Three original Unity `.anim` files are retained and hash checked. Runtime oracle is Python standard-library only plus the QA's pinned combat replay/health/redaction helpers. Offline regeneration uses PyYAML and pinned workspace glTF/bin.
- Fixed tolerances: vector components1e-4; quaternion sign-invariant L2 2e-4; quaternion norm squared within1e-3. No frame/time offset tolerance. Real sampler Age or AnimationPlayer current time is used.
- Source/meta fields correlate actual poses to a committed server result and complete210-row HP snapshot; they never substitute for numeric Skeleton/Node P/R/S. Each11 non-cancelled attack needs at least2 actual active poses separated by40ms for both hero and target; the deliberate ninth committed attack's delayed receipt must not animate after M cancellation.
- The21 pure positive/mutation tests are synthetic expected poses over prior genuine wire, NOT engine or GPU evidence. Actual run reporting must call `verify(report, wire_rows)` on captured public skeleton/node reads.

The generator and this fixture do not change product assets, HP, gameplay state, or original combat timing. No engine/listener is started by this review.
