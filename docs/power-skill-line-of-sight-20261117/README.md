# NEW configured `power` line-of-sight rule

## Scope

The existing `Op.Cast` path for the configurable reconstructed `power` skill now checks the server navigation segment after its existing alive, skill, cooldown, MP, safe-zone, target and range checks. `server/data/game_rules.json` enables `requiresLineOfSight` for `power`. The rule is a NEW adjustable reconstruction setting: existing external rules omit the optional field and retain their prior behavior. If enabled without a server navigation surface, the cast is rejected as `line_of_sight_unavailable`; an obstructed segment returns `line_of_sight_blocked`. Both checks happen before damage, MP debit, cooldown, action sequence or persistence changes.

## Original-source boundary

The current `power`/`破阵` skill comes from `jianxia2-reconstruction-v1-new-rules`; no source identity maps it to a specific original GS spell in the inspected protocol/configuration. The original source set in this checkout contains multiple skills and independent target/weapon policies, so this does not claim that original `power` exists or that its line-of-sight behavior has been restored. The implementation reuses the server's existing navigation-segment predicate, but the per-skill admission rule and default are explicitly NEW.

## Verification

`tests/PowerSkillLineOfSight` runs the real server over loopback TCP using a two-corridor navigation fixture. It checks an obstructed power cast is rejected without spending MP, damaging the target or starting cooldown; a clear path still succeeds and commits the existing configured damage/resource/cooldown behavior; and a missing navigation surface rejects only the configured LOS skill while the unconfigured `strike` retains its existing route. Client error strings distinguish blocked from unavailable navigation. This does not claim original GS or Godot in-game acceptance.
