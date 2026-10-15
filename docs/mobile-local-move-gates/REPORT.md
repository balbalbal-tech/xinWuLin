# Mobile local path-start admission

2026-10-15. Minimal client-only patch on verified `4e877e904c14f5182f3f21e2b487df9ff328bfc8`. No server, UI, combat, protocol or native PC flag changes.

## Recovered source and actual gap

Original mobile repository: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`; all cited cache files were rehashed against the previously closed full-tree identity index. Exact identities accompany this report.

- `AutoWay.cs:28–47`: RunAutoFindWay rejects Hero.IsDead, rejects CanSyncPosition2Server, rejects bBiyueSpellMove, then obtains navigation and sends47.
- `PlayerController.cs:2278–2281`: ClickOnRoad returns before initiating navigation for IsDead or MyHero.IsOutOfMove.
- `Unit.cs:961–964`: IsOutOfMove uses HasOneOfFlag(13,117512160). `ObjectProperty.cs:245–248`: this means any mask bit, not equality with the entire mask. This is actual mobile I32[13], not guessed mapping from PC GS flags.
- `Unit.cs:124–131,205`: death is its explicit IsDead state read from creation, not HP==0. HP updates must not manufacture death.
- `Hero.cs:591–599`: sync ownership excludes net animation, net stop smoothing, or a non-null attach GUID. Current creation admission already rejects attach; unsupported self animation/action updates are outside the existing profile. Do not invent state from remote-unit notifications.
- `GameSession.cs:1791–1828`:47 and49 have no response/ACK admission scheme. `PathMoveComponent.cs:333–344`: StopMove4Control checks active movement, without the path-start dead/aura gate. Applying the new gate to terminal49 would strand a legitimate active movement.

Current Godot ProjectHero/ValidateCommon admits explicit dead=true and nonzero aura13. Until this patch both RequestOnePath and RequestRepeatedPath only checked phase and local path readiness. Thus a received creation could present a dead Hero yet allow a new local prediction and47. No source-owned action flag mapping is needed to reproduce it.

## Implementation and finite boundary

A shared private CanStartLocalPath reads the current creation in `_objects[HeroGuid]` on every request. It requires InMap, a current HeroCreateBody, explicit IsDead=false and no bits in I32[13]&117512160. Both path entrypoints invoke it before TryWalk, so refusal changes neither active prediction nor the serialized writer chain. It never caches an old map/body gate.

Terminal stop methods,49 payload,47 payload, keepalive,64 relocation, proof ordering and retirement remain unchanged. Other aura bits are allowed. HP0 alone is allowed. No aura/death update admission is added: current self84/86 only admit speed9/10, self85/87 only admit the existing health domain; self171/172 are not implemented. If those domains are later expanded, the start gate must read their current state rather than this creation-only storage. Existing unsupported-state behavior is preserved.

Further original UI/auto-combat/spell/follow/cutscene gates do not have admitted live state in this network-only scope. They are not reconstructed from opaque slots. Full death/combat/control lifecycle and full mobile protocol compatibility are not claimed.

## Validation

Production facade and dependencies compiled in the Godot-free console harness: zero warnings/errors. 39 assertions passed. The test feeds original82 wire through the actual HandleWorld decoder and ProjectHero; exercises dead and mapped aura refusal for one/repeated input; asserts refusal precedes prediction and writer mutation; allows unrelated aura/high bit and HP0-without-dead; preserves terminal stop; rejects retired facade; and verifies a new82 after map retirement replaces the old dead restriction.

A deliberately held production writer-tail task detects attempted enqueue without opening a socket. Therefore these are facade/state/writer-enqueue tests, not a live server, socket transport or visual Godot run. A test-only in-memory state change checks stop remains available under a start-blocking state; it does not claim support for receiving self death/aura update packets. Latest prior full Godot integration build was on4e877; this patch's full Godot build is deferred to the coordinated integration writer.

Run: dotnet build tests/LocalMoveGates/LocalMoveGates.csproj -p:SourceRoot=<repository root>, then run LocalMoveGates.dll. The recovered network-only profile and its NEW close-on-server-refusal policy are unchanged. No fabricated49/64 correction is introduced.
