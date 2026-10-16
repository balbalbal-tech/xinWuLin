# Explicit single-target combat wander receiver

Candidate only; no SDK build or runtime result yet. CombatWander/CombatWanderAccepted is a separate default-false capability requiring CombatPractice. Auth and Resume request it again. Only actual map8 creature28732 receives additional path admission. Existing map25 demo, remote player path, and static other practice targets retain their previous gates.

Original GameSessionHandler1436..1482 and registration4525/4527:215 reads Guid, position, direction, then PathMoveComponent's face position, target position, keep distance(float), current path cursor(U32), point count(U32), and Vector3 points. It calls StartMove4Net after reading the route.217 reads Guid/position/direction and calls StopMove4Net. PathMoveComponent100..116 and398..427 show start sets moving and synchronizes current position/path; stop clears both moving and turning before SmoothMove correction. Original216 is a separate sync/cursor packet; this new domain does not enable it without an actual producer. Existing finite parser and arithmetic are reused.

Scope installs an additional exact path GUID, not a scope-wide allowPath switch. Cold82 for28732 can carry current motion and current heading. Registry construction creates PathMove only for this GUID; other accepted density/field objects keep strict static82 admission. Each215 must find the actual current controller in the current scope and cannot start a dead target.217 uses the existing stop correction and does not revive it.171 retains the recovered StopMoveForDeath behavior; presentation advance also refuses dead bodies.83 removes the controller; new82 binds a new creation. Existing renderer frame advance consumes actual Moving/Heading, without a new animation code or fabricated movement event.

No original packet here contains an epoch/creation generation. Local current-scope/entry checks reject retired owners, but cannot distinguish an arbitrary delayed old215 with the same GUID after new82. The Host must bind each producer to exact current creation and serialize correct stop/death/removal/recreation order. This candidate does not claim an on-wire epoch that does not exist.

Networking file scope: main facade (medicine-final lineage), new Wander partial, ordinary render scope/projection, and decoded registry. No frozen medicine bytes are changed in place. No new packet opcode, movement timer or guessed route is introduced.

## Final actual evidence

Driver91779 naturally exited0, Debug0 warnings/0 errors, FINALPASS60. All four Networking leaves match actual source and BUILD_INPUTS_SEVENTH byte-for-byte. The exercised cast naturally killed the target in two impacts; nonlethal continuation is source-reviewed, not claimed as runtime coverage. Earlier idle-action assertion history was resolved using the actual source idle+1 semantics. Godot/UI results are owned by their separate lane.
