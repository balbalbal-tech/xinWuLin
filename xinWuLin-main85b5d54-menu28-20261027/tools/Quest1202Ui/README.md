# NEW quest1202 original TaskForm adapter

Three isolated client/UI classes. This is not Host integration, actual Godot interaction, Windows or GPU acceptance. Reuses the six exact original TaskForm asset dependencies; no new frame artwork. Materialize all declared dependencies before running, not merely files present in the code overlay.

Source quest1202: 血战天阴教, original trace 学会使用武功，并且到附近杀死3个[00fc00]天阴死卫[-]。 QUEST_DESC/stringCN is absent and is explicitly marked missing. Source publisher/verifier is spawn13420/prototype1002/map1. Original condition is prototype1087 ×3. Source reward has Exp200/chance0; treating this as fixed200 is explicitly NEW, not recovered probability semantics. Source martial-art tutorial text does not claim the current fixed attack is original skill execution.

## Coordinator contract

- Instantiate NewQuest1202View and feed a NewQuest1202ViewSnapshot only after validating the authenticated connection, exact opcode/request correlation/current profile/world scope/source identities and complete server state.
- Snapshot ModeId is NEW-worlddb-quest1201-combat1202-v1; registry/source-row pins are in NewQuest1202ViewSource. There is no invented1202 policy SHA or reuse of1201 policy SHA.
- Scope contains ConnectionGeneration, MapId, MapEpoch, WorldRevision, NPC identity/generation/source row, StoreRevision and AggregateSha256. Capability action/token/scope/expiry must match.
- Only a currently correlated Committed response supplies Receipt. An older retained reward receipt from Inspect may be valid historical evidence, but must not be put in this current-commit slot. Completed+server total XP can be shown without claiming a new reward write.
- A persistent reward receipt is display data, not an instruction to award XP. The model never writes inventory, task state or XP, and never infers kills from animation/despawn or Ready from three client attacks.
- NewQuest1202ViewIntent sends target/action/capability to the coordinator, which supplies the exact typed server request. UI phase alone never enables an action.
- Close/Back/Escape must cancel the pending server capability through the coordinator; the pure model retires the local token as defense in depth. ResetSession is only for a newly authenticated connection; preserve monotonically correlated request IDs outside the UI.
- Every move, world change, disconnect, new profile/scope or stale response must clear/cancel the appropriate view. Closing one old response must not cancel a newer request.

## Tests

52 pure checks and five source checks pass. Pure and GodotSharp4.6.3 compile with zero warnings/errors. Tests cover source pins, read-only denial, target/scope, expiry not extended, spent/closed token retirement, session-reset boundary, Ready without capability, duplicate input, contradictory progress and mismatched current persistence receipt. Full engine/input lifecycle is a later root-owned gate.
