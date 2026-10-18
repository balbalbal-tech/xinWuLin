# GS35 owner: original197 consumer

Independent default-off `CombatLuohanStop` / `CombatLuohanStopAccepted`, client `enableCombatLuohanStop`, CLI `--mobile-combat-luohan-stop true|false`. Requires Practice plus LuohanTiming, not a remote observer capability. Existing presets are unchanged.

## Source and bounded adaptation

Fixed `balbalbal-tech/jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`: `GameSessionHandler.cs`3928–3950 decodes the original twelve197 fields; `SpellExhibitionMgr.cs`111–145 dispatches Hero stop by SN/instance. Its position/direction/smooth-abort branch is explicitly non-Hero. `HeroController.cs`401–435 correlates the response identity. The fixed mobile table marks11069 `isExclusive=true`, so the original exclusive Hero foreground branch applies to this skill. This batch reuses the existing original197 codec; it does not add a wire message.

The current Host durable terminal →197 trigger remains an explicit NEW bounded adapter. Existing35 damage timing400/900 and original mobile0/166/300 stages remain unchanged. No new GS interrupt reason is inferred: Host uses original enum None0.

## Consumer

A successful actual188 captures the current Hero/scope and accepted target creation with nonzero SN/instance. Only that accepted35 root, after193, can consume197. Issued older serials and duplicate completed197 are inert; future serials or the current serial with wrong instance fail. Target death/removal does not rebind its GUID to a replacement actor: a matching stop retires the held identity only.

For the negotiated capability, an empty uncorrelated2435 cannot release the waiting request/accepted root or manufacture `ChantCancelled`. Matching failed188 still rejects before acceptance. Actual197 produces a distinct `Stop` event with cancelled/reason and caster creation, releases only its pending root and waits for following real state before restoring readiness. Scope/Hero retirement clears the held identity. Old-capability timing behavior remains unchanged.

The independent Hero visual stop path validates current Hero and exact already-owned visual root, then calls the existing `LuohanUnityVisuals.RetireChant`. It preserves previously confirmed finite impact/audio tails. It does not look up a retired target or apply packet position/direction, clear a path, or abort Hero smoothing. No Hero castbar is created.

## Actual finite validation

- Actual two-launcher function checks:26, natural exit0, with strict JSON booleans, parent dependency, independent paired flags and preserved defaults. No game process was started by these checks.
- Focused production Networking plus exact owner-stop visual method: first build0 warnings/errors; first actual run44 checks, natural exit0.
- Full Godot C# client: first build0 warnings/errors, natural exit0 (1:28.33). No production or fixture edits during this client validation chain.
- The independent real Host chain passed62 checks, including normal90+54, blocked197 writer followed by197→2435, actual47 cancellation and old-capability reconnect. Its first run failed only because its test incorrectly required two hits to kill; the retained real0/90 source result was a legal miss. The Host fixture was corrected to match each actual committed outcome, with no production change. See the separate Host receipt for that chain.

The focused receiver sends real187 over loopback framing, then feeds synthetic original replies to actual production receivers. It covers empty2435 before/after188 and after a hit; actual cancelled197 after a confirmed hit; duplicate/old197 versus a new pending request; matching failed188; future serial/wrong instance; actual zero-damage176; target83/new82 while closing the held root; old-capability fallback; and scope retirement. Hero presentation/movement remain unchanged by the supplied stop position/direction.

The visual check compiles the exact production `AdventureView.MobileLuohanStop` method against explicit resource/control doubles. It checks current Hero/root identity, retired-target closure, duplicate inertness and choosing `RetireChant`, leaving the double's confirmed tail intact. The real `LuohanUnityVisuals.RetireChant` implementation is reused from the previously validated finite-tail path. This check does not render pixels or claim new graphical/audio acceptance.

The final client lock has1,028 actual source/project/scene/fixture inputs. The 17 UI candidate leaves were unchanged, except the integrator's four independent task-journal Bootstrap call sites retained from its preceding batch. No full visual or additional skill matrix was run.
