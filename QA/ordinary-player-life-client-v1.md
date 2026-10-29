# NEW ordinary persistent player-life client: first increment

Default server/client negotiation, no new startup flag. The server and durable Store remain authority. The client does not construct HP, heal on reconnect, or infer life from an animation. This feature is NEW reconstruction behavior, not a claim of original GS revival rules.

## Implemented

- Authenticated transport, local receive generation and server character/session scope are distinct checks.
- First snapshot may be injured/dead or at any valid persisted life. Action remains locked until matching real map/instance, every roster page has a confirmed socket-write ACK, full monster-health publication, and admitted player life. A local ACK write is not itself proof of server acceptance.
- Travel preserves life/HP; a new entry alone never heals. Explicit revival is one pending request, matching previous-health/death-nonce proof and actual new entry; timeout never retries or grants health. Store aggregate SHA is not confused with monster combat checkpoint.
- Dead players retire click intentions, queued motion/NPC workflows and inventory; existing action gates cover movement, attack, NPC and portals. HUD/death window consumes only admitted current state. Original Field validators stay separate.
- Latest published map-entry Main parent is preserved, including removal of duplicate debug map entry; menu-first Escape behavior is untouched.

## Actual evidence

- Client admission component: 37 exact ordered assertions PASS, 4.572s, build/test exit0; source linked with the new production protocol, no Godot/Host/Store.
- Full Client integration: 1269 Client / 215 Shared compile graph, PASS128.997s, zero warnings/errors. Client SHA c1f63f088136485b51c6c650b53d80a55c04e4a111ab4a953ad94997afb896ab; Shared SHA3092f4d0b275434edbd85a04bdb6917e36d425557462603bf5510e4e1f4d680b. All five client production files independently matched the actual graph.
- Original UI and durable server lifecycle evidence are separate owner reports. This document does not pre-claim those pending runs. No new Main/TCP/Windows/GPU or hero-death-animation result is claimed by these 37 assertions.

## Deliberate first-increment boundary

There is no production ordinary damage caller yet. Same-session Snapshot cannot alter health or life: only an explicit pending revival proof can. Reconnect may admit a valid persisted injured/dead state. Later retaliation must add explicit authenticated damage evidence and admission rather than blindly relaxing Snapshot. No old-save compatibility is added.

The repository-relative test wrapper is provided for reuse and was not independently rebuilt as a second run. It requires .NET8 and the repository Shared project; no absolute workspace path, private trace, token, binary or asset is shipped.
