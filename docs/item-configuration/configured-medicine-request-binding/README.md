# Configured medicine: request-to-proposal definition binding

## Concrete bug and minimal repair

The shipping configured-supply handler first compared request.DefinitionSha256 with Active(A), then StageConfiguredSupply separately captured Active(B) without receiving the expected definition. A policy change between reads could therefore create a self-consistent B receipt under an A request hash. Final archive validation would validate B, not prove it matched the requested A definition.

This packet changes only three explicit production files. The sole shipping StageConfiguredSupply call now passes request.DefinitionSha256. The internal Stage signature requires that argument (nullable to match the request field, but NO optional/default value). After its existing single Active read, a pure guard compares descriptor.Execution.DefinitionSha256 using the same exact string inequality as the existing handler. Mismatch/null/empty/case change fail with existing configured_medicine_supply_definition. The same captured descriptor then drives capacity, wire/receipt construction and saved metadata. No second read is added.

## Order and compatibility

Whole-source C# scanning found one Stage definition and one call; both are updated. Existing durable replay is still before enabled, operation, availability, revision, clock, free-slot and new profile checks. All preexisting gates remain in their prior order. The new guard is after Active capture and before capacity, NextRevisions, instance computation, wire allocation, receipt construction or inventory mutation. Inverse editing the signature and guard restores the exact prior Stage file.

Stable valid profiles produce the same fields, hashes, quantities, receipts, wire messages and persisted schemas; no config or capability policy is changed. Only the request/profile switch window now fails closed instead of silently issuing a different definition. DefinitionSha256 is the requested definition digest, distinct from the requestHash used for replay. Durable replay still returns the stored receipt rather than reinterpreting current Active configuration.

This does NOT promise atomic hot reload of all files/indexes, freeze Enabled across a transaction, or synchronize separate requests. It binds this proposal's already-captured descriptor to the requested definition. Source-loading failures and existing archive validation remain unchanged; no fallback is introduced.

## Evidence and limits

check/Program.cs compiles the new pure guard against copied production binaries, not the complete edited server partials. It uses two valid synthetic policy descriptors over pinned original source tuple1/0/422, proves exact match acceptance, four mismatch forms rejected, A captured while B is current remains A, and JSON roundtrip equality. No StageConfiguredSupply, grant, state mutation, persisted user save, original GS/Lua or gameplay was invoked. Full integrated Host compile is parent-owned.

manifest.json contains only the two edited files and one new guard with exact hashes. Exact original preimages are retained locally in check/preimage-*.cs (excluded from compilation using EnableDefaultCompileItems=false). change.diff and static-proof.json distinguish source-order evidence from executed guard tests. No shared-source/Git writes and no ActiveSkills modifications occurred. Do not publish local stablehost/bin/obj/SDK data.

## Reusable component checker (not actual-Host runtime evidence)

The recorded run used baseline Host `469107a65a77254250866a78ba914a4ec61bee8163b8780238bc9e1b2bf93c03` and compiled only the new helper as source alongside that historical baseline. This portable supplement adds repository-root and baseline-identity arguments; that path adaptation has NOT been executed or rebuilt. No new tests/build/services were run to prepare this supplement. Parent separately supplies integrated Host compile/PDB/preflight evidence; do not attribute the recorded component run to that new Host.

From repository root:

```sh
dotnet run -c Release --project docs/item-configuration/configured-medicine-request-binding/Component.Check.csproj -p:BaselineHostDirectory=/absolute/historical/baseline/binaries -- "$PWD" "469107a65a77254250866a78ba914a4ec61bee8163b8780238bc9e1b2bf93c03"
```

For an isolated overlay add `-p:RepositoryRoot=/absolute/repository/root` before `--`. BaselineHostDirectory is required and must reference the historical Host without this new helper; do not use the new integrated Host as a substitute. The referenced baseline is external, not included in publication. Only Program.cs, Component.Check.csproj, README.md and component-evidence.json are supplemental publication files.
