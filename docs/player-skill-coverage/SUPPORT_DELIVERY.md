# Support lane: ordinary menu25/Quanzhou implementation

## Actual deliverable

One bounded support identity is connected in code: 金钟罩 GS26 / Unity11043. The current ordinary root character can explicitly invoke it from its K panel without selecting or hitting an NPC. It uses existing original187/188/193/194/195/197 layouts. No new wire opcode and no fake176 hit is introduced. Capability/readiness is an optional, named `SelfSupport` field in the already explicit NEW2961 control snapshot. Older snapshots omit it and grant nothing.

The effect is consumed by the actual `MobileRootEnemyCombatPolicy.StageCounter` producer. The original source trace remains unchanged. A separate durable mitigation witness accounts for the NEW applied-damage change, and old counters without this optional witness replay identically.

## Source closure

Pinned Unity repository: https://github.com/balbalbal-tech/jianxia2/tree/10997606fbcb870f23762487239e6a5fa9f7db72

- GS26 → Unity11043 is existing source-mapped identity; source description is an external-defense self buff, notwithstanding the misleading Unity `isAttack=true` flag.
- GS weapon mask40 means the original single-blade/staff categories. Unity mask80 is separately recorded and is **not** reused as a GS mask.
- Unity target type0/self, cast durations0/0/1533/366ms and cast goTime1900ms, cooldown60000ms are present in the export.
- Original study entry requires character level22 and 混元一气功11039 level5; level1 study costs10000 money/5000 experience. These prerequisites are recorded, not silently claimed as enforced by the trial adapter.
- Source animation `skill_sl_1010`; effect `sfx_sl_skr1010|true|self`; sound `jzzA|0` (four entries) plus `jzzB`. Original icon `UI_Skill:jin_zhong_zhao` is used.
- Effect type4/Lua-dependent level behavior does not establish the original numeric buff formula. The OtherAssets recursive tree checked in this lane contains1854 entries, is not truncated, and contains no `.lua` match; this is only a statement about that subtree.
- Canonical selected Unity row SHA256: fb2feb1ac4b157b6e158def243c285b39bb1c3160cee599f812a72f22f5168e5.

## Explicit NEW gameplay differences

- A separate, direct level1 trial grant is shown. This is not the original paid learning/leveling system.
- Currently only real equipped source1001 single blade is admitted. Original staff eligibility remains prepared, not enabled.
- Exact cost1MP, 60-second cooldown, ten-second effect window from acceptance,1900ms action lock. No refund on cancellation.
- The source NPC damage trace runs first, including its original HP cap. The adapter then applies `sourceDamage - floor(sourceDamage*20/100)`. This is not an original GS26 defense attribute or source formula. Small damage may not change.
- Movement or weapon change during the action cancels it. Death, map or session change prevent an existing effect from applying. Current equipment must still be a valid blade for mitigation. Action completion does not renew the ten-second deadline.
- Cooldown/operation identity and MP debit persist in the ordinary whole-commit save. Old receipts are never used to recreate authority in a new session. Capacity is finite256 casts per character rather than an unbounded log.
- An identical submitted187 only republishes current state, with no second debit, duration renewal, stage sequence or cooldown reset. A request-hash conflict is rejected.

## Concurrency and authority

Dedicated capability for `PrepareSelfSupportMana` cannot accept caller-supplied amounts. Whole-commit stores the exact debit before the live metric transition. A failed unpublished transition enters existing recovery rather than retrying a write. Ordinary casts, equipment operations, medicine and self-action pending state are mutually gated at their relevant endpoints. State, stage and cancellation all retain current player/session/map identity.

The K-panel row is a separate explicit immediate self-cast button, not an implicit hotbar binding or a change to the original13 attack definitions. Client preflight is only convenience: server rechecks equipment, life, idle motion, self-target, position, speed epoch, MP, save readiness and durable cooldown.

## Validation performed

- `tests/SelfSupportLedger`:27 PASS checks, including exact cooldown/expiry boundaries; old-session/map/death suppression; cancellation historical replay; exact floor arithmetic; forged source, debit, operation and damage rejection; save JSON roundtrip.
- `tests/SelfSupportClient`: full Networking source compilation plus12 PASS checks. Actual loopback187 proves target is the hero, not an NPC. Synthetic inbound188/193/194/195/197 checks target and order, no attack-event pollution, double-click exclusion, fresh-state wait, cold capability absence and retired-response draining.
- These tests are NOT a full Host TCP/store integration test or a rendered GUI test. Those remain with the merged integration lane.

## Explicit remaining gaps

Original `skill_sl_1010` animation, `sfx_sl_skr1010` effect and `jzzA/jzzB` playback are not imported or played by this delivery. The real source icon and authoritative text states are visible, and the original stage protocol is consumed, but original audiovisual reproduction is **not complete**. No substitute particles/audio were fabricated.

Other passive, heal, cleanse, revive, party buff and independent-control identities are source-prepared only. `evidence/support-candidates.json` is a205-row broad candidate extraction, not a claim that205 support skills are usable. `support-semantic-review.json` explicitly distinguishes semantics; attack/trap entries are not auto-enabled from type/flag guesses. Full original learning, per-level formulas, general buff slots, party targeting, cleanse/debuff and revival machinery are not claimed complete.

## Merge

Copy `overlay/` into the integration checkout, then apply `hooks/BusinessServer.MobileTumoDemo.patch` and the `BusinessServer.MobileRootMedicine.cs.patch` / `BusinessServer.MobileBladeGasSupply.cs.patch` mutual-exclusion hooks to the public Host files. The frozen round6 checkout was not changed. `overlay/shared/MobileTumoDemoProtocol.cs` and the three existing client TumoDemo files contain minimal hook edits; merge by patch if another lane changed them. No Git publication or user-computer operation was performed.
