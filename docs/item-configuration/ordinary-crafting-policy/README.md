# Ordinary crafting V1: consume the existing frozen policy constants

Ownership: OrdinaryCrafting/OrdinaryCraftingModels.cs, OrdinaryCraftingCatalog.cs, OrdinaryCraftingService.cs only. Shipping BusinessServer ordinary-crafting routes call View/Start/Tick/Cancel and the existing transaction/save path. Policy already declares InitialStamina100, Cost2, DurationMs3000, but its consumers duplicated those values. They currently agree: this is a future drift risk and configuration-consumption omission, NOT a claim of an already-observed player error.

The patch substitutes existing constants in new-owner default stamina, recipe display, view stamina/reservation, affordability, start clock/debit/due time, cancellation refund, receipt timing validation and stamina-history reconciliation. No new abstraction, runtime configuration input or policy option is introduced. The V1 ID, values and source SHA stay unchanged. Original recipe StaminaCost2 and MakeTime54 evidence checks stay literal and unchanged; no interpretation of the original54 time units is added.

Refunds still follow the existing V1 frozen cost2. Receipts do not store a variable reservation cost; this patch does NOT make changing Cost or Duration safe for existing saves or pending crafts. Any future different rule needs a versioned policy and explicit historical accounting, not edits to these V1 constants. No schema, receipt/wire field, inventory identity, ownership, replay, transaction, revision reserve or eligibility order is changed. All default success/failure behavior is intended to remain identical.

Focused compile runs the exact extracted policy class and edited catalog against the existing Host; the full edited service/model were not independently compiled. Original and edited recipe JSON match; default owner JSON and synthetic receipt JSON/roundtrip match. Six completed/pending count boundaries, five stamina/debit/refund cases and four clock boundaries match old arithmetic. Static inverse substitutions reproduce all three original files byte-for-byte, proving changes are only constant references. No Start/Tick/Cancel/service action, ordinary user save or gameplay was invoked. Root owns integrated Host compilation.

manifest.json lists exactly3production files with preimage/output hashes. Local exact preimages are check/preimage-OrdinaryCraftingModels.cs, check/preimage-OrdinaryCraftingCatalog.cs and check/preimage-OrdinaryCraftingService.cs; these are excluded from compilation. check.log and static-proof.json describe different evidence scopes. The component links existing binaries/source; no full Host/resource tree was copied, no old evidence removed, and no shared-source/Git writes occurred.

## Published component checker

From repository root, with a separately built pre-change Host:

```sh
dotnet run -c Release --project tools/ordinary-crafting-policy-check/OrdinaryCraftingPolicy.Check.csproj -p:BaselineHostDirectory=/absolute/pre-change/binaries -- "410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b"
```

For overlays add `-p:RepositoryRoot=/absolute/repository/root`. The publication carries no baseline DLLs and no cloud-private absolute paths. The recorded local run used the exact policy slice plus edited catalog; the portable baseline-path/hash argument adaptation has not been rerun. CS0436 is suppressed only because this component intentionally compiles the policy/catalog types alongside an older referenced Host. This is NOT a new actual-Host runtime test or a full service/model test. Root supplies full Host build/PDB/preflight evidence separately. PolicySlice.cs is an exact extraction of the unchanged frozen policy class; preimages and local check logs are historical evidence, not publication paths.
