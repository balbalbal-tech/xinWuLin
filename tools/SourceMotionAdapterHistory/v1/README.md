# NEW source motion candidate (not installed in accepted profiles)

Presentation-only, no protocol/server/HP/reward changes. Frozen 1203 and default clients remain unchanged. Root alone runs actual engine.

## Proven source
- Original repository `balbalbal-tech/jianxia2`, commit `10997606fbcb870f23762487239e6a5fa9f7db72`; four `.anim` exact Git blobs in `evidence/source-audit.json`.
- Empty-hand male1011: original `act_k1_m1` (mobile11001),123 transform curves/41 source paths,1.0666667s full key extent; source serialized stop1s. NOT embedded sword `attack`/`act_j1_m1`.
- Reused existing `endurance-camp-host/checkout/client/SkillVisual/Unarmed/Source/unarmed-m1.json` original bytes SHA256 `e571a696d2af0c81300a7b6a783cf36a8062ff69c53e9bfa08666a8f230a2d30`. Independent fresh `.anim` export matches all source curve keys, tangent weights/settings; only JSON ordering differs. Missing staging was not missing original source.
- Wulai placeholder monster10019: actual `hurt` maps hit181 and `death` maps die267,99 retained channels. Seven Nub paths /21 channels are absent from retained Wulai rig; explicit partial skeleton limitation, not a fully reconstructed original rig. Imported hurt/death each last1s (source serialized stop1s; final hurt key0.73333335s, death0.90000004s). Existing converted GLTF LINEAR sampling is reused, not a claim to original Unity interpolation or GS duration. Source attack274 audited but not used as monster retaliation (no server retaliation receipt).
- `evidence/runtime-resource-pins.json` pins all model, BIN, PNG and code-folder JSON dependencies. Actual current male GLTF736301B and BIN1460480B, not obsolete TrainingAssets descriptive bytes. New loader uses **HasVerifiedLoadedSource** exact consumed-file Gitblob proof plus JSON SHA; weak legacy HasExactLoadedSource alone is insufficient.

## Display contract / future integration
1. Enable only a new explicit local source-motion candidate flag that requires existing server combat mode; do not alter default31/accepted1203. Root permitted regular `InitializeNewWorldMotionHero(id, authenticatedTitle, color)` native init, never private flag mutation.
2. After authenticated Join, full roster, and first accepted complete health, construct `NewWorldCombatMotionScope(localConnectionGeneration, mapEpoch, combatClient.InstanceId)` and `Bind(scope, hero, id => presentation.ResolveNewWorldMotionTarget(epoch,id))`. Add display controller to tree. Do not re-Bind every snapshot.
3. On real user target attack after ordinary permission gates and before SendAsync, call `Issued(scope, request, combatClient.Published[id], combatClient.PublishedRevision)`. Existing NPC/portal/UI priority unchanged. Request alone never plays or damages.
4. Only after existing combatClient.AcceptResult succeeds, call AcceptedResult. Rejected/Unknown produces no playback. Only after AcceptHealth publishes all210 validated rows and ApplyNewCombatSnapshot succeeds call AcceptedFullHealth. Correlation requires exact seq/epoch/worldrev/instance/life/targetrevision/committedrevision and actual HP decrease. Respawn-only HP produces no attack.
5. On movement / other UI action cancel old owner BEFORE issuing the next input. Close/FocusOut/WorldMap/profile/map/Disconnect invokes Cancel or Clear as appropriate. Clear before actor replacement. New authenticated session gets new scope; never replay old sequence. Motion and combat model must share one sequence lifetime: both preserve their high-water counter across Bind/Clear/Reset. Full210 rows are not by themselves source proof; only upstream fully authenticated7-page/hash/source admission may call this API.
6. Actual server-dead state remains Dead immediately. Verified death visual may be visible for its actual imported clip duration; this NEW corpse window is non-pickable and writes only visibility/playback. Respawn cancels old life window. Animation end never emits death/HP/quest/reward.

## Visual differences and safety
- NEW timing starts empty-hand/hurt/death together **after** correlated server result+completeHP, not original chant/cast/hit timing; no animation-event gameplay; no audio guessed.
- No root motion applies to Actor GlobalPosition/DesiredPosition. Existing curve sampler changes only original skeleton/model child poses; actor navigation remains server state. Initial pose projection(-60deg), original model transform, facing scale1/heading0, source mesh registration and feet-root render order unchanged. Native initialization omits old demo ring; candidate restores exactly one prior-style current-name label, no extra HP bar. Runtime feet/camera/render proof remains root QA.
- Unavailable exact source/rig falls back explicitly to HP-only diagnostic; never substitutes Idle as attack.

## Checks
- 488 pure receipt/lifecycle and original curve sampler assertions;90 changing scalar curves.
- 13 static actor-position/render/name boundaries.
- 6 GLTF embedded actions have finite time/values, dynamic channels, valid actual nodes; offline bone/channel evidence, not engine playback.
- Full GodotSharp client compile staged in `compile`, no engine.

Pending: root baseline selection + future explicit flag/Main hooks, actual123 bound-track probe and stationary logical position assertion, death-hide/respawn/old-owner pointer QA. This package is a compiled display adapter, NOT a claim that the accepted runtime already plays these motions.

Read-only QA metadata on Actor: `new_world_motion_source`, `new_world_motion_bound_tracks` (actual initialized sampler/animation count), `new_world_motion_request`, `new_world_motion_combat_revision`, `new_world_motion_target_life`, `new_world_motion_map_epoch`, `new_world_motion_connection`, `new_world_motion_cancelled`, `new_world_motion_age`. These diagnose playback; they are never authoritative gameplay inputs.

Independent review fixed an unrelated-fullHP visibility overwrite: a pure same-life corpse budget reasserts visibility after base HP application, expires by actual imported duration, and cancels on new generation/cancel. No gameplay life is resurrected.
