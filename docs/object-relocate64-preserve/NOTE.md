# Object64 preserves active movement state

## Source-backed defect and missing consumer

Fixed jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 GameSessionHandler632–651 decodes64's GUID, looks up any LocatableController, then invokes RelocateRealTransform and RelocateNetTransform. Only the Hero branch calls AutoWay.StopAutoWay4Control. No remote Player or Creature path/smooth stop occurs in this handler.

The complete called chain was inspected, not just the leaf name:
- LocatableController.RelocateRealTransform382–388 assigns PositionReal and DirectionReal. These properties are nonvirtual. PositionReal99–115 sets source realY0 and transform.position. DirectionReal141–178 updates the flattened direction/quaternion/mesh rotation; neither setter clears movement.
- Locatable.RelocateNetTransform168–175 writes netPosition and netDirection, retaining their received values; it does not clear PathMove or SmoothMove.
- UnitController.Update73–106 subsequently updates an active path and pending SmoothMove4Stop, then copies dirty net transform back to real transform. PathMoveComponent.UpdateMove202 onward reads the owner's current net position; SmoothMoveComponent.UpdateMove4Stop82–100 subtracts the current net position from its existing target. A64 therefore changes where the next frame starts, not whether that existing movement state exists.

The port's client `New_DecodedOrdinaryRegistry.cs`, New_OrdinaryObject.ApplyRelocate, instead explicitly set path=null and cleared StopTarget/StopCorrectionActive. These were NEW reconstruction replacement rules, contradicted by the full original64 path. Separately, MobileBootstrapClient sent all64 only to the creature scope, so an existing remote Player never received it. This batch corrects those two gaps without any server Registry or Host change.

## Implementation

ApplyRelocate now retains path/cursor and pending stop target/captured speed. It applies the existing source-backed face rule and updates transform evidence. The next ordinary update uses the new position while its original route or smooth correction continues. No new47/48/49 logic is introduced.

The facade fully decodes64 before mutation, selects the existing remote Player scope for type11 and creature scope for type10, and retains existing selected-world/phase/active-scope guards. Hero remains explicitly unsupported because its additional AutoWay stop is not implemented by this passive consumer. No new actor, cached future creation or external producer is created.

## Unknown GUID and finite-domain boundaries

The original tests lookup before reading position/direction, so an unknown GUID does not consume those fields. This port deliberately requires a complete32-byte body first; after strict validation a well-formed unknown full GUID is a no-op. Malformed unknown bodies are not silently accepted. Unsupported types/profiles remain rejected, rather than being converted into another type or default object.

Original engine transforms accept a wider domain. The port retains finite/nonzero horizontal direction bounds. Path-enabled scopes additionally stay within their already supported horizontal Y0 and absolute X/Z<=100000 coordinate/direction domain, preventing preserved routes from receiving huge finite coordinates outside their existing numerical domain. Static canonical scopes retain their previous serialized-position acceptance; no new assertion of complete Unity real/net-Y equivalence is made.

Existing tiny face-direction uncertainty remains recorded by the63 face mechanism. No fabricated quaternion or physics result is introduced. A later route or smooth update may legitimately replace64's immediate facing, as in the original update order.

43 retains the existing old-map registry until44.83 retires the old creation;64 on its now-unknown GUID cannot revive it.44 retires that registry, and64 in a fresh empty loading registry cannot seed future82. New82 supplies its own state. Local scope guards do not identify delayed same-connection untagged packets after a same-GUID new82; no wire generation is invented.

## Publication dependency

The MobileBootstrapClient preimage is the already published86/87 consumer at865725288805aa6991b5fafc7ca7c84f9a33e122. The two ordinary client preimages were independently read and Git-blob verified at796b5f92f94055cbcac89ccea8dca0e354260b34. No source from the previous frozen batch is edited.

## Validation

Driver5278 naturally exited0 at2026-10-15T19:07:37Z. The Godot-free .NET8 Debug project built with0warnings/0errors and28 checks passed. The tests exercise the actual facade64 route and actual registry frame methods: moving remote relocates toX4 then advances toX5 on a0.25-second frame while retaining cursor7 and creation; pending49 smooth target survives64 and advances from the new position; next movement frame legitimately replaces immediate facing. Other checks cover well-formed unknown full GUID no-op, malformed/nonfinite/out-of-domain rejection, Hero exclusion,83/remove then64, fresh82,43/44 retirement, canonical NPC route continuation, and static canonical serialized-position compatibility.

The initial facade owner/scope is set up reflectively;43/44/64 are actual production handlers. No live TCP producer, engine visual/physics equivalence, Windows run, complete arbitrary-map relocation or Hero AutoWay implementation is claimed. Existing47 implementation and server transfer code remain unchanged.
