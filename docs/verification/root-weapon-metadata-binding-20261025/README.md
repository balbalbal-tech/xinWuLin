# Root stick/spear metadata — parent completion (2026-10-25)

**Parent configuration integration PASS.** [Exact integrity report](parent-integrity.json) completes the frozen component packet without editing its earlier pending-stage prose. Publication and remote-preimage verification remain separate root-owned operations.

- Actual Host `b524f3c756e328057d644e66427aee7a63272e6e331118b3c53fc81a77f936b6`, PDB `d7ab220bb7103209b2bc85569999a9d49c4115b169f3fe92fda6abdfedc44fb3`; production and preflight builds each **0 warnings / 0 errors**.
- **681 PDB documents / 0 mismatches**. Exactly the Root weapon extension source changed from V12; other documents, embedded resources and assembly references are unchanged. Assembly verified only that one current source path against captured proof, not later unrelated edits.
- [Dated V12 preflight](preflight.v12.20261025.jsonl): **84 lines, byte-for-byte equal** to published V12. The changed file is not in active V12 source pins; no lock or `.gitattributes` change is needed.
- [Actual-Host helper check](../../item-configuration/root-original-metadata/evidence.json) passed without production shadows/slices. Reflection invokes only private `OriginalGrantMetadata`. Two metadata output lines match the earlier component; full original bytes, unique row hashes, frozen field equality, immutable derivation and mismatch rejection are checked.

## Source to existing consumer

Original GS5988037 weapon table supplies two already admitted descriptors: type1009 / instance8 / tuple0,5,29 / physical68 / 水火棍 / weight50 / required-level1, and type1006 / instance9 / tuple0,6,97 / physical154 / 铁枪 / weight20 / required-level1. The existing canonical weapon parser owns these values. Missing/ambiguous tuples are not resolved by guessing a winner.

The existing `StageGrant` snapshots both descriptors after its final collision check and before either `NewInputs` call. Exact tuple/name/weight/level parity is checked against frozen Entries. Only stored Name/Weight/RequiredLevel construction operands now use the descriptors. Every prior check and durable replay branch keeps its order. Entries, fixed capacity50+20, Template/Create, validators, types/instances/prefixes, slots, quantity1/generation1, profile/source identity and NEW ownership/grant rules remain unchanged. No source read was added to Entries initialization; class/route/modifier fields remain inert.

**Error timing is intentionally not identical:** templates already depended on original source, but metadata/schema checks and the new `root_weapon_extension_source_metadata` rejection now occur before seed allocation. They fail closed without fallback. This is source-fed metadata for an existing grant consumer, not native AddItem restoration or new grant authority.

No StageGrant, NewInputs, ValidateExtension, seeds, service actions, grants, owner/inventory/world mutation, restore/replay, Lua, original GS execution or broad gameplay tests ran. Historical component, V12 and prior parent evidence remains untouched. These checks do not resolve unknown native modifiers, task awards/completion, actor state, skill admission or map runtime behavior.
