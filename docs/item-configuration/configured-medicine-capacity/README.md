# NEW configured medicine: actual capacity-helper check

## Run

Build the production Host separately, then from repository root:

```sh
dotnet run -c Release --project docs/item-configuration/configured-medicine-capacity/ConfiguredMedicineCapacity.Check.csproj -- "<built-Host-SHA256>"
```

For an isolated overlay, add `-p:RepositoryRoot=/absolute/repository/root` before `--`. Optional HostDirectory selects an already-built binary directory; default is root-relative server-business/Online/bin/Release/net8.0. HintPath takes precedence. The checker compiles only Program.cs and asserts the actual loaded Host hash; it does not compile a shadow production helper or launch the server.

## Runtime evidence — narrow scope

Eight actual-helper cases cover full-load weight0, exact fit, overweight with a free slot, no free slot, long.MaxValue, negative inputs and int.MaxValue exact fit. A synthetic in-memory inventory JSON roundtrip confirms unchanged bytes and capacity decisions, without touching user saves. Actual Host29271da5 passes. No StageConfiguredSupply, grants, whole-state validation, service action, gameplay, persistent write, original GS or Lua execution is invoked. This run does not repeat the historical1600-case component enumeration.

## Static evidence — separate from runtime checks

The production source hashes and matching parent PDB documents are recorded in evidence.json. Source review/inverse-edit proof establishes: Stage's original replay/once/owner/stale/clock/free-slot gates and order remain; its new capacity check follows its one captured Active descriptor and precedes NextRevisions/instance computation. View retains its Active read at the original ConfiguredOffer initializer position, captures that descriptor once, and reuses it for capacity. The new predicate includes free cells and overflow-safe currentWeight/itemWeight versus current MaximumWeight; Quantity stays fixed1 under existing policy validation. These are static source facts, not claims that this checker ran UI/Stage/service paths.

## Intentional NEW behavior difference

Validated configurable medicine weight was previously omitted from both CanSupplyConfigured and the proposal's pre-allocation gates; overweight proposals were rejected only by final whole-state inventory validation. Now the view advertises false and Stage fails closed with configured_medicine_weight_capacity before revision/instance computation or mutation. No-free-slot keeps its previous error/order. Default shipped configured supply remains disabled with source weight0; no config, wire or persisted schema changes. Successful valid inventory behavior remains unchanged. This is NEW carrying-capacity consistency, not recovered original GS gameplay. Error timing/code differ intentionally; no fallback or new capabilities are introduced.

Parent integrated Host build/PDB and87-lineV14 preflight parity are separate aggregate evidence. Only Program.cs, csproj, README and evidence.json are publication files; exclude bin/obj and copied binaries.
