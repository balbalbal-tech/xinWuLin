# Unified blade-action receipt v2

This component changes the existing isolated action-demo storage policy in place. It does not add a second skill runtime, inventory, grant, or mana owner. The separately negotiated Host successor admits only fresh `new-mobile-blade-action-demo-25-8-v2` worlds, and binds each accepted action to one exact server definition: GS2359/mobile1038/L1 or GS2360/mobile11027/L1. Both costs are source-read MP1. No damage, child-skill execution, sector selection, cooldown conversion or hit effect is added.

## Receipt identity

The cast owner is version2. Every accepted receipt stores SourceSkillId, DisplaySkillId, SkillLevel, ManaCost, DefinitionId and ConfigurationDigest in the same proposal as its original sequence, operation/request hashes, weapon GUID/serial, target creation, MP before/after, and status/times. StageAccept accepts a complete immutable definition and compares it to the server's exact lookup before mutation. A same operation/request may only return the same definition; changing skill under that operation is a replay conflict. StageEnd/cancel validates and preserves the accepted identity.

The new six properties are nullable only during JSON deserialization. They are omitted when null so an old v1 shape can be identified without inventing default skill values. V2 validation requires every value to match one exact definition. Neither a well-shaped but unknown digest nor a mixed source/display pair passes. The configuration digest identifies server rules and scheduling; it is unrelated to replaceable client PNG/animation resource loading.

Each historical debit is `MpAfter = MpBefore - ManaCost`. The current mana state need not equal the last receipt, because the existing idle/heartbeat producer can regenerate mana. No cumulative deduction from an assumed initial100 is enforced.

## Old version and ownership

The old world marker is recognized by its exact v1 runtime, version and original digest. Open rejects it with `blade_demo_old_save_requires_separate_fresh_file` before v2 receipt-field validation and without rewriting anything. The successor does not migrate or re-grant an old world; use a separate fresh v2 file. An unrecognized/corrupt marker gets the ordinary fresh-world error. A v2 world cannot use a v1 cast owner. Fresh initialization also rejects an already-present marker or inventory/cast owner, even when the character list is empty.

WorldEnabled proves only the exact persisted v2 domain. The Host author separately checks current launch mode and the current peer's BladeActionDemoAccepted capability. The existing internal Tumo-prefixed classes/fields are retained to avoid a parallel runtime; their active world owner is now v2. The old v1 program remains the reader for old v1 files.

The real source-blade inventory is unchanged: its independent owner remains version1, its stored seed/time/source properties and grant receipt remain authoritative, and bag/equipment read the same64-cell inventory. No second blade is issued for Wubu. The existing whole-save fingerprint, source-owner callback, publication order and recovery latch are byte-identical in this component.

## Contract and finite verification

Host calls `MobileTumoDemoPolicy.StageAccept(..., definition)` with the tail MobileBladeActionDefinition parameter. `DefinitionFor(receipt)` resolves a fully validated receipt back to the exact immutable server definition. Cold history may be inspected, never replayed into visual stages. The source reader accepted in batch104 is not reimplemented here.

`tests/MobileBladeActionDemo/BladeActionReceiptChecks.cs` is a helper for the one joint TCP fixture, after a real normal Tumo and normal Wubu have completed. Its eight aggregate checks use private in-memory JSON clones: mixed exact receipts/one inventory; each absent field; mismatched fields; readable old-v1 marker/no mutation; downgrade/corrupt-marker rejection; exact replay versus cross-skill replay; Wubu accept/cancel identity and MP1; and historical MP independence. They are not additional TCP transactions or a second project. Actual same-SN network behavior, cold reload and presentation remain in the joint fixture/consumer/actor chain.

On 2026-10-18 the first joint Host build naturally exited0 with0 warnings/0 errors (25.37s), and the single finite TCP chain naturally passed68 aggregate checks. The eight receipt-clone checks above and the eight existing source-weapon clone checks are included within68; they are not additional TCP transactions. The v1 diagnostic check used a private v1-shaped in-memory document with all six new fields absent, not a migrated or rewritten user file.

The actual accepted receipts were Tumo2359/1038 MP100→99, Wubu2360/11027 MP99→98, and a second Wubu cancelled by accepted47 movement MP98→97. Those are the observed transactions in this run, not a rule disabling later regeneration. Real same-SN/other-skill replay produced no additional debit/stages. Cold restart preserved the exact three mixed receipts and the one source-blade instance; current82/state did not replay stages. Original176 and NPC damage were absent. The stage timing remains the documented NEW schedule.

The actual1121-input Host lock contains both this production Store and helper Compile leaves at their candidate SHA. Its post-run check reported no input changes; this component's four leaves remain exact, with zero production or helper repairs. FINAL_DOC_RECEIPT.json pins these inputs, both natural logs/exits, the Host result receipt and its credential-free durable projection. This final documentation describes Host/clone/cold-persistence results only; client consumer, Godot, actor nodes and GUI are separate results owned by the joint UI validation. Source/runtime dependencies remain pinned in SOURCE_PINS.json.
