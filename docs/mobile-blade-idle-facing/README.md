# Confirmed blade action idle facing

## Original and current evidence

Pinned original jian2Code28a9: AutoState.GetSpellTarget Enemy branch and CastNextSpell4AutoCombat (964–1034) select an actual hostile target, then call HeroController.CastSpell. HeroController350–388 sets DirectionReal from target.PositionReal minus self.PositionReal before187. LocatableController146–173 stores that direction and updates mesh rotation. SpellExhibitionMgr.SpellStop111–163 changes direction only for non-Hero; its Hero termination changes foreground casting and returns to Normal_Stand without restoring an old movement tangent. AnimationComponent.EnterState337–411 chooses body*10000 + real equipped3rdClass*100 + state; new movement owns its direction in MovementComponent.

Current107: targeted187 and193 already carry the correct direction. The live source animation lease prevents idle animation/facing override while active. EndZhanmoAnimation correctly selects the current blade class4 stand/run;1001 uses10400 d_stand2_m1 and10403 d_walk_m1. No missing clip or empty-hand substitution was found.

One confirmed code-path defect: RepeatedPath.ClearActive preserves its last route direction. AdventureView.ApplyMobileMotion and ProcessMobileCamera apply that same idle direction every frame. SetMobileMotionHeading protects only an active source sampler. At the1s sampler endpoint or matching197, the next idle frame overwrites the confirmed cast facing with the old route tangent. This does not justify changing damage, movement protocol or all skill priorities.

## Implemented narrow correction

Only an admitted blade193 may establish an actor-local idle-facing owner, using the existing exact facade/connection/map/Hero/target creation checks. A real moving update or an explicit SetSourceHeading revokes it; scope cleanup clears only its exact token and stored actor. Matching Hero197 still retires animation only and never applies remote pose. Other skills do not opt in.

This bounded Repeated profile does not admit owner51 (51 is remote-only and rejects self), and incoming owner49 remains an explicit violation. Outbound real49 and a new route direction retain their existing writer/consumer semantics. No server metric direction or position is changed.

## Finite node plan

Baseline production is exact107. The new QA uses original male/1001 nodes, the source1038 sampler and synthetic admitted receipts. It checks real blade run → stop → actual193 source action →1s endpoint → first idle → matching197 → fresh blade run/stop. Baseline must reproduce the old idle snap. Fixed extends the same scene with old/current token retirement, explicit heading and same-GUID replacement actor checks. The test dynamically calls the new narrow API only in explicit fixed mode so baseline cannot silently run modified production.

Run only after the integrator grants the sole SDK window: incremental Godot build, then JIANXIA_BLADE_IDLE_FACING_EXPECT=baseline or fixed with res://QA/BladeIdleFacingProbe.tscn. No Host/TCP or full combat matrix; no map GUI/visual acceptance claim. Both necessary incremental builds completed0warnings/0errors. Baseline14 and fixed18 original-node checks completed with natural exit0. Both node logs retain an ObjectDB exit warning; this patch does not claim to resolve that separate cleanup warning.

The baseline actually reproduced the90° target-facing →0° old-route snap on the first idle frame after the1s action endpoint. Fixed retained90° through the endpoint and matching197. A fresh moving update took ownership at−90°, using the real blade d_walk_m1; its stop returned to real d_stand2_m1. Additional fixed checks covered stale-token cleanup not clearing a newer owner, current-token scope cleanup, explicit SetSourceHeading revocation, and a same-GUID replacement actor starting without old ownership.

Each phase locked4 evaluated projects/982 existing source-project inputs,15 runtime inputs (13 originals plus QA/scene), and891 actual CoreCompile items. Baseline had4 new QA/doc candidates; fixed had7 total leaves including the three exact production changes. All applicable final inputs were rehashed unchanged. Production and QA needed no runtime revision. These are original actor/sampler nodes with synthetic admitted receipts, not a fresh TCP or map GUI test.

The current demo's NEW idle-only cast admission is unchanged: run → stop → cast, then a newly requested run. This does not implement original auto-approach/automatic repeat attack, change the repeated path writer, create server51, or apply197 pose to Hero. Late193 remains rejected by the existing current scope/Hero/target creation and serial gates before the adapter can establish any token. Only the already confirmed blade193 renderer opts into this local presentation correction.
