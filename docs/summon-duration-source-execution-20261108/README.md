# Original summoning duration inputs through actual effect 347 arithmetic

Three fixed original BASE declarations provide `skill_effect_persist_time` endpoints `(1,28800),(6,28800)`: skill 367 操尸术, 371 驭尸术 and 375 邪灵大法. Their MaxLevel is 6. The original interpolation helper's equal-Y branch makes the supported 1..6 segment constant. `source-projection.json` preserves original skills/script blob IDs, script hashes and table physical rows. Only this finite numeric source projection is included; no Lua script, frozen commit or constructor is imported or executed.

`OriginalSummonDurationInputs` deliberately accepts only those three skill IDs, selector **0x14 (decimal20)** and levels1..6. It is not a live KSkill loader and does not claim cache/BASE script success. In particular, skill370 and skill695 do not get this duration by fallback.

`SummonDurationSelector.Read6ab57e` restores actual virtual-slot20 ordering: invoke slot18 first, then for nonnull context read current skill+8, then apply the context owner's1928 modifier map with type1 and selector as effect key. Null context returns raw without reading those dependencies. Existing `SkillModifierMap.Adjust` supplies cc214e wrapping DWORD multiply, signed division toward zero and flat addition. This is not STATE type0 and not an unmodified table lookup.

The executable test connects original raw28800 -> live finite owner modifier map -> actual728214 -> held target deadline. Owner maps and target objects are explicit isolated fixtures, not discovered live NPC state. It varies all18 original skill/level pairs, flat and percent overflow/negative cases, two activation modes and multiple effect values. Missing modifier tests use explicitly complete empty observations, never an unknown live map. A raw-getter mutation verifies the skill key is read afterwards. Other type/skill entries must not leak into duration.

## Evidence and boundaries

Complete6ab57e FDE `[0x6ab57e,0x6ab5f7)`121bytes SHA256 `1ec823a164835a393b008404204a81268cbbc38edefb9f349d136d502981b257`; original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Handler728214 is independently pinned in the preceding component report.

The original manager and slot28 loading/cache flow remain external. A real associated record must actually select367/371/375 and the loaded BASE must match the pinned source. Final effect347 input still requires its own factor/modifier/admission/registration path; tests intentionally label it supplied rather than treating original Z as final. No current Host, NPC pool, network delivery, original script execution or full combat-loop closure is asserted. The nonnull replacement40-field crossing remains stopped at B50.

## Verification

The new component passed **7,217 checks**, exit0 in3.01seconds, including fresh SHA256 checks and literal BASE-declaration checks on all three original scripts as read-only bytes. Scripts were not executed or copied into this commit. Run the test with one argument: a directory containing the three blob-named `.lua` files identified in `source-projection.json`.

The existing full347/reached-B58 test passed **1,357 checks**, exit0 in3.01seconds after adding the modifier dependency. Both used the unchanged shared-lock bounded guard:120seconds,1024MiB group,768MiB process, no guard trigger. Machine-readable result files preserve exact commands and observed resource metrics. These focused checks do not validate a live manager, actual owner modifiers or full Host execution.
