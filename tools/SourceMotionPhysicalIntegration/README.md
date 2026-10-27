# NEW client-only source-motion integration candidate — r2

This isolated candidate extends the accepted physical Guide1203 client. It preserves the complete prior candidate at `new-world-source-motion-host-20261026` (manifest2e2b223b…) and repairs the evidenced imported-track contract failure from actual run213557; prior failed evidence is not overwritten. Host, wire protocols, HP, death/life authority, rewards and quest rules are unchanged. Not installed into accepted/default profiles. No engine/listener or Git/upload was run by this lane.

## Launch contract
Use `build/client` as the Godot project and the existing accepted Guide1203 Host. Add **only to the client**:

```
--configured-world-source-motion new-server-receipt-source-v1
```

It requires the existing explicit NEW combat options; Guide1203 is optional and unchanged. Omit this new flag to preserve the original hero initialization/HP-only combat display. Never pass the client-only flag to the Host. This is a NEW temporary presentation rule, not original combat recovery.

## What is admitted
- Authentic source male1011 `act_k1_m1` empty-hand animation:123 source transform channels,41 paths,1.0666667s complete key extent; source serialized stop1s. Never substitutes the embedded sword `attack`.
- Wulai placeholder monster10019 `hurt`/`death`:99 retained GLTF channels each; actual Godot4.6.3 import optimizes constants to22 hurt /25 death tracks, each31 keys and1s. The prior candidate incorrectly required99 runtime tracks and therefore rejected target playback. The r2 gate uses the exact observed imported track binding contract rather than accepting arbitrary smaller counts. Seven Nub paths /21 channels are absent from the retained rig. No claim to a fully recovered Wulai skeleton, original Unity interpolation or gameplay timing.
- New presentation begins only after matching accepted server Committed receipt and the upstream authenticated7-page/210-row complete HP snapshot has been applied. Request alone/HP alone/rejected/unknown responses do not animate. The animation cannot produce damage, death, quest credit or rewards.
- NEW timing starts hero attack and target hurt/death together after the receipt, not original cast/hit timing. A dead target remains server-dead/non-pickable, with a NEW clip-length corpse visibility budget. No invented audio, effects or retaliation.

## Isolation and presentation ownership
Only this flag calls `InitializeNewWorldMotionHero` via the normal native initialization API. The candidate uses the existing Zhanmo animation lease, and `SourceSkillHoldsAnimation` protects it from ordinary ActorView idle updates. No private native flag hack. Input/GUI, focus loss, close, NPC, movement, map/connection retirement cancel the display owner before new action/actor replacement. Request sequence high-water lifetime is preserved across reconnect in both gameplay and motion models.

Source projection(-60°), model transform, default scale1, last-navigation facing and Actor root/feet render-order ownership are retained. No face-target offset or root-motion displacement is invented. Exactly one prior-style hero name label is restored; no extra HP bar/ring. Skeleton pose rendering and actual feet/scale/facing still require root engine/GPU QA; metadata alone is not proof.

## Files and verification
- `results/complete-resource-closure.json`: complete baseline asset inventory plus all12 source-motion dependencies, transitive male/Wulai glTF buffers/textures, the original external `SkillVisual/Unarmed/Source/unarmed-m1.json`, and each missing-dependency negative test. The duplicate JSON under `SkillVisual/NewWorldCombat/Source` uses identical verified bytes.
- `results/options-tests.log`: explicit flag and default compatibility tests.
- `results/motion-tests.log`:488 source receipt/lifecycle/curve/corpse assertions against candidate physical sources.
- `results/import-contract-tests.log`:33 strict imported-contract checks plus2 root actual-import descriptor fixture checks. `results/import-contract/actual-import.json` retains the real root diagnostic; `omitted-source-vs-rest.json` verifies source constants/rest offline, not runtime pose correctness.
- `results/static-boundaries.json`: source/lifecycle/render ownership checks; not a runtime claim.
- `results/client-build.log`, `client-pdb-proof.json`, `script-path-proof.json`, `debug-stage.json`: actual physical client build evidence.
- `manifest.json`: final immutable candidate pins for root QA. `results/r1-history-integrity.json` proves prior candidate source and binaries remain intact.

Mutable source/config/code-folder JSON files are independent copies. Only immutable baseline assets are hardlinked to avoid duplicating1.5GB. This lane never modifies linked assets. Accepted baseline source/assets/DLL/manifest pins are reverified.

## Required root runtime acceptance
Use ordinary pointers/menus, not hidden gameplay hooks. Record actual male skeleton bone pose at multiple times during123-track source playback; compare to source sample, prove it is not idle and not overridden by ActorView._Process. Observe the Wulai22/25 imported tracks actually advance and independently compare all99 retained source channels (including optimized constant P/R/S) against the real nodes/bones; HP0 is immediately Dead/non-pickable while corpse hides after actual clip length; respawn cancels the old life window. Measure stationary hero/target logical positions, scale, last-navigation heading, feet anchor, one label and render-order ownership. Exercise repeated input, movement, GUI/map, focus, close/reconnect during playback and a late receipt after cancellation. Then run accepted1201→1202→1203 total920/restart regression on unchanged Host. Windows/GPU and original complete combat remain NOT_RUN/not recovered.
