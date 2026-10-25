# Canonical item restriction evidence query

`SourceItemConfiguration.Current.Restrictions.FindAll(sourceItemKey)` returns one
view per canonical descriptor (including duplicate tuples), retaining its complete
`ConfiguredSourceItemDescriptor` and `RawConfiguration`. Missing tuples return an
empty list, exactly as the existing configuration reader does. No admission,
save, Equip, or policy consumer was changed.

`Completeness` is explicit: `RecoveredOrdinaryWeaponSubset` carries the previously
recovered typed sex/body/route and detail-8/10 evidence; every unsupported state
carries null evidence. The recovered state is **partial**, never complete CanEquip
and never an admission decision. Raw blank versus numeric zero remains available
in the descriptor; native body is signed16(rawBody−1), not an alias-body ID.

## Identity and scope

Only `settings/item/weapon.txt` with SHA256
`6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`
and Git blob `3b72aac497c8687abc3d743d7547ceb8c5904b3e` is eligible.
The lazy reader uses its owning configuration, not the global shipping instance.
It reconstructs and verifies exact table bytes through `CanonicalItemSourceBytes`,
then uses the existing GBK parser and header pin. Physical line, raw-row hash,
all cells, and the full source tuple must match before calling the native adapter.
Identity corruption throws rather than degrading to an unsupported/success result.
There is no loose-file fallback and callers cannot inject a fabricated descriptor.

Explicit unsupported states cover other table families, untraced table identities,
nonordinary layouts (genre != 0, detail outside 0..14, or non-30-column rows), and
numeric spellings outside the adapter's strict signed-int32/blank evidence domain.
Do not reinterpret cloth/armor/medicine fields using weapon offsets, even if labels
look alike. Non-weapon layouts require independent loader/constructor branch traces.

## Validation and limitations

Static canonical JSON classification: 38,339 numeric descriptors; 2,738 pinned
ordinary-weapon subset views and 35,601 unsupported table-family views. No current
weapon descriptors enter layout/numeric unsupported states. Native recovery pins
and branch limitations remain in `CLOSURE_PINS.json` and `REPORT.md` alongside this
file. Faction flags, other native gates, script callbacks, actor alias mappings,
and save/admission compatibility are intentionally not claimed complete.

Actual Host project compiled with zero warnings/errors; PE/PDB source identity
inspection found zero mismatches. No Host, native binary, or gameplay/predicate
execution was performed. This query exposes evidence only, with no live callers.
