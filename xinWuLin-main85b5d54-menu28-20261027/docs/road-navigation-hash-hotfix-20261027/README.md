# NEW road artifact formatting hotfix

Deploy only `overlay/shared/New_ConfiguredWorldRoadNavigationAdapter.cs` to repository `shared/New_ConfiguredWorldRoadNavigationAdapter.cs`.

- Base source: `new-world-all31-integrated-host-20261026/build/shared/src/New_ConfiguredWorldRoadNavigationAdapter.cs`
- Base Git blob (computed from the unchanged source bytes): `34fb4a9d0b37c9a4fdb02144eea903f5129d2758`
- Base SHA256: `6337da0ce41eafba9d6c53fe1976536643e4a29975e1759934b70f3d497d2be5`
- Overlay SHA256: `bad998bdf64b432d479d4e95102dafe661614dc377f470fa188d900c360ad51c`

Removed only the adapter's raw JSON byte SHA256 comparison (`road_artifact_pin`). Owned snapshot and 1..2 MiB budget remain. All registered map/profile/source revision, source metadata, duplicate-property, geometry, finite-coordinate, matrix, entry and point-agent validations remain. Registry ArtifactSha256 metadata remains required by ValidateSelection; it is no longer compared to raw JSON formatting.

Inspected `NewRegisteredRoadNavigation.LoadRegisteredCandidate`: no second raw JSON checksum exists. Its two SHA256 checks are on decoded numeric matrix and geometry binary values, unaffected by JSON whitespace, and remain intact. Inspected `build/server/src/New_ConfiguredWorldCatalog.cs`: the road branch calls this adapter directly; the separate native-navigation byte checksum and catalog identity hashing remain unchanged. No authentication/token/other-module checks were changed.

Regression uses actual registered 168/170 JSON and real adapter, policy, registry and loader sources (no mocks, no Host or Godot execution). Includes LF/CRLF/compact-plus-whitespace loads; entry containment; rejected map/profile/revision/entry, NaN, overflowing numeric entry, duplicate JSON properties, changed geometry/matrix, schema and byte budgets. See `tests/results.txt`.

Run from workspace root:

```sh
DOTNET_ROOT=$PWD/recovery-20261024/sdk DOTNET_CLI_HOME=/tmp/road-hotfix-dotnet DOTNET_NOLOGO=1 ./recovery-20261024/sdk/dotnet run --project road-navigation-hash-hotfix-20261027/tests/RoadHashRegression.csproj --configuration Release
```

This verifies formatting tolerance, not the actual reason the user's file bytes differed. Frozen build sources were not edited. Full Host/Client/Windows runtime was not executed by this patch task.
