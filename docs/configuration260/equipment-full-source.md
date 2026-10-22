# Ordinary equipment: complete GS rows and shared production consumption

## Authority and identity

The authority is `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/item/weapon.txt`, Git blob `3b72aac497c8687abc3d743d7547ceb8c5904b3e`. Existing local original bytes are 671894 bytes, SHA256 `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`. The preceding provenance receipt verified the remote blob against these raw GBK bytes. No original GS executable is run. The unchanged source file is already shipped as Host content.

The 11 Unity-type-to-GS-tuple associations are NEW reconstruction adapters in `config/ordinary/weapon-source-templates.v1.json`, not proof of an original GS numeric Unity identity. Unity icons remain visual aids only, not gameplay authority. This batch does not alter icon mappings.

## Real production path

`MobileWeaponSourceTemplates.Require` selects an explicit configured tuple. The generated map no longer repeats durability/damage/series/weight literals. `SourceRow` resolves that tuple through `GsWeaponSourceCatalog.Shipping`, which checks the generated source SHA before strict GBK decoding. All 2772 data rows, including explanatory/non-numeric rows, and all 30 original columns are preserved as immutable strings. Header and each raw byte row carry their exact meaning; row SHA is computed from bytes excluding CRLF, not a GBK round trip. Duplicate numeric identities remain in the evidence but cannot resolve; absent identities fail closed.

`Fields` builds the same original inclusive packed damage/durability/series template from that row. `Ordinary` supplies source name, tuple, weight and required level alongside that template. The three existing ordinary item definitions call one `SourceDefinition` helper using these values. Their instance selector now specifies only already-authorized type, wire, instance index and grant; it no longer repeats source properties per weapon.

The ordinary required-level capability is conservatively 1..200 (NEW reconstruction validation, not a claim about the original GS maximum).

Generation validates the full 30-column header, CRLF/GBK/row shape, selected source domains, duplicate identities and ordinals. It remains mandatory after mapping/source changes, but same-mechanism new mappings do not need a new C# branch. A changed original table is a new version requiring an explicit source contract and migration decision: existing saved receipts do not silently switch source SHA.

## Unchanged authorization and unsupported mechanics

This is definition consumption, not unrestricted item issuance. Fixed instance indices 1/2/3 (and existing root-extension 8/9), wire calculation, owner identity, initial grant receipts, quantity 1, slot 2, item seed/time, save validation, current equipment eligibility, supply limits and combat transactions remain unchanged. An added configuration mapping alone cannot enter the fixed grant selector. Root-extension definitions retain their prior level 1 behavior.

Existing reconstruction career/sex/body/route admission remains its prior NEW policy. Original columns 15/16/17/27 are retained, not newly enforced or claimed to be implemented. The loader retains sharpness, swing speed, prices, tradability, repair policy and all other columns; this batch does not implement those mechanics. Set ID (column 13) and attached script (column 23) must remain empty for this base-weapon construction path; nonempty values explicitly fail as unsupported. Magic damage in column 10 is the existing supported packed base damage; magic affixes/set bonuses are not implemented. Complete source preservation is not a claim that every field is already gameplay-active.

## Tests and evidence boundaries

- Frozen 11 templates and existing instance consumers continue through the real loader.
- Every cell of all 2772 rows is checked against original GBK, with independent raw-byte row hashes.
- An isolated changed raw row changes name, weight, required level and physical template through the exact production `Ordinary()` method. It does not claim to migrate a live save or run changed-row issuance end-to-end.
- A config-only added mapping 900001 to untouched original tuple (0,3,54), 折铁刀, compiles a separate actual Host. Reflection invokes its real private `SourceDefinition`, verifying the added mapping is consumed without a production C# edit. An unknown fixed grant index still fails. The synthetic mapping is never shipped in the production config.
- Wrong SHA, unknown/duplicate tuple, unsupported set/script, malformed line endings/schema and generator domains fail closed.

Verification logs and final manifest record actual completion separately. No Git submission/push, user Windows changes, or old GS execution is performed.

## Final verification

Final production Host build: 0 warnings, 0 errors; 5854 checks. Pure source/row checks: 5829. Generator Python: 13 tests. Both legacy isolated source and weight mutations: 5829 each. Config-only additional mapping actual Host: 0 warnings, 0 errors; 4 checks. Generator freshness and original source provenance checks pass. Initial test-only compile errors were fixed and all final commands exited 0.
