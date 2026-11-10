# Field V4 cue owner/source review

Static review only. No tests, original GS/Lua execution, production changes, or changes to frozen FEATURE-GAPS.

## Actual owner and source

NewConfiguredMapScopedFieldCombatSession owns NewMapScopedFieldAiController and player-health authority under explicit opt-in configuration. NewMapScopedFieldSkillDispatch consumes the controller permit, checks exact source identity/policy, and produces the cue from Source.Attack DisplaySpellId/SourceLevelRecordId/AnimationKey. Raw source timing is not the NEW scheduler timing.

The retained unity-selected-decoded.json has original display spell11971, level-record11989, and four map93 cover rows. The 2009 cover uses act and stages [0,433,566,0]. OriginalSkillLevel and GS701 identity remain unproven; do not infer gameplay damage/cooldown from these display references.

## Current client is further along than the old 2009 report

ActorView.NewFieldAiV4 checks current scope, life, revision, pose, sequence, display spell/level, act animation tag, and presentation kind before consuming a cue. It prioritizes existing hurt/death/training ownership and uses the mounted retained attack role, or an explicitly eligible Wulai fallback. OriginalConvertedAttack is not blindly used as a load path.

The old map93-retained2009-owned-body-prop report described its then-current other25 fallback scope. Current code already contains owned 2006/2007/2008 bindings and includes them in HasConfiguredRetainedBody. Current presentation policy maps attack to act_123 (2006/model1536), act_122 (2007/model1537), act_244 (2008/model4177), and act_183 (2009/model4343). All three other retained glTF files have attack/death/run/idle/hurt animation roles. Therefore those25 cannot be proposed as a new missing-body migration based on the old report alone. This is static wiring evidence, not a new native runtime or whole-map test.

## Next-step boundary

No sufficiently closed new production feature was established by this pass. Audio/FX cannot be inferred from display spell/level or an effect number alone: the exact cast/effect record, source asset, original invocation timing/placement, and current owned consumer still need proof. Do not invent a sound or treat Sfx naming as proof of audio. Existing combat work may instead validate actual return/windup/hit owner behavior; a defect must be reproduced before changing policy.

## Map3 follow-up (static, not scene execution)

The retained registry lists map3 prototypes1184/1183/1185/1182/1186/1187/1181/1180. The less-obvious1186/model4061 joins monster_10022 and right prop3028/wea_monster_10022_sword;1187/model4101 joins monster_10027. Current manifest has five roles, no warnings or unmatched paths for both, with attack act_271/act_266. The existing generic parser admits supported body-source-props or body-only-five-role contracts and the generic owned body consumer includes their roles. This does not establish a new missing-model feature, nor prove every mounted runtime instance avoids fallback. No scene was run.
