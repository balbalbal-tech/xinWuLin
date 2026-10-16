# Second skill Networking consumer

Explicit NEW CombatSecond/CombatSecondAccepted capability defaults false, and requires CombatPractice independently of CombatDensity. Auth and Resume must receive the actual accepted bit. The Host must reject selecting an already-second-learned role through a peer without this capability; it must not hide the real second owner behind a forged one-skill view.

Parameterless Open/Learn/CanCast/TryCast retain GS35 semantics. The int skillId overloads admit only35 or36, with36 requiring accepted second capability. Open/Learn keep LessonSkillId omitted for35 and explicitly36 for the second lesson. Learning also requires the server's actual OfferedSkillId (null means35), CanLearn and nonempty token. The client neither grants ownership nor refills Gas on submission.

State ownership accepts at most one35L1 for old peers, or35L1 plus36L1 for accepted second peers; duplicate IDs, unsupported levels or36 without35 fail. Host-generated Learned is the projection of its actual immutable receipt. Nested Combat remains the primary35 compatibility resource view, with shared actual Gas and pending root. No separate fake second resource owner is created.

Each187 captures selected GSroot and its explicit display mapping35→11069 or36→11070.195 must match that displayID, actual instance/SN/current target.176 must match the captured learned root/display and exact current target. Published event.SkillId carries this validated displayID instead of a fixed11069. Logical child179/180 do not become invented mobile visual IDs.85 remains the HP owner and171 the death notification. The existing timeout completion fence, density target bindings and all retirement gates remain intact.

The actual GS36 source rows, original resource pins, bounded NEW timing and receipt requirements are documented in mobile-practice-second-skill-study. This Networking candidate does not execute native acquisition or pretend task273 was completed. Existing raw codec formats are unchanged.

Validation: integration 53435 exited naturally with code 0, Debug 0 warnings / 0 errors and 63 actual TCP checks. Both production files match mobile-combat-second-consumer-next/source and BUILD_INPUTS_FIRST.json byte for byte. Godot 44119 separately compiled with 0 warnings / 0 errors; this is not a Windows runtime verification. The two before-images are the frozen density batch's exact Client files.
