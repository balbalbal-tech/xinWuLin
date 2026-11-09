# Explicit map source contract file loading

Depends on `62c7359e66004941e7cc0d8fdd1aea4477584447`. No merge or activation.

`NewConfiguredMapSourceContracts.Load(absolutePath)` is the shared bounded, immutable file snapshot for either process. It uses the same strict parser as the in-memory contract, caps input at 16 KiB, rejects relative paths and trailing growth, and never discovers a sidecar automatically. Missing or malformed selections fail closed.

`NewConfiguredWorldCatalog.LoadWithSourceContracts(configurationPath, mapsDirectory, sourceContractsPath)` is a separately named server library API. It uses existing bounded configuration/navigation reads and the previous explicit source contract compiler. The default `Load` is unchanged. A disabled 518 remains disabled and does not require or read a 518 navigation file.

## Startup audit and next integration boundary

The server's current `New_ConfiguredWorldEntry.cs` startup calls legacy `Load`, with semantic identity selected by the All31 registry option. Client `New_ConfiguredWorldClientInputs.cs` computes the semantic catalog and navigation identities only in All31 mode; its other route uses the original configuration byte hash. Neither launch path currently loads the new contract. Do not attach a server-only option: it would cause a catalog identity mismatch with the client.

A future dedicated native-map launch profile must select the same shared contract on both peers, bind the same semantic catalog identity, validate the resource set and include selection identity in persistence compatibility. It must remain separate from the 31-map combat registry and its population assumptions. This commit deliberately provides the bounded file boundary rather than a one-sided CLI switch. No production configuration, admission policy, save format, account, or transport is changed.

## Validation

The actual catalog and shared contract source are compiled in the existing focused test harness. The file integration test creates a fresh owned temporary directory with only map1 navigation, a two-row configuration retaining disabled518, and a source selection. It checks memory/file identity agreement, shared client-side selection identity, unchanged legacy behavior in the presence of an adjacent selection, disabled-map rejection, relative paths, missing/empty/oversize/malformed contracts, and snapshot stability after file replacement. Existing provenance and entry mutation cases plus previous production-gate regressions remain enabled.

No Host, full Client, Godot, network listener, player save or visual acceptance is involved. 518 is not open; original travel eligibility remains unproved. The earlier display permission blocker is unchanged.

Result: 60 contract checks (19 added file checks) plus 11 prior catalog boundary checks passed. Both builds reported 0 warnings and 0 errors. Unchanged guard: 7.03 seconds, group RSS 318800 KiB, single RSS 166596 KiB, no bounded failure. Full project build and visual acceptance were not run.
