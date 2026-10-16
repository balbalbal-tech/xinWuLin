# Explicit NEW three-target practice domain

The opt-in constructor flag EnableCombatDensity requires EnableCombatPractice. Auth and Resume request CombatDensity; successful authentication must explicitly return the same CombatDensityAccepted value. The parent-owned Auth DTOs omit default false. Ordinary non-density peers retain the one-target28732 domain. No new raw attack opcode or187 payload field is introduced.

OrdinaryCombatState.Targets is an optional list of OrdinaryCombatTargetState(TargetUid:uint,CreationGeneration:long). Only accepted density clients admit it: maximum3, unique exact UIDs28732/28733/28734, positive generations. The old TargetCreationGeneration remains the28732 compatibility value and must agree when that target is listed. Missing list entries never become default generations.

Each received authoritative state binds its listed server generations to the exact then-current local controller objects. CanRebuild requires that binding, a current dead object and the existing ready/learned/no-pending gates. RebuildRequest.TargetUid is nullable: old requests omit it and mean28732; density requests explicitly name their selected UID. The server owns replacement admission.83 invalidates the old local object; later82 does not inherit the old binding. Role/map/connection retirement clears all bindings.

CanCast uses the same closed target identities and actual current object/liveness gates. The pending request captures one real target;195/176 require that same current target and existing instance/SN contract. The existing event receipt retains the target object and creation identity, so UI consumers must not redirect old events to another same-GUID replacement. Original187 still contains no target-generation field; the Host's current-target admission remains a bounded NEW adapter rule.

RenderScope receives allowCombatDensity only from the accepted facade domain and requires allowCombatNpc. The original raw82/83/85/171 formats and finite model1183/4058 interpretation are unchanged. Definitions/positions and Host runtime capacity are owned by the target-owner batch; no synthetic positions are defined in this patch.

Verification:37033 natural exit0, Debug0/0,77 actual TCP checks; all four production files match executed source and BUILD_INPUTS_SECOND. Godot99577 also compiled0/0. Initial44003 failed because the server canonical capture still projected90/0 as-X; final exact four-direction server output paired with client228a passed. No Windows execution claim. GS36 and paused262 are not included.
