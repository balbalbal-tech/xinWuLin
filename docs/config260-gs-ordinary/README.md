# Ordinary GS life binding, bounded 260 slice

Original server authority: balbalbal-tech/gs commit 5988037fa7f800370581c30c23d3b12a37655a9c, settings/npcs.txt Git blob 5e5d855977571fe3d577b615a24ab88ab1d15c57, SHA256 914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47, 699994 bytes. Full 4952 rows / 54 columns are retained by the preceding catalog. Only column 5 生命 is newly consumed into ordinary actual runtime HP / MaxHP. Physical row is provenance, not an identity.

The existing constructor rejects prototype 1183 without source projection before runtime creation; its former nonprojected 100 HP branch was not a valid combat path. This restriction is unchanged and negatively tested.

The default NEW adapter explicitly chooses unique GS key 无赖 -> existing client display prototype 1183 / model 4058. This is a new deployment choice, NOT proof of historical GS numeric identity. Display resource, map and spawn stay unchanged. No worlddb value supplies this HP.

OrdinaryGsTemplateAdapters validates exact JSON keys, schema, budgets, mechanism, registered display pair, unique nonempty GS key and canonical integer life 1..1000000 (NEW budget). Missing/ambiguous reference fails. Full source row remains immutable; AI, skills, drop, recovery and all other columns are not activated. Unbound displays retain explicitly NEW existing 100 HP fallback, not a claim of restored GS life. A missing binding for a legacy battle target fails health-domain validation.

Actual ordinary instance constructor consumes the binding, then initializes native-backed resources from GS life. Same constructor supports additional registered noncombat displays by adapter configuration without per-NPC instance branches. Tests use explicitly NEW TEST adapters for display 1116 to GS 无赖 / 小灰兔 / 小白兔 (144 / 104 / 50 HP). These fixture choices do not ship as gameplay configuration and do not assert that 野叟 is a rabbit.

Legacy battle remains constrained: existing 无赖 base HP 144 and NEW endurance multiplier 10 are compared with verified GS life. Default result remains 144 / 1440. This is NOT arbitrary battle HP configuration; changing to a conflicting life fails before native creation. Existing versioned health witnesses, movement restrictions, spell digests and arithmetic are unchanged. Future health-domain migration must handle the grouped inventory together rather than add another NPC-ID exception.

Base: 259 integrated candidate, pending formal release commit. No commit or push performed.

## Future health-domain migration
The accompanying inventory separates 80 reviewed contextual findings into production-domain guards, source/model policy constants, and tests/historical witness digests. Counts are not the number of required production edits. Old witnesses and archived hashes must remain interpretable; do not bulk-replace 144 literals. Define a source-derived immutable health domain with an explicit new version, use it coherently in new runtime initialization/movement/respawn/skill inputs and wire validation, and retain old-domain regression tests. No additional NPC-ID special cases should be introduced to bypass domain consistency.
