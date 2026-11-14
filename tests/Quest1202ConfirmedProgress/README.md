# NEW 1202 confirmed cumulative progress record

Independent readonly HUD, not the six-task recorded journal or Generic tracker. Mounted by the existing 1202 client's `_Ready` as a child of the control already mounted to the real Main canvas. No Main edits, buttons, input handlers, Inspect, navigation, Execute, ACK or reward calculation. Existing form invalidation and capability gates remain unchanged. Closing the form does not erase an acknowledged cumulative task fact; ResetSession and ExitTree clear it. Owner observation reads existing local delegates only, no new request.

## Persistent semantics and owner

At source base 12f5bfc0, server `New_ConfiguredManualLevelQuest1202Session.Progress/Result` reads the acknowledged aggregate's KillQuest, StoreRevision and AggregateSha256. `All31ManualLevelAggregate/store/OrdinaryPlayerLife.cs` damage/revival commits retain `current.KillQuest`; its count is cumulative credited death evidence, not the current player's life counter. Store Commit increments StoreRevision. The UI deliberately says last server-confirmed cumulative progress, not realtime or this-life kills. No additional life lock or reconnect requirement is introduced.

The packet has fixed quest SHA, mode/registry, combat instance, map/epoch, aggregate revision/hash and phase/count. It does NOT carry CharacterId, LifeSequence or an independent QuestRevision. Owner attribution depends on the existing authenticated transport route: Main's dispatcher checks local generation, transport identity and receive generation at each dequeue; Client's original Project/ValidateProgress checks source/profile, current combat instance/map epoch and monotonic store root before recording. This UI does not authenticate or manufacture those facts. Its local owner is generation/mode/map epoch/instance, retiring on any change. It additionally refuses older roots, conflicting same-revision facts and phase/count regressions. A fresh Inspect never settles unknown mutation or proves an old packet belongs to a new life.

## Presentation boundary

NEW text HUD, not recovered original artwork. MouseFilter Ignore on both root and label. Bottom-right placement stays separate from the current left-side generic tracker and top status; form open hides it, parent visibility is inherited. For viewport below 1000x600 it is hidden conservatively to avoid collision; original status feedback remains. Native layout, other modal overlays and complete client integration require final acceptance. Completed is a historical phase, not a claim about a new reward receipt.

## Necessary verification

Fresh bounded direct compiler/API and pure-model checks passed on 2026-11-14 UTC: both exit 0, 0.942 seconds, no compiler diagnostics or stderr, no timeout, process groups reaped. All 179 frozen inputs unchanged. Receipt SHA256 `48ef00109ad039d2c55b7cbdc7032e462fc8a69989c421268159e43724264e4f`. Compile scope is complete 1202 Client, real Projection/model/adapter/wrapper and new progress model/view against official GodotSharp, with explicit common-renderer/UI helper and wire/context/world DTO facades. Runtime only the pure progress model; no Godot scene, Main/Auth/Store/network or actual persistence execution.
