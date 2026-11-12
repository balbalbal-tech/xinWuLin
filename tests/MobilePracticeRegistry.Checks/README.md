# Mobile practice registry backing regression

This test normally constructs the real `NewMobileRuntimeRegistry` and uses the production navigation decoder. It covers registration, retirement, address reuse, token/link isolation, generation/session inputs and invalid positions/resources. It does not authenticate a network Peer or validate the Host learning-receipt adapter.

## Run from the repository root

Requires the .NET 8 SDK and the repository's project sources/resources:

```sh
dotnet run --project tests/MobilePracticeRegistry.Checks -- --navigation client/assets/maps/10025_quanzhou/navigation.json.gz
```

The ordinary MSBuild command above has **not** been run for this delivery. The controlled regression compiled this exact Program with direct csc, reused 48 byte-pinned implementation libraries, and verified their source/PDB/resource and loaded identities. The test project uses ordinary ProjectReferences to WalkStep, MobileMetric and Shared; it does not depend on a private launcher or absolute workstation path.

The navigation input must be exactly 77,338 bytes, SHA-256 `ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293`. Length and hash are checked before parsing or registry construction. A recompressed or otherwise changed file is rejected, even if it describes equivalent geometry.

Successful execution writes one JSON object containing `success: true`, `checks: 55` and 55 unique labels. Exceptions or assertion failures return exit code 1. **Program enforces assertion results and label uniqueness, but not a fixed final count of 55.** The recorded run used an additional external acceptance check for the exact count and label set; this package does not install that external guard. Check the reported count when running it directly.

## Important negative result

A new handle can retain repeated positive caller generation/session values after retirement. The registry does not authenticate these business values. A reused backing address is not the old identity: the slot generation and backing lifetimes change, and old handles/tokens cannot authorize the replacement. Host connection and saved-owner checks remain necessary.

No Host controller, Store, socket, UI, skill dispatch or Lua execution is performed. Actual initialization reads Shared map configuration and the three finite embedded skill catalog tables. Dependency code includes native/Lua-related classes, but this fixture does not construct or dispatch those paths. Registries are disposed on every path, and teardown errors fail the test. No business save root is created.

See [the scoped QA result](../../docs/qa/mobile-practice-registry-20261112.md) for the accepted run and its limits.
