# NEW skill-enabled ordinary practice rounds

This is an explicit, finite NEW practice mode, not a restoration of original GS enemy selection or natural rabbit respawning. The player must already own both ordinary lessons and the real 35 level-2 receipt. The original ten quest rabbits must be dead. Starting a new V2 round never converts an existing basic-only round or changes the original generation-1 task history.

V2 accepts the already-owned 35 L2 / 36 L1 skills under the existing ordinary host gates. A complete life reference binds the character, character generation, creation digest, round generation, Begin request digest and local target. Old casts retain their original references. Basic attack and skill effects share one HP/XP timeline; a pending skill blocks another basic attack or new round. Basic finishing damage is NEW `min(10, remaining HP)` with the existing 700 ms cooldown. Each death awards the existing NEW 100 training XP exactly once, with no cash, item, task, skill or level grant. The 32 total-cast limit and Gas costs/recovery gates are unchanged.

## Source and replay boundaries

The existing recovered 35/36 row parameters, hit/factor/damage/fetter arithmetic and RNG traces are reused. Raw source range values are not the basic attack's 1.5 local-unit radius, nor proof of the NEW Whole timing/range conversion. Original enemy relations, target pools, spawn generations, native scheduling and multiplayer reward ownership remain outside this feature.

V1 fixed-10 receipts and original quest-target promotion retain their old contracts. V2's nullable timeline is absent from old rounds. Every skill impact links to an actual immutable Whole cast/slot, and each target revision is reconstructed from that life's prior impacts and status-event cuts. Skill and basic HP/XP changes publish with the same detached-root durable transition. These are implementation and source-review conclusions, not an executed save/reconnect acceptance test.

For V2, only the optional wire event history is shortened to 16 events. Persistent cast history, the 128-event server cache and the 32-cast admission cap are not deleted or expanded. The complete pending prefix is retained. At most three slots can resolve per cast; per-slot damage/hurt/application/expiry and single cast/dispatch/terminal producers bound the pending prefix below 16. Client history gaps reconcile snapshots without replaying historical effects. An accepted replay confirms the exact retained original pending intent independently of whether its old target remains in the current render catalogue; it does not automatically resend a mutation after disconnect.

## Verification and limits

- Final-baseline Shared type compilation passed with the newly published empty-slot inventory protocol present. One existing compiler information diagnostic remained; no warnings or errors.
- Real Shared DTO/WireJson plus actual client envelopes passed the focused wire-C checks. A conservative combined catalogue of 26 V2 refs, 10 original rabbits, 31 dummy renewals and 3 Gas recoveries encoded a 42,206-byte state and 57,557-byte reply containing both event arrays. The artificial full-pending-prefix byte stress encoded 57,602 bytes, below the existing 65,531-byte payload cap. This is a conservative value/serialization check, not a fabricated playable pending sequence.
- Eight checks using the actual finite timeline rule helper passed: partial HP, MISS, a basic finishing hit, one death award, residual command reservation, and rejection of duplicate slots, changed lives, extra XP, short cooldown and missing active cut. This does not execute source damage or full-root cold validation.
- Earlier wire-A/B samples omitted the original-rabbit and renewal/recovery coexistence case. Their successes do not prove that larger case; the corrected finite projection and wire-C check address it.
- Full Online type compilation passed for the 972-source graph, with no warnings/errors and two compiler information diagnostics. Inputs were unchanged; the output was not loaded. Full Client type compilation passed for 1,673 sources, with no warnings/errors and 12 existing compiler information diagnostics. Inputs were unchanged and outputs were not loaded. No Host, Store, gameplay application, Lua/native bridge or engine was executed.

Actual fresh-character progression, save/reload, reconnect and packet-loss interleavings, native controls/layout, and full ordinary skill acceptance remain unverified. Existing root/actor capacity gates may still limit later rounds; this feature does not promise 128 playable rounds or every possible historical capture order.

### Recorded type-check outputs

- Shared: 2026-11-15 06:11:14 UTC, 9.249 s; SHA-256 `fe1cd3069d7aafef72e95b031e8b4f64d71b286c7018d280ef0a986116899c83`.
- Online: 2026-11-15 06:13:51 UTC, 35.349 s; SHA-256 `3f24e36afcf6fc7af4a9ca37cf42f3db07d0a286388b4fbd1e3eb6200fe2271e`.
- Client: 2026-11-15 06:16:54 UTC, 66.511 s; SHA-256 `4c4b222e1306ad3eb009e4db0d4eeca890747ebbdb3c551cc107854fedd8a950`.

The focused check sources are included under `checks`. Build Wire and Ledger programs separately. Both use the real Shared DTO assembly and `Common/Global.cs`. Wire also compiles the repository's ActiveSkillEnvelope, ActiveSkillEventReceipts, OrdinaryDummyRenewalEnvelope and OrdinaryGasRecoveryEnvelope; its explicit outer surface supplies only exact JSON object validation and visual-policy constants. SnapshotSlice is the exact production method with value-only storage shapes, not an instantiated service. Ledger compiles the actual OrdinaryPracticeSkillModels/Rules plus the exact passive FetterValue record. No check instantiates a service. The delivered Wire program corrects one outdated catalogue-count comment; executable statements are unchanged from wire-C.
