# NEW medicine JSON configuration: reject ambiguous duplicate properties

## Actual typed boundary

Both ConfiguredMedicineCatalog.Json and MobileMedicineDefinitionRegistry.Json were inspected in the actual Host: PropertyNameCaseInsensitive=false, UnmappedMemberHandling=Disallow, PropertyNamingPolicy=null. A synthetic in-memory configured index with Enabled:false followed by Enabled:true was accepted by the actual private Index serializer and returned true. The new guard rejects that ambiguity before typed deserialization.

Affected schemas ONLY: configured-supply.v3.json Index(Version, Enabled, ActivePolicySha256, Policies[] of Archive{Sha256,File}); configured policy JSON(Version, tuple/effect/mechanism, LifetimeClaims, Quantity, ClientType, source metadata); execution-profiles.v2.json Index(Version, ActiveSourceSha256, Sources[] of Entry{Sha256,File,Kind}). None contains dictionary fields. No original GBK tables, source pins, archive identities, permissions, effect family or grant rules change.

## Matching semantics and locations

MedicineConfigurationJson uses the same recursive object/array traversal and StringComparer.Ordinal duplicate-name rule as existing ConfiguredWeaponSourceRegistry.NoDuplicates. It is deliberately scoped to these typed medicine JSON boundaries; the weapon implementation is untouched. Escaped property names are decoded by JsonDocument, so Enabled and \u0045nabled collide. Enabled and enabled do not collide under the actual case-sensitive semantics; the latter is still rejected by the existing typed unknown-property rule. Distinct objects may repeat the same name. Ordinal-distinct dictionary keys are not merged by the helper, and no dictionary schema is added.

Both indexes validate uniqueness after the existing source read/size precheck and before Deserialize. The existing FileInfo + ReadAllBytes sequence is not made atomic by this patch; concurrent file-growth budget handling is outside scope. Archived policy JSON retains its existing SHA256 check BEFORE uniqueness/Deserialize. The helper returns the identical byte[] without normalization, rewriting, or reserialization. Default JsonDocument syntax/depth rules match the existing serializer defaults; no new smaller nesting limit is imposed. Existing raw policy hashes therefore stay authoritative.

## Deliberate difference and compatibility

Previously duplicate JSON properties used last-key-wins behavior. They now fail closed with configured_medicine_duplicate_field or medicine_execution_duplicate_field. Unique-property defaults keep exact bytes, hashes and typed output. All three shipped config files remain unchanged, including disabled configured supply. Existing unknown-field/type/domain/hash checks remain in force. This does not claim full hot-reload atomicity, change request/profile binding, or mutate ordinary saves.

## Focused evidence

Component compile passes with the actual new helper and actual Host private schema/options types. Tests reject five ambiguity examples: duplicate Enabled, Quantity, nested policy Sha256, nested execution File and escaped Enabled. Separate objects and ordinal-distinct keys pass the uniqueness layer; enabled case alias is rejected by typed Deserialize. The three shipped JSON byte arrays retain identity/hash and identical typed serialization:

- configured-supply.v3.json e38ee7a6797f7867d37749c91544aef7ef3b36a0f6a2ae7089b6154353c9b04c
- NEW-single-percent-policy.v3.json 41c2b921a4fa7566380f1a11d2e87134991ea2fb41faaf6977bd8ab760a007e4
- execution-profiles.v2.json ab4209f977e9bd590c36939aba44e332cde3dc24167c28defbfd761de5b27d5e

No ReadIndex, Archived, grant, Stage, gameplay, user-save write, original GS or Lua execution was invoked. No resource tree or DLL copy was added: checks reuse the previous stable Host reference. Parent owns integrated Host build. manifest.json lists exactly3production files; preimages are local check/preimage-*.cs and excluded from compilation. Earlier request-binding packet is untouched. No ActiveSkills or shared/Git writes.

## Reusable component checker (not actual-Host runtime evidence)

The recorded run used baseline Host `469107a65a77254250866a78ba914a4ec61bee8163b8780238bc9e1b2bf93c03` and compiled only the new helper as source alongside that historical baseline. This portable supplement adds repository-root and baseline-identity arguments; that path adaptation has NOT been executed or rebuilt. No new tests/build/services were run to prepare this supplement. Parent separately supplies integrated Host compile/PDB/preflight evidence; do not attribute the recorded component run to that new Host.

From repository root:

```sh
dotnet run -c Release --project docs/item-configuration/medicine-json-unique-fields/Component.Check.csproj -p:BaselineHostDirectory=/absolute/historical/baseline/binaries -- "$PWD" "469107a65a77254250866a78ba914a4ec61bee8163b8780238bc9e1b2bf93c03"
```

For an isolated overlay add `-p:RepositoryRoot=/absolute/repository/root` before `--`. BaselineHostDirectory is required and must reference the historical Host without this new helper; do not use the new integrated Host as a substitute. The referenced baseline is external, not included in publication. Only Program.cs, Component.Check.csproj, README.md and component-evidence.json are supplemental publication files.
