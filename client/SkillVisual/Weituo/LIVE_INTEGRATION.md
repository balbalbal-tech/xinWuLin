# GS38 / client11072 live source layers

This addition attaches source presentation to existing `ActorView` instances. It never instantiates either standalone preview, another player, or another target. The original Ready/Hit profiles and four PNGs are unchanged.

## Controller API

`WeituoUnityVisuals` is a thin, manually advanced `Node`.

- `Begin(long owner, ActorView caster, ActorView target, Action<long> castPoint, Action<long> retired)` admits a strictly newer owner on exact loaded native male1011. The actor issues a separate monotonically increasing animation lease.
- `Advance(owner, delta)` samples all123 original curves, advances Ready, and invokes Cast once at the NEW166ms table-default presentation point. A frame crossing that point advances a newly created Hit only by the remainder after166ms.
- `ShowImpact(owner)` is one attempt per owner, only after Cast is due. The caller must already have verified this Saved receipt's nonzero Damage and matching Hurt. The method does not inspect HP, invent hits, execute a second attack, or authorize gameplay.
- `Retire(owner)` cancels the exact current owner, hides geometry synchronously, stops audio, and releases the callback once. Actor tree exit, caster death, changed actor parent, interrupted animation lease, or the final1.666s presentation endpoint also retire it.
- `Active`, `CastOwner`, `CastDue`, `Age`, `ActiveNodeCount`, `HitSoundCount`, and `Diagnostic` are read-only. Counts of Chant/Ready/Impact and narrow inspection properties support native verification.

The receipt adapter must retire on a superseding cast, session/map/combat epoch change, or target generation replacement. Generation is not an `ActorView` property. Target death after the confirmed impact is allowed through the original Hit root's1.5s lifetime; it must not be mistaken for an actor/generation replacement.

## Original layers and explicit compatibility choices

- Animation: original `skill_sl_3008_m1`,123 source channels; Hermite source curves and reflected quaternion conversion. Source key extent0.6s, serialized stop1s. Playback1x is NEW; no generic attack alias or m1-to-female relabeling.
- Ready: `sfx_sl_skr3008_sf`, original mesh, emitter, size curve,0.3s particle and1.5s root. It follows the verified caster model origin with world identity root rotation, matching source self/follow and default noRotation semantics.
- Go: `sfx_sl_skr3008` remains unbound. There is no proved Addressables alias; neither `_sf` nor `_hit` substitutes for it.
- Hit: `sfx_sl_skr3008_hit`, exactly seven capacity-one particle nodes plus the unchanged zero-capacity definition. Original three meshes, three materials, three textures and source timelines are reused. Slot1 is a disabled trail material, not an extra pass.
- Targets: exact loaded monster10019 raw `$hit/0` at local zero, and exact loaded monster10025 raw `$hit/0` at `(0,.0076,-.0255)`. World-identity reset follows recovered HealthComponent. No monster10001 or body/foot correction is used.
- Sound: original8072-byte `assets/audio/wtq.ogg`, SHA256 `86d1c6e3f2330c602945e1a6d5775051b7638f6668fb70e4b89d571568417a18`; original Git blob `b96a31b1668edf34ff6f243315ef852ea2bc9363`. Trigger is once at the confirmed damage presentation point. Master-bus playback/mixing is NEW compatibility; no source AudioController category or loudness equivalence claim.
- Scheduling: NEW table-default166ms point from `[0,166,300,0]`, not original phase packets or Lua stage overrides. Server remains the existing immediate single-impact proxy.
- Particle randomness: unchanged `NEW-preview-hash-annulus-v1` timeline, fixed explicit presentation seed11072; no owner/frame/gameplay RNG. Shape rotation uses the existing declared NEW ZXY convention. Original mesh/material/texture data do not establish Unity-native particle PRNG equivalence.
- Material conversion: the previews' existing texture/ST/tint, reflected UV and generated-mipmap conversion is shared by the live Ready/Hit helper. Godot mip/filtering and world compositor remain compatibility choices. Renderer source order0/1 for Ready and layer0/orders8 or1 for Hit are retained; native pixel verification is separate.

## Shared actor insertion points

The live layer itself only adds `ActorView.Weituo.cs`. Shared code must include `WeituoHoldsAnimation` in `SourceSkillHoldsAnimation`, and stop `_weituoSkillAnimation` in successful Luohan/Jiaye/Wenshu/Zhanmo handoffs and canonical hurt/death handoffs. Stop is lease-safe and cannot clear a newer action's playback.

## Verification boundary

The implementation worker checked unchanged profile/texture identities,123 animation tracks,48/117 Ready mesh geometry and seven nonzero Hit layers, and performed static API/lifecycle review. It did not start SDK, Godot, Host or TCP, so this file makes no build, native rendering or live-combat pass claim. Integration/native/TCP evidence belongs to the coordinating test run.

Runtime resource loading uses the fixed source paths, bounded reads and decoder success; original byte counts/digests are offline provenance/QA, not new runtime file-integrity gates. Existing pure profile parsers are reused unchanged.
