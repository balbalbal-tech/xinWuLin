# Original cast-effect binding adapter

Preferred control-flow authority: [jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8](https://github.com/balbalbal-tech/jian2Code/tree/28a9d045635b830e32b03ef55364de13c1c4f6d8). The 51 source files in OriginalCode are byte-exact, noncompiled `.txt` copies; manifest.json retains Git blob SHA, SHA-256, original path and permanent URL. They were independently verified before copying. No decompiler body is compiled into the port. Asset provenance remains the separate jianxia2 asset pin already recorded in Source/provenance.json.

## Implemented

- SourceCastEffectBinding independently parses all 12 original fields, ampersand alternatives and semicolon instances. Defaults match ParserCache: follow false, NoRotation true, duration/scale/delay zero, absent target/socket null. Invariant-culture parsing and rejection of nonfinite/negative timing are deliberate defensive port choices.
- SourceCastEffectPlayer is a reusable presentation-only Node with a main-thread API. Register a dependency-closed, bounded asset factory; Activate a monotonically newer context; call PlayBeforeAnimation with an already-authorized presentation event. No server gameplay identifier or damage clock is introduced.
- Captures all self/target socket positions before animation. Non-follow instances live at captured world positions. Follow instances are children of resolved sockets; NoRotation forces world identity at each update. delayTimeGetPos deliberately re-resolves the socket when delay expires. Source coordinates reflect Z at the Godot offset boundary.
- Each descriptor has independent delay, root age, source duration cap and owned node. Cancel, logout/invalidation, actor/socket exit and re-entry fence old requests; repeated events do not allocate again. A factory that retires its own context cannot attach a stale result. Receipts/cancellation and active instance capacity fail closed.
- Generic cast meshes use source `modle`/order0 through the existing compositor's model-layer8 mapping. Existing Hurt11069 compatibility order32767 is unchanged and remains explicitly NEW behavior.
- Original GoLifeTime actively invokes its callback and AddressableManager.Destroy. The old README statement that destruction was commented out is corrected. Existing Hurt expiry remains1.5s; QueueFree rather than original pooling is still a port difference.

## Explicitly unsupported

- No production cast resource is automatically admitted by name. Registration requires the caller to supply an actual dependency-closed implementation; the adapter itself is reusable infrastructure, not a claim that missing assets have been reconstructed.
- `sfx_sl_skr3001_sf` is always rejected because its live suduxian1 mesh GUID `0000000deadbeef15deadf00d0000000` remains unresolved. The skill34 descriptor is parsed and tested separately; no quad substitution, partial emitter omission or skill34/175/176 activation occurs.
- Nonzero authored scale, configured Euler rotation and directional offset currently reject explicitly. Original multiplicative EffectInstance.SetScale and RotationReal semantics need validated adapters; silently applying a generic Godot transform would overclaim parity.
- Missing actors/world-only target positions, missing named sockets and hierarchy-not-ready retry are not implemented. This port rejects instead of applying the original mesh-root fallback or0.75s retry.
- Async resource loading, native Addressables pooling, weapon-trail activation, missile trajectories/end effects, audio and shader/billboard parity are outside this bounded player. Registered factories are synchronous and main-thread only. Pending-delay cancellation and reentrant stale completion are covered; arbitrary asynchronous callbacks are not advertised.
- Root lifetimes must be positive and supplied by the admitted asset. No unbounded loop is inferred; configured duration is capped by actual root lifetime.

## Acceptance interpretation

The new suite exercises source parser defaults/all fields; read-only skill34 dual-hand descriptors; actual imported avatar hand positions before the animation callback; detached/following transforms; delayed snapshots/re-read; independent expiry; cancel/repeat/logout/despawn/re-entry; reentrant stale factory retirement. Transform-only fixtures are empty Nodes, explicitly not skill34 visuals. Existing original11069 renderer is tested with a moving and turning real target, including the unchanged `$hit/0` attachment and1.5s expiry. Rendered screenshots only claim the existing11069 component, never the blocked skill34.

No original GS executable, stopped NPC/Lua work, gameplay authority, Route4/302, user computer, GitHub or Library publication is changed.

Socket-hierarchy exit immediately cancels pending and active owned casts even if the socket is re-added before the next frame. Canceling an already-launched detached snapshot on socket replacement is a conservative NEW port ownership policy, not a claim about original Unity behavior.

## Source-to-port review anchors

- [ParserCache.cs:82–160](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/ParserCache.cs#L82): field order/defaults; mapped to SourceCastEffectBinding.Parse.
- [SpellExhibitionMgr.cs:164–208](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellExhibitionMgr.cs#L164): PlayEffect precedes PlayAnim; mapped to PlayBeforeAnimation.
- [SpellEffect.cs:353–469](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellEffect.cs#L353): actor/socket lookup, pre-delay snapshot and world versus socket root; mapped to preflight/captured position/delay re-read.
- [SpellEffect.cs:472–571](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellEffect.cs#L472): NoRotation, follow local zero, duration and modle/order0. Unsupported scale/rotation/trail paths are explicit above.
- [SpellEffect.cs:334–337](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellEffect.cs#L334): repeated world-identity enforcement for generic cast effects.
- [GoLifeTime.cs:11–17](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GoLifeTime.cs#L11): active callback then destruction; corrected prior extraction attribution.
- [HealthComponent.cs:131–160](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HealthComponent.cs#L131): separate Hurt binding at defender hit child, not generic cast semantics.
