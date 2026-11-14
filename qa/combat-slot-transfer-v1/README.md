# NEW session-local shortcut transfer

This is NEW session-only 9-slot ordering, not original 30-skill equipment or 33-item shortcuts, and does not implement opcode433 persistence.

Select source and destination in the existing skill panel. Empty destination moves the binding; occupied destination swaps both immutable bindings. Nothing is learned, forgotten, persisted or sent. Existing cast/approach records keep their captured binding; pending and all cast gates remain unchanged. Sorting is allowed while pending, but cannot cancel or resend the action.

Book validates exact source/destination references, owner epoch and independent binding revision. Bind, Unbind and Transfer update only that revision, preventing even empty→bound→empty ABA. UI requires the current panel, selectors, visibility and render token. Owner epoch is not incremented by rearrangement.

2026-11-14 10:28:38–10:28:40 UTC: actual Book pure checks compiled/ran successfully; 15 actual skill UI/helper sources compiled against Godot 4.6.3 API with 3 explicit exterior/DTO/global facade files (185 pinned inputs total). API output was not executed. Two warnings are from existing facade unused event/field. No Main initialization, native engine, network or persistence ran. Native layout/interaction remains unaccepted.

The compact Checks.cs is compiled with production CombatTestSkillBook.cs and already-published qa/combat-directory-cast-v1/Global.cs and SharedDtos.cs (byte-identical to this run); exact existing local compile graph is recorded by the coordinator. Checks cover occupied swap, empty move, in-flight pending preservation, null ABA, exact destination, invalid indices and old epoch. The API facade does not prove real Godot signals/focus/layout.
