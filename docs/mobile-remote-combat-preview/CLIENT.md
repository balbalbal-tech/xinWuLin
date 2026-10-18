# Single-skill remote Luohan preview

Local candidate only. Publication is paused. New default-off `RemoteCombatPreview` / `RemoteCombatPreviewAccepted`, `--mobile-remote-combat-preview true|false`; both login and resume negotiate. It depends on the existing practice / two-player cross-map audience. The observer need not have learned35 or enable its own LuohanTiming. Existing presets and saves are unchanged. This batch uses the existing two-player admission: Host `SendRemotePlayerCreate` rejects a second known remote player (`KnownPlayers.Count != 0`), and the client `RemotePlayerScope` has capacity1. Thus one current remote caster is supported; general multi-caster/MMO AOI is not claimed.

## Original and bounded adaptation

Fixed `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`: GameSessionHandler routes original193/194/195 into SpellExhibitionMgr for any known caster. Only its Hero branch invokes UI / foreground skill state; remote actors still use original animation/effect/audio. Original197 `SpellStop` has twelve fields ending in IsCanceled and InterruptBy, unlike the thirteen-field stage layout. Source pins accompany this document.

Only GS35→mobile11069 is supported here. Original Chant0 / Channel166 / Cast300 and existing actual400/900 damage remain unchanged.193 starts the original male1011 skill_sl_3011 sampler;194 has empty soundGo;195 has empty animIdGo and does not restart. Positive actual176 plays original Luohan impact/lhq.ogg. Actual zero176 is still a receipt but has no positive-hit sound. No local timer produces a stage/hit or infers completion.

The exact-known same-instance audience and server terminal-trigger timing are NEW adaptations; the original GS35 broadcast producer has not been recovered. Original197 layout is restored for this observer path. Normal resolution or this root killing its target ends with IsCanceled=false after the final176. Actual cancellation ends with true. The original scheduler / complete AOI remains outside this batch.

## Separate observation ownership

The new receiver is separate from the Hero-only pending/188 gate. It captures current remote caster and ordinary target entries, both creation identities, caster death identity, local scope and full82-refresh epoch, nonzero serial/instance. Only known male1011 casters and current practice targets qualify. Unknown actors do not get created, nor can a later asset load replay discarded events. A current same-creation corpse can receive a confirmed final hit.83/82 replacement or full82 refresh, caster death, cross-map and disconnect retire the old context.

193→194→195 order is strict. Duplicate/mismatched stages do not restart it. At most two actual176 are admitted as the supported35 bound, but neither a count nor elapsed time ends the context. Equal damage values remain separate events.197 only ends its exact serial/instance/target; an old197 cannot end a new root. The bounded seen-root set is retained until scope retirement, and receipt history is capped128.

176 has no serial. Correct association is established by the Host's exact durable root/impact producer plus its one recipient FIFO and terminal197 boundary, not by fabricated wire identity or damage-value deduplication. The Host holds the existing simulation gate and recipient send lock for the complete193194 / final176197 groups.64 frames and1MiB remain the total queue limits; failed receivers close without replaying a partial prefix. This is ordered enqueue, not a promise of an indivisible TCP read. No arbitrary application-injected replay proof is claimed.

The Godot adapter uses a separate remote-player actor accessor and separate Luohan visual instance. It does not broaden the Creature1183 or Hero accessors. Events never write observer combat/learned/pending state, inventory, Hero HP, target HP or Hero castbar. Existing85/171/registry projection owns health and death. Matching197 stops the exact sampler; normally confirmed impact tails can finish, cancellation retires that root's effects.

## Validation status

- New actual PowerShell functions:25 checks, natural exit0. Strict JSON bool, default-off, dependency, auth-independent explicit launch arguments, paired server/client forwarding.
- Existing LuohanTiming launcher:25 checks, natural exit0 on the changed scripts. Old presets were not changed.
- Production networking consumer: first build0 warnings/0 errors, first run44 checks, natural exit0. It executes actual codec/router/registry with reflection-installed scopes and synthetic incoming receipts, including old197 versus new root, equal-damage dual176, unknown actors, full82/83 creation reset, same-Pump death/revival and owner-gate preservation. The actual remote actor-adapter partial is linked with Godot object/liveness doubles to check heading/creation ownership. This fixture does not render assets or simulate a real Host battle.
- Separate actual dual-client Host chain: first build0/0 and first run73 checks, natural exit0. An unlearned L1 observer without LuohanTiming sees actual193194→195→90+54 damage and normal197; pausing its writer at197 proves the following root193 cannot overtake. Actual47 after second195 cancels with197true and zero hits. Observer receives no owner188/private2435 and its Hero/private state stays unchanged; real83 and same-GUID fresh82 retire old presentation. This is the existing two-player domain, not a three-player matrix.
- Godot C# production build: first run natural exit0,0 warnings/0 errors (1:27.36). No source or fixture repair was needed during these SDK runs. The two documented pre-build corrections (remote heading ownership and the fixture remote life API) were already locked before the first build.
- No GUI, animation render or audio playback acceptance claimed. These local results do not lift the publication pause.
