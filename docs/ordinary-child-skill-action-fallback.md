# Temporary action replay for dispatched child skills

## Source evidence

The pinned GS table at `docs/active-skill/gs35-source/original/settings/skill/skills.txt` (GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`) establishes the logical chains GS35 → 177 → 178 and GS36 → 179 → 180. The repository's recovered Unity presentation bindings identify root skills 35/11069 and 36/11070. They do not establish an independent action clip or Unity presentation ID for child stages 177–180. The table's shared missile IDs are projectile/effect configuration; this change does not reinterpret them as animation bindings.

## Current behavior

When the validated client adapter admits a `StageDispatched`/logical-stage receipt for a child of the same cast, it can replay the already bound root action clip on the caster. Root 35 uses the recovered GS35/Unity11069 motion; root 36 uses the recovered GS36/Unity11070 motion. The replay waits for an admitted child dispatch after a prior hit receipt. It does not create a hit, infer timing, or change server damage, movement, resource consumption, or safety gates. Historical receipts seeded from a snapshot remain non-playing.

`ActiveSkillVisualAdapter.ReplayRootActionForDispatchedChildStage` controls this temporary fallback and defaults to enabled for the existing opted-in compatibility profile. The root effect fallback after a confirmed child hit remains separately controlled by `ReuseRootImpactForConfirmedChildStage`.

This is an adjustable presentation approximation, not evidence of original child motions. Independent child action assets and a game-level animation acceptance remain unverified. The rule test covers the accepted root/child/contract combinations and opt-out; it does not render a Godot scene or prove the original animation semantics. Frozen historical QA inputs and source locks were not changed.
