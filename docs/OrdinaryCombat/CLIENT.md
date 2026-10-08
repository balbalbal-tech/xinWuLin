# Ordinary combat client integration

This is a NEW bounded ordinary GS35 level-1 training adapter, not original Shaolin acquisition or a complete original active-skill implementation.

## Source and UI

Pinned `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` SkillForm opens its basic page by default. JiBenPage reads learned spell levels and selects non-passive skills. SkillBigItemSlot projects server cooldowns into its existing CD widgets; SkillGroupSlot sends manual spell intent. These exact source files are retained under `source/`, with Git-blob and SHA256 verification. Their code is read-only evidence, not executed.

The retained skill UI assets are separately pinned to `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`. F5 and the existing skill HUD button now open LegacySkillForm's original basic page; its original life tab still reaches the existing crafting/list path. Only the server's saved `new-local-training/gs35-v1` GS35 L1 ownership produces a combat row. Life namespace IDs are not joined.

The current UGUI MainWindow has no serialized skillbar. The adapter retains precisely LegacyMainWindow's original BaseSkill1 subtree and its ancestor transforms. All other legacy HUD branches are hidden, no second HUD controllers are attached, and no new frame/button artwork is created. The single source slot is hidden until authoritative ownership is saved. The original basic-page UITable one-column text reflow is adapted to the four bound labels, preserving source widths, fonts, X alignment and one-unit row padding; unbound use-level/upgrade prefixes are hidden. A scoped retained-label rectangle override prevents the source renderer from preserving a placeholder-inflated title height. Auto-assignment to this one slot is NEW; full original skill-page/equip-slot configuration remains unimplemented.

Client row11069 is the source SpellInfo/Spell_Cast row for 罗汉拳. Its icon resource30089 names `luo_han_quan`; the retained UI_Skill atlas rectangle is [618,702,48,48]. The attack/chant action is separately `skill_sl_3011_m1` for male1. `sfx_sl_skr3003_hit|0` is the row's hurt effect on the defender's `$hit/0`; ready/go/missile fields are null. GS35→client11069 remains a NEW cross-version presentation bridge. The adapter reuses the established source animation/hurt renderer and does not invent child177/178 VFX. Those stages remain explicitly logical-only. Source action playback currently advances at fixed1x speed, explicitly NEW until the original type2 stat12/cast-speed-modifier input is available; it is not retimed to hit deadlines.

Skill34 is not introduced. Its active `suduxian1` renderer still has unresolved mesh GUID `0000000deadbeef15deadf00d0000000`; neither replacing nor omitting that emitter is represented as completed recovery. Female/male2 Luohan bindings remain unclosed and no male clip is placed on those actors.

## Authority and behavior

Learning is offered from the existing 武师 dialogue as clearly marked NEW local teaching. The server owns prerequisite273, contact, free one-time learning, resource/target creation and persistence. The client sends generation/session/position/token/revision intent only. The original basic page and slot show ownership only after a valid saved acknowledgment. No local grants, level/resource defaults, HP subtraction, EXP or loot are introduced.

A player explicitly clicks the server-owned target to select it, then clicks the original skill slot. Ordinary cast admission requires current learned namespace, matching actor/generation/movement session and position revision, saved state, live player/target, original asset readiness, at least one authoritative practice-gas unit and expired local cooldown projection. Server authority decides the actual result. The HUD tooltip labels this finite resource `练习怒气`; it never overwrites native mana or life-crafting stamina.

The existing event receipt chain owns every animation. Cast acceptance starts the source action once; Damage updates server HP; matching Hurt displays once; Death follows terminal HP. Snapshot history and replay only reconcile and do not replay old casts. Pending ordinary learn/cast acknowledgments allow only a narrowly fenced own +1 mutation handoff while the later world snapshot catches up. Walking clears selection and local effect ownership; server interruption remains authoritative. Disconnect, relogin, generation change, target retirement and close/reopen retire old request ownership. Cooldown expiry permits a fresh explicit click, never a queued repeat.

## Verification

`tests/OrdinaryCombatClientWire` links the production boundary/cooldown classes and exercises exact ordinary-policy synthetic packets, missing/duplicate/unknown fields, owner/session/position/revision fencing, explicit ownership versus life IDs, and cooldown retirement. `client/QA/OrdinaryCombatUiChecks.tscn` is synthetic presentation coverage only, with original frame/icon/cooldown and close/reopen checks. Build and runtime outcomes are recorded separately; these files alone are not evidence of a rendered or live-TCP pass.

### Frozen client acceptance (2026-10-08)

The final full client build completed with zero warnings/errors. Client DLL SHA256 is `07cad6e7f16790a85a339041af8e2dce31419a56a061f8774ec67498504b421b`; the accepted host is `c83999a5d4100d9191fc8250af38af95f8c18e9c56529c4c6a083d7f4c1d49ae`, shared DLL `e7ecf941391f9e9ffe75a090c84563b10ff729b86d1a33c5d12f7736633a8298`. See `validation/ordinary-combat-client/client-build-inputs-final.json` and `client-acceptance-final.json` for byte-bound evidence.

- Pure production client boundary/cooldown tests: 112. Original UI synthetic checks: 18.
- Final ordinary rendered real-TCP journey: 49. Actual viewport mouse down/up exercises the 武师 learning option and source skill slot. The journey covers saved acknowledgment, explicit target selection, interrupted clicks, movement interruption, stale events, visible cooldown with the skill form closed, main and child177 server damage, original action/hurt/death, and actual logout/relogin without historical VFX. Detail labels are checked for non-overlap and every rendered line; final pixels include the finite-resource/no-auto-refill notice.
- Same final binaries: crafting boundary16, life journal17, isolated Luohan component479; rendered ordinary life learning/crafting plus cold host relog harness32 (client53/39); existing isolated whole-cast controller24 with close/reopen ownership and real relog.
- Genuine native gameplay recording: 173 original samples, approximately5.73 seconds at30fps, viewport1180×737 preserved within an1180×738 H.264 canvas. Capture starts after login/learning and ends before logout. The independent final three-frame inspection shows120→22→0 target HP, original male action/hurt and death; it is not a claim of complete child VFX.

Earlier failures remain evidence, not passes: initial unbounded compilation exited137; an intermediate native relog was killed with exit-9 and same-launcher cgroup OOM counters increased. The final run used the existing native display and a private managed runtime heap cap `0x30000000` with conservation9 (no system quota changes), passed real relog, and left OOM counters unchanged. The build heap cap remained `0x50000000`. Earlier2.4fps PNG diagnostic video is not the delivered gameplay recording.
