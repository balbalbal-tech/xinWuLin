# Remote Player and Creature single-property86/87 ingress

## Verified missing consumers

Original jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 GAME_OPCODE names `SMSG_ONE_VALUE32_UPDATE` and `SMSG_ONE_VALUE64_UPDATE`; GameSessionHandler4443–4444 registers86/87, and998–1008 routes them to any found Locatable. ObjectProperty188–197 writes one UInt16-indexed raw32/raw64 value, without the BoardCastAttrDataChanged calls made by masked84/85 at168–185.

The shared AttributeCodec already supports84..87. The previously published Hero single-property batch only connected the Hero consumer. Actual remote scope handlers and creature facade branches still accepted only84/85. This batch completes the already supported ordinary-object slot domains without claiming all indexed properties or adding server producers.

## Exact finite domain and ownership

Remote Player86 admits rawF32 slots9/10 and rawI32 flags22;87 admits raw64 slots3/4 within the existing0..Int32.MaxValue health range. Creature86 admits9/10;87 admits3/4 with the same existing range. These are exactly their prior masked-update domains. Speed values must remain finite/nonnegative. Signed32 unions, negative-zero float bits and raw flag bits are preserved; unsupported slots/ranges reject before mutation, never default to0.

Full bodies are decoded using Player38/80 versus Creature25/24 schema before writes. Existing masked padding-bit/slot restrictions remain in place. Single packets have no mask and do not become fake84/85 packets. The existing registry raw overlays emit no property-change event, so there is no synthetic single-property notification.

The self single-property branch now claims only the exact selected Hero GUID, allowing remote type11 to reach its own active scope. Full remote GUID restrictions are retained. Unknown well-formed ordinary GUIDs remain no-ops;83 and44 retirement cannot be undone by incoming singles. A new82 resets overlay ownership/data.43 retains existing ordinary scopes, so singles follow their prior masked-update policy until44 retires them. The Hero43 retire/no-apply policy is unchanged. Local Leaving now classifies86/87 for enabled ordinary profiles with the other late world messages.

No Host, actor registry storage implementation, source producer,47 movement, new slot semantics, skill/combat state or UI handler is added.

## HP raw state versus original visual notification

The distinction is intentional and verified. UnitIcon2D.Reset838 onward registers AttrChange. AttrChange863–875 invokes ShowHpValue/UpDataHpTxt for1003/1004 notifications. Its LateUpdate158 only updates screen placement/name color; UnitIcon2DManager.Update519 processes explicit reset requests. Other initialization/reset/AddUnitIcon paths can reread health later. Therefore a raw87 alone does not force that original event-driven overhead refresh.

The existing Godot OrdinaryObjectActorAdapter._Process calls Reconcile each frame; Apply calls ApplyRemoteOverheadHealth, reading the current raw projection. A new87 may consequently become visible on the next Godot reconciliation, earlier than the original notification-driven path. This is an existing presentation-policy difference, not source-identical display timing. This batch neither fabricates PropertyChanged nor changes the UI to hide or delay values.

The same raw values remain available to gameplay queries independent of notification. Tests verify state and projection values, not original UI timing.

## Validation and dependency

Driver83299 naturally exited0 at2026-10-15T19:13:20Z. Godot-free .NET8 Debug built with0warnings/0errors and31 checks passed. Separate real two-player and NPC-walk facade configurations exercise the remote and creature routes. Initial scopes are reflectively installed; subsequent86/87, masked84/85,43 and44 are actual handlers. Tests include actual next route-frame speed changes, raw signed flags/negative-zero bits, HP overlays, unchanged creation/cursors, strict malformed/unsupported/schema rejection, unknown GUIDs,83 removal, fresh82 reset,43 retained ordinary scopes and44 empty new scopes.

Preimages depend on published object64 fix `a6e2ad4657efb6c0efd95de09f02ab6418e6553d`. The unchanged Godot adapter polling path was separately read at865725288805aa6991b5fafc7ca7c84f9a33e122 (blob f7fa64facb92b9fe1110fc7d84b3abf540047c2e). No SDK-heavy Godot build, live socket producer or visual timing test was run, and no equivalent original overhead refresh timing is claimed.
