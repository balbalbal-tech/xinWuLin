# Attribute lifecycle audit and Leaving aura drain fix

2026-10-15. Current Client main8a9572161b25489261f3a01f9315d6f01275e40a includes dynamic/active aura. Client blob a5253e37845cdb4ad7d0fd0014a747cea19de685 was verified through official readback. One production-line addition only.

## Concrete defect

Godot one/repeated movement profiles now admit self84/86 aura13, even when EnableOrdinaryCreature and EnableOwnerHpAdmission are false. SendControl(CharacterLeave/Logout) immediately retires all map/attribute state and enters Leaving. Pump's finite old-event ignore set still gated84/86 solely by the older ordinary/ownerHP capabilities. Thus an already queued, formerly valid aura packet in the basic one/repeated profile reached HandleWorld after retirement and failed the connection instead of allowing the matching leave/logout result to complete.

Add only `DynamicMovementAttributes && opcode is84 or86` to the existing Leaving ignore set. No change to in-world validation, unknown-opcode rejection,87 capability, control result order, portal ordering or payload layout. This follows the existing finite ignore-at-retirement policy; it does not introduce wildcard swallowing or buffering. Unsupported attributes while InMap still use the original finite slot checks.

## Original86/87 scope semantics and UID reuse boundary

Original jian2Code pinned28a9d045635b830e32b03ef55364de13c1c4f6d8:

- GameSessionHandler998–1009 reads the full ObjGUID, looks up the object currently registered in AppGame, then directly loads a single32/64 value. A missing object is a no-op. It does not retain a target reference in an asynchronous callback.
- ObjectProperty189–198 reads ushort slot then raw32/raw64, with no property-change broadcast. There is no map ID, creation epoch or sequence number in this wire payload.
- ObjGUID explicitly overlays UID32/TID16/SID16 on ulong and equality compares the full ulong. AppGame1347–1361 uses a dictionary keyed by that full ObjGUID, with a Hero fallback. Merely reusing the numeric UID with a different type/server is not the same key.
- AppGame940–972 removes objects and clears dictionaries at lifecycle retirement. An86/87 after removal but before a new matching registration finds no old object. If the exact fullGUID has already been recreated, the original consumer writes the currently registered object. The wire cannot identify it as belonging to an older creation. A fabricated local epoch on receipt would misclassify valid packets as well.

Current ordinary/remote receivers likewise resolve fullGUID in the active registry; missing entries are decoded no-ops. RequireCurrent verifies registry identity and entity alive state before mutation. New82 recreates storage; Retire invalidates old references;44 replaces scopes. Self overlay additionally guards facade/connection/map/creation identity and discards decoded updates during43→44 loading windows. The single-vs-masked notification distinction remains intact.

GameConnection's reader captures connection generation under its lifecycle gate, and Pump consumes the actual FIFO using a generation lease. Local callbacks do not retarget already admitted updates to replacement object references. Same-socket packets legitimately ordered after a new82 with the same fullGUID remain indistinguishable from current updates. This is an explicit original protocol boundary, not grounds for adding invented wire fields, TTLs, blacklists or silently rejecting all sameGUID recreation.

Self updates before required Hero creation still use the existing stricter NEW profile rejection, rather than the original general unknown-object no-op. This audit does not widen that policy or assume a missing-Hero state is supported.

## Validation results

A small loopback fixture uses real GameConnection reader framing/FIFO, actual SendControl retirement and production Pump. It queues84/86 before leaving, checks no state revival, then sends the correctly correlated result. One/repeated × leave/logout are covered. Separate cases verify unsupported87, unknown opcode65500 and86 in a nonmovement static profile remain rejected. Original UID semantics are source-audited, not rewritten.

Light driver93468 completed naturally with exit0:34 assertions,0 warnings/errors. Actual Godot.NET.Sdk4.6.3 Debug build driver44750 also completed naturally with exit0:0 warnings/errors,1m31.77s. It reused the previously verified8a957 integration tree, checked Client bytes against the a5253 preimage, and replaced only the one-line Client overlay. Project/SDK definition was preserved. No resource import or visual QA was run. Local execution logs: mobile-leaving-aura-next/logs and godot-active-aura-integration/leaving-logs; small input record: GODOT_INPUT.json.
