# Three additional GS instant medicines through the generic consumer

Base: 1ba866a6ba51dea43643485c78fa6fb3b33c2c0c. Selection revision 4 adds 天王保命丹 (1/0/43, HP100), 九转熊蛇丸 (1/0/46, MP100), and 瑶池仙丹 (1/0/49, HP100/MP100). Existing 九转回魂丹, 观音莲 and the three legacy medicines are unchanged. Source rows 121,124,127 come from SHA-pinned usable.txt (3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7).

## Exact source values and NEW temporary rule

All three rows have blank duration, blank replacement, identical normal/PK immediate-percent effects, PK marker -1, and no script. The original loader reads blank replacement with default 0 then subtracts 1. This is NOT the existing profile's replacement 1. We preserve every original source cell and row hash. No blank is rewritten to 1.

The explicitly named new-zero-duration-immediate-percent-no-state-v1 profile makes a NEW temporary gameplay decision: when duration is absent (zero) and the only effects are immediate life/mana percentage additions, no persistent state is created, so replacement is not applied. This is not a claim to have reconstructed original EffectManager behavior. It is independently admitted only for blank replacement; the old profile still requires literal 1. The derived HP/MP percentage, weight, stack and effect group are read generically from the pinned source cells, never switched by item ID.

Only those two profile shapes are admitted. Nonblank duration (including literal 0), extra/unknown/persistent effects, duplicate effects, differing alternate/PK effects, scripts, reserved field contents, invalid percentage domains or ambiguous tuples fail closed. Timed bandages and other state medicines remain blocked. No lifetime, state replacement, per8f tick or final attribute mutation behavior is inferred from this expansion.

## Real consumer and remaining differences

ConfiguredConsumableCatalog -> CombatTestItemPolicy.Definition -> generic use-potion -> resource recovery, inventory debit, use ledger, shared source-effect cooldown -> BusinessStore persistence/replay. The existing generic consumer was already connected; this change extends its strict configuration domain, rather than adding per-item handlers or pretending that an unused table loader is a consumer.

Original cooldown evidence remains 3240/1080/3240 for the three new rows; these are NOT milliseconds. Runtime remains the existing NEW 1000ms cooldown, shared by source effect IDs 199/198/197. This difference is unchanged, not an original cooldown reconstruction. HP/MP additions remain capped by the existing test-policy maximum. Existing NEW test issuance remains one unit per selected item per player, durable and once-only; legacy refill does not include configured items. Source rows do not authorize purchase, drop, automatic inventory grants or full-catalog admission. No client icon/rendering expansion is included.

## Verification

The dedicated ConfiguredConsumableBatch project references the actual Host and existing main-pinned fixture helpers. It uses fresh GUID-named Store directories only. It exercises all eight instant medicines: the three added, two prior selected, and three legacy items. Real cast/retaliation generates missing HP/MP, with test-only hit/cooldown rules and legal-cell positioning; it does not directly fabricate resource history. It checks source percentages, full-resource/stale-generation no-debit failures, exactly one debit, identical-operation replay, repeated-use refusal, one-time selected grant, source identity and durable reopen. Mutation tests reject unsupported profile/source shapes. Compiler/run results are recorded separately with this candidate, not inferred from old binaries.
