# Shared weapon presentation to icon lookup

Baseline: published configuration257, commit93f6c97c5b3b3c3f573acc43bfad0276130c8d6c, tree8fab6f90fc02d595d6a058a1f010175cb45fcd4f (publication verified by the integrating parent). This increment does not alter any257 file.

## Source authority
Equipment numerical fields prioritize the original GS repository tables. Display icon IDs, atlas paths and regions may use original Unity presentation mappings; they are not GS numerical fields. The identity bridge read from257 EquipmentAppearance.v1.json is an explicit reconstruction adaptation between Unity presentation types and GS item identity, not a claim that the original GS table contained Unity icon metadata. This258 increment only reuses that existing bridge and does not change equipment numerical values.

## Minimal consumer loop
CombatTestItemIconCatalog.FindMobile previously duplicated17 Unity-type-to-icon entries already represented by the shared weapon appearance definitions. It now reads CombatTestEquipmentAppearance.FindByUnity, then matches the existing icon witness by GS genre/detail/particular, exact name, weapon slot2 and original source SHA. Unknown or unproven definitions return null. The separate7595 clothing lookup is unchanged.

The17 shared identities originate in EquipmentAppearance.v1.json (introduced257). Atlas IDs, names, paths, coordinates and margins come from the existing CombatTestItemIconCatalog.Items source witnesses, whose source comment cites docs/EquipmentItemIcons/source-contract.json. That original evidence document is absent from the restored source tree: this increment checks byte-for-byte equivalence to257's existing witnesses, not a new verification of the Unity source archive.

There is deliberately no second icon mapping configuration and no regeneration of atlas static data. The existing UI/CombatTestItemIcons.GetMobile calls FindMobile and continues to load its returned exact original texture region. No UI cache, PNG, material, render, snapshot-based Find, server item grant, save, item instance or weapon eligibility change. The existing Items witness table remains byte-for-byte unchanged. Configuration-only identity changes may alter presentation but never admit inventory or gameplay.

## Tests
EquipmentIconDefinitions compiles the production selectors, generated shared appearance and icon catalogue against actual shared protocol projects. Frozen expected-icons.json contains all18 original full icon records, independent of the new lookup.
-44 checks pass:17 weapons plus clothing exact records, witness membership, unknown IDs, null snapshot.
-Build zero warnings/errors.
-Isolated configuration remap of blade1001 to900001, regenerate existing appearance generator:45 checks pass with no handwritten icon lookup edit; old1001 becomes unknown. Synthetic change is not shipped.
-Three isolated negative probes modify name, GS tuple or source SHA independently; each refuses the unproven blade rather than assigning a fallback icon.
-No Godot visual/GPU or full save/reload test is claimed.

Run dotnet build tests/EquipmentIconDefinitions/EquipmentIconDefinitions.csproj -c Release; execute its DLL. For probes run python tests/EquipmentIconDefinitions/verify_config_change.py --evidence <directory> with dotnet on PATH.
