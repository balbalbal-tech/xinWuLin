# Existing Jingang2376/2380 L1 coefficients consume pinned originals

Two existing authored-source consumers now read their coefficients rather than constructing duplicate literals:

- `JingangRootCombatArithmetic.Resolve`: nine factor coefficients and the five source probability fields come from the original2376 L1 record.
- `FiniteNpcSubSkillArithmetic.JingangChild`: its existing immutable descriptor is constructed from the original2380 L1 uniform coefficient and constant probability. All descriptor fields and serialized bytes remain identical.

Only three production files change. There is **no new embedded resource, Host project edit, source file replacement, source-level/cost/admission expansion or generic script executor**. Existing source files and the established `SourceDamageMonsterParameters` compiler are reused.

## Exact source producers

Original GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`:

| Source | Original path under `script/skill/少林武僧/` | Git blob | Bytes | L1 shape |
|---|---|---|---:|---|
|2376|金刚怒目.lua|`3de63fc728c588d4e76babe040c4e15072494ef4`|1412|six records; five280 coefficients, PB20/PX100|
|2380|金刚怒目(招).lua|`52618eb1c4c1c5538760619504e4c5093ab61371`|1235|four records; five350 coefficients, helper-default constant probability100|

Master lines2071/2075 and both MaxLevel1 identities remain separate. The complete original records, row hashes, script hashes and helper/table pins are in `source-evidence.json`. The source compiler checks exact selector/missile evidence records, one `damage_life_monster` record and its index, canonical integers, separate unsupported capM, and the existing five-attribute-only F/X/Y/Z0 shape. Selector30/factor20 and missile flags are evidence only in this compiler; their existing owners are untouched.

The child descriptor supports only one uniform A..E coefficient and unconditional source probability. Its projection rejects unequal coefficients or nonzero PA/PB/PC and unexpected PD rather than silently discarding a richer source vector. Skill2380, display11065, UseARfalse and original source hash retain their existing identity; the complete child Resolve body is byte-identical.

## Parameters versus mechanics

The values being consumed are authored Lua/helper outputs, not invented configurable engine constants. Fixed actor inputs Attack0/Weapon0/L1, hit formula/caps, defense4/3/10, neutral-series100, critical/destiny operations, RNG constants and order, cleanup866 timing, source subskill selection, aggregated-qi owner/cost and profile rules remain code with exactly their prior values.

Root input/typed-witness/weapon/target validation and every other root statement are byte-identical apart from loading the parameters and replacing the two authored argument expressions. All nine factor fields and five probability fields equal the prior literals; therefore the existing arithmetic receives identical arguments for every previously accepted typed snapshot. Child descriptor equality and byte-identical Resolve code preserve its closed descriptor acceptance. This is a structural/data-equivalence proof, not a claim that all gameplay cases were executed.

Current admission remains the existing typed `JingangRootSnapshot` NPC-only provider. Child2380 is still only the selected replacement in `NEW-jingang2376-sub2380-zero-modifier-replacement-v1`, with fresh/matching registered-cost world, exact profile and accepted-cast ownership; there is no extra cost, child grant, new dispatch or changed persisted recipe/hash. All profile/owner files and original Jingang constants/validation methods are untouched.

## Cost-profile independence and alias negative

Production parameter paths are fixed independently of cost configuration:

- Parameters: `AppContext.BaseDirectory/CombatSkills/Resources/jingang/{2376,2380}.lua` plus original native helper/table, checked against the existing original byte counts and SHA-256 seals.
- Cost source: `AppContext.BaseDirectory/config/runtime-skill-sources`, with `MobileSkillRuntimeConfiguration` pins.

No new parameter code reads `MobileSkillRuntimeConfiguration`, a cost-selected source pin or a caller-selected production path. The existing original-source validation runs before lazy parameter materialization. No source files, deployment paths or cost configuration rules are changed.

A separate process installs an actual deployed `NEW-test-variant` that changes only the allowed effective-table aggregated-qi cost2→3. The existing `RuntimeSkillCostSource.ValidateStartup()` accepts it, while root/child coefficients remain280/350 and the child descriptor remains byte-identical. No transaction/cast or gameplay admission is tested.

A separate attempted alias keeps the configured local path but changes root coefficients280→281 and its source hash. The **pre-existing** gas-source seal in `MobileSkillRuntimeConfiguration.cs:71` rejects it with `skill_cost_configuration_gas_original_source`, before the new parameter reader. This rejection is an expected negative, not a newly rejected valid cost-only variant; no old rule was relaxed. The focused reader also rejects cross-source2376/2380 aliasing, changed/truncated original bytes and helper corruption. All temporary deployed fixtures are restored after verification.

## Minimal integrity and versioned preflight

```sh
dotnet run --project tools/jingang-coefficient-configuration-integrity/JingangCoefficientConfigurationIntegrity.csproj -c Release -- <repository-root>
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj -c Release --disable-build-servers -m:1
dotnet tools/configuration-startup-preflight/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --source-root <repository-root>
```

The checker references the actual Host. It checks both original producers, helper/table bytes/SHA/Git blobs,122 master cells,10 original records, all source coefficient/probability fields, exact child descriptor serialization and101 bounded rejections. Pure compiler mutation checks show authored values are consumed, not hidden literals. The optional `--deployed-cost-variant` mode performs only existing configuration startup plus these parameter checks against an already installed test output; it does not execute Resolve, RNG or gameplay.

Both actual-Host builds pass0 warnings/errors. V8 changes **no existing v7 reviewed-source pin**. It adds six code pins (three changed consumers, existing monster parser/record definitions and unchanged arithmetic type definitions), four existing raw source-file pins and four separate deployed-original checks. Totals: **56 reviewed files /43 unchanged embedded resources /29 unchanged runtime sources /26 cost rows**, plus four independent original deployment pins.

The73-line v8 result preserves all68 previous v7 non-checkpoint observations. Its only new observations are two parameter sets, the unchanged child descriptor and four original deployment pins. Ten altered reviewed-file pins, four altered deployed originals and one altered v8 manifest reject before consumer output. Historical expected.v1–v7 and prior evidence remain untouched.

Result SHA-256: `625608c174107c6b6ec54d360b0fa02df03dccb9e7a0c58f89c4b9a228c4e6f7`. Expected.v8 SHA-256: `cff65471e21609794f33fd60c0e35c1fde7635c0fa825e78fdeec6a6f08c00a8`.

Eleven newly raw-byte-pinned paths are listed in the delivery manifest; some original files may already have byte protection. Root owns exact `-text` reconciliation and checkout verification. No original GS/Lua, Resolve/Select, gameplay, RNG, store/listener, Host entry point, Unity/GPU or broad regression was run. Existing readability/query/default diagnostics and unknown source maxima are unchanged. Dacheng downstream passive configuration and Lieyang's distinct coefficient/intent scope remain separate open work, not all-SKILL-complete.
