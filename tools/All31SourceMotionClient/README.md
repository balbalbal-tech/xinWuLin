# NEW All31 server-receipt source-motion candidate

Independent overlay on `new-world-all31-integrated-host-20261026` (b7aa79 baseline). No frozen base changed. This new binary still requires its own real-engine acceptance; previous map1 motion results do not establish All31 behavior.

Enable only with existing explicit All31 gameplay options plus:

```
--configured-world-all31-source-motion NEW-all31-receipt-source-finished-v1
```

Default All31 remains HP-only; old map1 motion/Guide/readonly defaults remain unchanged. This client display option does not change Host, wire, save, damage, HP, generation, rewards or respawn policy.

## Actual integration

- Main invokes correlation only for gameplay-model admitted AttackResult, and only after the entire authenticated/source/hash-verified health round has atomically published **and actor HP has been applied**. No raw page/receipt-only damage inference.
- Map/runtime-map/epoch/local connection/instance/registry subset/life/request/checkpoint are fenced.9 readonly source entities never resolve as attack-animation targets;12 empty candidate maps cannot produce cues. Counts are map-registry based, not210.
- Standard native hero initializer, one name label, original unarmed123-curve sampler and exact source JSON are reused. Target source is the verified Wulai placeholder, not a claim all original monster models exist.
- Hero uses public `FacePoint(heroParent.ToLocal(target.GlobalPosition))` after authoritative cue: normal render coordinate transform, no direct heading/position writes. Actual facing, foot placement and unchanged server/logical position remain engine assertions.
- Wulai hurt/death uses existing strict imported22/25-track contracts (1s/31keys, exact paths/types/times), source99 channels.7 missing Nub paths/21 original channels remain disclosed. No generic count relaxation or Idle-as-attack.
- Death visibility has no wall-clock expiry. The actual AnimationPlayer signal captures full owner (actor/player IDs, scope/life/request/revision/ordinal). It must still be visible/serverDead at signal; the hide is deferred until signal observers have run. Only matching signal can naturally finish. Pause/stop/empty CurrentAnimation never count as finish.
- Same-life unrelated full health can reassert owned corpse visibility. Respawn, map/session replacement, any new pressed input, modal/NPC/portal/movement, focus/close and node exit cancel owners separately. Cancel may hide a dead body immediately, labeled cancellation—not natural finish. Old deferred callbacks cannot hide a new life/owner.
- Sources use NEW receipt-delayed timing, not reconstructed original GS combat, damage windows, retaliation, root motion or skill timing. No animation frame changes gameplay state.

## Validation / integration handoff

285 pure assertions (includes mode exclusivity and null-owner fail-closed);15 static boundary checks. `evidence/full-build.log` records actual full compile result. Initial missing-reference staging failure retained separately; original DLLs existed and were subsequently copied, not regenerated/faked.

`build/source-pins.json` pins1178 compilation/embedded inputs (1171 C#,7 embedded). `evidence/source-motion-resource-closure.json` pins13 actual consumed source-motion dependencies copied from baseline. Other scene/UI assets must be staged from b7aa79's full closure by the integration owner before engine use. Never infer resource absence from an unstaged copy.

Engine acceptance must separately exercise normal mouse combat, source123/99 numeric poses, real finish-before-hide order, pause/stop/no fabricated completion, hurt→death rest restoration, cross-map/connection/cancel/rebirth callbacks, readonly/empty maps and unchanged HP/position. All31 base acceptance is a prerequisite, not evidence this new binary passed.
