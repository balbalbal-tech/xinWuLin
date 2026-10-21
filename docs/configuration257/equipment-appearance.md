# Equipment presentation configuration, reconstructed after cloud snapshot loss

Baseline: formal256 `81a39eacd1a712be0c3163daddf09d4bfdab67ed`.

The JSON at `client/Business/Data/EquipmentAppearance.v1.json` is the single source for the 17 existing approved weapon appearance bindings. Run `python scripts/generate_equipment_appearance.py`, then `--check`. Generated static definitions deliberately stay inside the existing source file so linked-source consumers remain compatible. This is not hot reload or an automatic full original database importer.

The actual ordinary selector resolves Unity types through that registry. CombatTest resolves exact GS tuples through the same registry's explicit subset. Three female entries remain ordinary-only; the other 14 retain CombatTest lookup. Existing type symbols, names, model/hand/resource fields, model-zero weapons, socket logic, exact full-value Registered checks, source SHA/name/quantity/slot/class checks and legacy labels are preserved. Invalid and unknown data fails closed. Duplicate JSON keys, identities, unsupported schema/hand values and unsafe resources are rejected during generation.

This pass does not authorize new inventory members, alter instance IDs/receipts/save formats, change weapon eligibility, add icons or restore unknown assets. The three OriginalSword/OriginalBlade/OriginalStaff records retain their NEW display-equivalence-bridge attribution. Existing actor loading/lifecycle code is unchanged.

## Fresh verification after restoration

- `python tests/EquipmentAppearanceDefinitions/test_generator.py`: 7 tests PASS, including 21 invalid-definition variants and duplicate JSON key rejection.
- Production selector C# project build: .NET 8.0.415, zero warnings/errors; 277 checks PASS.
- `python tests/EquipmentAppearanceDefinitions/verify_config_change.py --evidence verification/equipment`: temporary definition-only synthetic Unity 900001 row, regeneration, zero-warning/error build, 278 checks PASS. Handwritten selectors remain byte-identical. Synthetic row is not shipped and grants no item.

These were executed afresh after the 21:51 UTC cloud snapshot loss, not inherited PASS claims. No full Godot build, GPU appearance verification, Windows execution, or supply→save→combat acceptance is claimed. Logs are delivered separately. The parent integrates the five lanes and owns full candidate build/verification.
