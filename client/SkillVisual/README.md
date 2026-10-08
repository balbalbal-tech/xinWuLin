# Original active-skill visual adapter and NEW whole-cast ingress, 2026-10-07

This candidate preserves the bounded NEW GS35 first-stage → Unity11069 罗汉拳 compatibility mapping and adds a separately named NEW seven-level whole-cast policy. Complete original active skills remain 0: ordinary acquisition, original177/178 visual bindings, other bodies and the full native gameplay contract are not complete.

## NEW seven-level whole-cast presentation boundary

`new-gs35-seven-whole-cast-v1` is distinct from the unchanged primary-only policy. Root35 accepts the authoritative current skill level1–7 and target MaxHp1–10000. A whole cast owns one root Cast/Chant, main impact slots1 and optionally2, and one selected logical child177 or178 in slot3. Each server Damage/Hurt/Death receipt carries the same deterministic `CastId:slot` ImpactId. Packet admission advances a running HP only for Damage, verifies matching Hurt without a second subtraction, and ties Death to the latest lethal pair. A Miss does not cancel the remaining whole cast; Interrupted is followed by one Completed terminal receipt.

The existing verified Unity11069 Chant is played once per root Cast. Each real main-stage Hurt can use the verified original impact effect. This repeated dispatch is NEW compatibility behavior and is not proof of an original Unity whole-cast timeline. Stage177/178 has no copied Chant, no copied main effect and no invented skill resource. Its visible label is “177/178仅逻辑阶段；原视觉未绑定”; its genuine server Hurt and Death events may use the already verified shared monster hurt/death clips. The UI always displays complete original active skills0.

A reconnect, accepted replay or event-history gap reconciles the current server snapshot, finds the original pending Cast and seeds already-observed main/child receipts without playing them. Future receipts still produce their own permitted reactions once. A positive-HP `despawned` target is hidden without inventing a Death event. Child dispatch levels are validated independently from the root admission level because the server resolves the child’s current level at dispatch.

New focused envelope/receipt cases live in `../QA/ActiveSkillEnvelopeChecks.cs`. Adapter cases live in `QA/LuohanUnityVisualAcceptance.WholeAdapter.cs`; these are explicitly synthetic component tests. The existing live acceptance path detects the whole policy and checks server-driven child dispatch, ImpactId pairing and single completion. Runtime results for this candidate must be reported separately from the historical primary-only evidence below.

## Restored optional NEW impact placement

The approved recovered placement overlay is merged without replacing the whole-cast adapter. This candidate's `project.godot` selects `new-monster10001-body-anchor-v1`; `raw-source-v1` remains available and is the low-level default. The UI explicitly labels fixed placement as NEW. The fixed effect-root translation is (-0.7100001,-0.042,-0.51811266), restricted to monster10001, unit scale and the existing60° source projection. Finite-value, scale, source-anchor and projection guards run at admission and throughout effect lifetime. Unsupported changes retire the effect rather than dynamically recentering it.

Only the effect root translates. Original mesh, child-layer relative transforms, source texture and authored curves stay unchanged. This is an approved presentation adjustment, not an original-correctness or native Unity parity claim. It applies only to main35 impacts; child177/178 still has no skill VFX binding. Current compilation, component checks and actual render evidence must be regenerated; previous videos are not evidence for this candidate.

## Original visible resources

- Exact skill_sl_3011_m1 clip: 123 original transform tracks across 41 source paths; raw position/quaternion/scale keys and tangents are sampled on the verified original player1011 model. No generic attack alias is used.
- Exact sfx_sl_skr3003_hit prefab: four enabled, active mesh emitters, two particles each, at 0/0/0.2/0.4 seconds, 0.2 second lifetime. Dedicated pfq_yanwu_11 source mesh, original negative UVs, original 烟雾1_13 PNG, original 4×3 sheet progression and original size/angular-velocity curves.
- Default root particle renderer is enabled but has original maxNumParticles=0. Its missing built-in material does not make the four real visible mesh paths unavailable. It emits no replacement particle.
- Source UnlitTransparent uses straight alpha, no depth writes, no culling and white material tint. It does not consume vertex COLOR. Full source start-color and gradient modules are retained in the v2 profile, but adding their tint would contradict the supplied shader.
- Unity2021.3 RendererModuleUI at pinned b052b1fe38b45d5aefa609a115c626ed2e74f3a6 maps material slot0 to particles and slot1 to trails. The original TrailModule is disabled, so each original particle draws once. See ../../docs/active-skill/material-slot-proof.json. This is family source evidence, not China2021.3.45f2c1 native execution.
- Impact attaches to the actual target $hit/0. Original HealthComponent resets that child and instantiated effect world rotation to identity; the source local emitter positions and rotations remain intact.

All 18 original source files retain their exact original bytes, Git blobs and SHA256 values in Source/provenance.json. The v2 derived profile adds visible renderer flags, original material/mesh references, full source colors and disabled trail evidence. The converter and independent verifier live in ../../tools/.

## Real-event seam

ActiveSkillVisualAdapter is render-only. The authenticated ingress validates network records, owner/session/lifecycle, revisions, event ordering and positive committed damage before calling it. The adapter itself cannot authenticate a server.

1. Activate a new SkillVisualFence(character, localSelectionEpoch, lifecycleRevision), then bind the real caster/target entity+generation keys to their imported ActorViews.
2. A live accepted Cast event for root35/stage35/source11069 starts the original Chant once. The exact NEW contract is new-gs35-l1-primary-type1-fetter-host-v1.
3. The separate authoritative Damage event marks the admitted hit only; it creates no VFX and subtracts no HP.
4. Only a later distinct Hurt event for that same cast/target creates the dedicated original VFX and original target hurt clip.
5. Only a later distinct Death event starts the original target death clip. A snapshot, HP difference or local timer never invents an attack or hit.
6. CancelCast, RetireActor and Invalidate handle interruption, actor generation replacement, page exit, logout/disconnect and stale callbacks. Replayed events and casts do not restart clips or allocate particles. Event receipts are bounded and fail closed rather than evicted.

A live accepted in-memory prefix still plays once when Saved=false, while the client displays an explicit unsaved warning and disables further casts. A recovery Changed updates save status only: its already consumed event IDs do not replay. Rejected casts never play; historical/reconnect snapshots never play old events.

String server CastIds remain intact. A collision-free local increasing ordinal is used only to drive the lower-level renderer. No state103 status VFX or GS177/178 root-clip replay is supplied.

## Explicit world-render integration repair

The first real-world run exposed an occlusion absent in the isolated component scene: prefab sorting layer0/order2 placed the original mesh bursts underneath reconstructed map sprites. The production adapter now explicitly applies recovered EffectInstance.RestOrder values ("modle", order32767; model-layer index8 in this port). Calling that reset at this new world-compositor boundary is NEW compatibility behavior: the recovered HealthComponent→AddressableManager path does not prove its native invocation. Original prefab layer0/order2 remains the low-level module default and original bytes are unchanged. This repair changes compositing order only; it does not modify mesh, geometry, source positions, scale, UVs, tint, blend, authored curves or lifetime.

A verified still-pending snapshot can seed cast identity without replaying Chant. Only subsequently arriving real Damage/Hurt events can then trigger their permitted impact; each whole-policy ImpactId is distinct. Historical resolved events still never play.

## Explicit port differences

- NEW GS35 first-stage ↔ Unity11069 mapping; no identical skill-number, child-stage, full GS combat or original-wire claim.
- NEW clip endpoint is actual raw-key extent 0.4666667 seconds. Serialized stop1 is retained; native clip.length and original ending caller remain unresolved.
- Source-backed root expiry at1.5 seconds: preferred jian2Code@28a9d045 GoLifeTime actively invokes callback then AddressableManager.Destroy. The older extracted copy with commented-out destruction is superseded. Godot QueueFree instead of native pooling remains a port difference. Visible original bursts end at0.6 seconds.
- Godot source curve evaluation, particle scheduling and floating-point results are not certified native Unity bit equality.
- Only original male1 clip has an admitted binding. Unsupported bodies, absent target source anchors and absent original hurt/death clips fail closed. No source sound catalog playback is claimed.

## Verification

python tools/export_luohan_visual.py regenerates derived data from preserved source bytes. python tools/verify_luohan_source.py independently compares all source hashes, renderer flags, mesh/UV/index data, full curve keys and animation tracks. Current report: ../../docs/active-skill/source-validation.json.

The existing LuohanUnityVisualAcceptance scene is retained for component regression. Its previous historical pass belongs to its original candidate. Engine tests and real-server rendered evidence for this new candidate must be recorded separately; source checks alone are not runtime or video acceptance.


## Historical primary-only reviewed evidence (2026-10-07; predates whole-cast changes)

The final client build has zero warnings/errors. The same client DLL `8ef96e38a85b8246a680cdf0445b310422c69dda50d412bd2f4de35ada4111fb` passed183 real X11 component assertions,31 pure malformed-envelope checks,21 real production GameConnection/controller checks, and21 additional real save-failure/recovery checks. These are separate scopes, not a count of completed original skills.

`../../docs/active-skill/client-visual-validation.json` identifies the exact reports, source/DLL hashes, visible frame evidence, original-anchor geometry and limitations. Normal source video is `../QA/active-skill-results-20261007/live-r2/luohan-real-server.mp4`:24.24seconds,60 actual rendered frames, real captured frame timing, no interpolated art. The input PNG height was odd; H264 export only pads one bottom pixel.

The original world effect is visibly above map sprites in live-r2 frame000009; source monster death reaches its original terminal pose in frame000031. Earlier live-r1 is retained as a visual failure because map layers concealed the mesh effect despite valid gameplay events. Its state counters are not treated as visual proof.

The independent test host failed exactly one accepted-cast checkpoint and one nonzero-impact checkpoint. Saved=false reached the actual client twice, set the warning/disabled-control bindings twice, and recovered on the same event IDs without replaying Chant or Hurt. Both recoveries occurred within a single client processing frame (roughly0.3–1.8ms), so no independent warning raster frame was captured. The fault hooks are test-only; no production fault opcode was introduced. Flags were removed and the host exited cleanly.

Keep third-party Unity reference source copies as local audit inputs; the deliverable needs only its public URL, pinned commit/blob, line references and our conclusion unless redistribution permission is separately established. Original user-project source/asset closure remains preserved.
