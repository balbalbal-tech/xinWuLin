# Minimal integration and mandatory boundaries

This candidate does not edit MobileBootstrapClient, its Pump, BusinessServer, or the existing two-object bootstrap profile. It supplies a reusable ordinary Creature/remote-Player receiver plus an executable headless adapter. It does not supply AOI producer policy or claim ordinary distance exit is recovered.

## Ready to reuse now

1. Official MobileWorldProtocol already reads complete Creature/Player/Hero82 payloads and83, with ObjGuid, PacketReader, full property arrays and nested paths/equipment/etc. Seven files are fixed at main fa5de83e228d10a44b7104e17c1cb49b00724848 and reused unchanged.
2. Recovered_OrdinaryObjectReceiver controls existing-object refresh versus factory/register/config/post and unregister/live-check/unload/destroy order. It does not swallow provider exceptions or recreate an existing ordinary controller. The mandatory body reader receives the original packet reader already positioned after the8-byte GUID.
3. New_DecodedOrdinaryRegistry is a concrete adapter receiving complete wire82/83 with the official codec, supporting multiple ordinary objects under an explicit capacity. Existing entries and CreationIdentity survive refresh; deletion followed by same GUID creates a new entry. Returned typed snapshots are independent copies. Retire invalidates the registry and its live entries. This adapter is useful for protocol/state integration before rendering.

The headless adapter is NEW wire-snapshot semantics: full decode completes before snapshot replacement. It does not emulate the original Unity reader's partial writes on malformed input, conditional lifetime/path/member retention, DB lookup, equipment instantiation, attribute callbacks, movement, audio, ADD/REMOVE UI events or asset loader behavior. Original in-place engine behavior remains a mandatory provider when using the recovered orchestration directly. Its parser/argument/capacity/scope guards are explicit reconstruction restrictions.

## Shortest actual-game connection

1. Add a separately named opt-in ordinary-multi-entity profile with a configured positive capacity and an explicit current scene/connection identity. Do not delete the existing bootstrap capacity2/duplicate/remote-player rejection guards silently. The old profile remains unchanged.
2. For a headless client profile, instantiate one registry for the admitted map scope; route82/83 there only after existing map/connection authority checks. Retire that registry on existing scope teardown. Scene token cannot identify already-received stale same-connection bytes without additional source evidence; this candidate adds no wire epoch.
3. Rendering ordinary Creature snapshots can reuse the existing full-body decoder. Existing ProjectNpc/presentation is still fixture-oriented and must be audited for supported models/instances before reuse. It must update an existing render/controller identity rather than call a new-object factory on every82.
4. Remote Player needs an ordinary-player projector/factory, not ProjectHero or Hero inventory. Read Player38×S32/80×S64 and Locatable/Unit/Player tails; resolve CreateConfigId via JX create-role assets, model/equipment appearance, guild/title and movement path data. The source PlayerController.LoadFormPacket→new Player→ReadFromCreatePacket chain is pinned in the study. Current code has no source-qualified ordinary-player renderer to reuse wholesale.
5. A true engine provider implements FindController against the existing registry; ReadFromCreatePacket against the SAME locatable; CreateAndLoad with controller creation, both GUID writes and scene parent before Register; Register with type collections and ADD_OBJECT; Configure/PostInit only for first creation; Unregister with type collections and REMOVE_OBJECT before unload/destroy. Use the recovered orchestration rather than conflating refresh with construction.
6. Only after consumer readiness, admit authoritative server entity sources. Current Host materializes only CreatureSpawnId and one CreatureKnown. Replace that in a separate producer task with qualified live data and recipient state; do not infer0x25→mobile82 or0x29→mobile83 equivalence from IDs alone. Ordinary distance leave remains unproved. No TTL, full snapshot sweep or timer is proposed.

## Coverage boundary

Tests use both real complete codec-generated82/83 against the concrete production headless adapter and exact operation traces against the production recovered orchestration. The trace backend is test-only, not a claimed Unity implementation. Scope/capacity/malformed-packet atomicity tests are labelled NEW; original ordering tests preserve earlier provider effects when later operations throw. No real socket, GS execution, Godot scene or old mobile runtime is executed.

Packet inputs are opcode plus complete application payload after framing. These tests do not cover TCP/LZ4 framing or prove delivery over a socket.

## Godot creation-token constraint

The current AdventureView uses the projection object's reference as its creation token. A refreshed decoded Snapshot() is a new data object and MUST NOT replace that token or be passed as a new ContainsCreation identity. The next real Godot adapter must bind Actor lifetime to the stable registry Entry/CreationIdentity, update mutable projection data in place or through a separate data slot, and retain the same actor/asset-load identity across duplicate82. On83, cancel the old entry's pending load and retire its token; same-GUID82 after deletion gets a new CreationIdentity and cannot reuse an old async callback. This candidate intentionally does not alter AdventureView/ContainsCreation. The next task should connect this existing registry, not add another abstract registry.

Registry operations must be serialized by the existing Pump/owner thread; this Dictionary-backed adapter adds no cross-thread synchronization. Retired/deleted entries can still return historical Snapshot() data for inspection. Before view publication, the real adapter must verify registry Active, entry Alive, and the expected ScopeIdentity/CreationIdentity; reading an old snapshot does not authorize republishing it.
