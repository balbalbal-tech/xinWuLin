# Combat-test inventory baseline configuration

The existing NEW temporary reconstruction inventory limits now come from an embedded, byte-pinned JSON snapshot: maximum weight 100000, potion restock target 990, maximum ledger entries 4096. These are not recovered GS limits. No tuning, grants, equipment admission, potion effects, cooldown, persistence schema, policy ID, or replay algorithm changes are introduced.

Baseline: xinWuLin main e57fda49b9f9a011d8fce0febb8a23c21876474c. Item source is unchanged from restored cumulative source set 981497ecf0e353b2b16397281d8ef0e8dd996418; current Host project retains additive skill, NPC and task resources. Previous item-next and item-six-canonical runtime overlays are already incorporated byte-for-byte; equipment-next was superseded by item-six-canonical.

Only the three existing constant declarations are replaced by snapshot accessors. Existing callers and comparisons are unchanged. The embedded manifest is bounded to 4096 bytes and SHA256-pinned before JSON parsing. Missing/corrupt resources fail closed. The resource pin must not be relaxed to enable live tuning: stock and limits participate in historical replay, so tuning requires a separate version/migration design. No new external deployment file is required by the loader.

## Verification

- Exact declaration-to-manifest equality and unchanged remainder of CombatTestItemPolicy.cs: PASS (static comparison).
- Real isolated BusinessHost project and dependency graph compile: PASS, zero warnings/errors; no signature stubs or reference suppression.
- Portable PDB source checksums: zero mismatches.
- Embedded inventory-limits resource bytes match the overlay JSON SHA256.
- No gameplay/runtime tests, Host/listener startup, original GS executable, or desktop access occurred. This is compilation and metadata linkage, not gameplay validation.

## Publication

Unpublished overlay only. Parent owns serialized Git publication. The BusinessHost project change is one additive EmbeddedResource item; merge it with other lane project edits rather than replacing newer project content. FINAL_MANIFEST.json includes baseline preimages for conflict checks.
