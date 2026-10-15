# Metric Ready admission candidate

Changes only `server-business/Online/BusinessServer.MobileBootstrap.cs` plus the new `tests/MobileReadySubjectAdmission` project. Baseline: official11fb79e36a8a93d9b67dce8cda0c5dc866859d24; later client-only changes do not enter this Host closure. See FINAL_REPORT.md for the actual pre-Ready18-tick/save reproduction and fixed result.

From an authorized full checkout, build `tests/MobileReadySubjectAdmission/MobileReadySubjectAdmission.csproj` with .NET8, Debug/Release, one MSBuild node, node reuse and shared compilation disabled. Run the resulting Jianxia2.BusinessHost.Tests.dll with repository root, verified maps_s.pak path and a fresh absolute output directory. Native business Lua must be provisioned through the repository's existing verified setup. No originalGS executable runs.

The optional test-only argument `--baseline-proof` runs the unchanged real TCP/Breathe proof and expects the old eager-admission behavior; use it only against the official preimage. It is not a network/profile option. The candidate keeps a separate baseline-source tree and historical v1 test bytes. The final v2 test adds only a post-baseline-return immediate rollback observation, so the reproduction branch itself is unchanged.

Publish overlay contains three code/project files and necessary reports, logs and input/binary metadata. Local retained dependencies and binaries are not duplicated into the repository. Final independent review and publication remain coordinator-owned. No new82 producer, fullReady/occupancy completion, multiplayer topology, lockstep, task migration or combat behavior is claimed.
