# Received non-NPC overhead level

Base: official xinWuLin `f627009d05aa185a68afa4756f8dd948427ca9ce`; apply incrementally after later accepted client projection changes.

## Existing feature, retained

The current mobile combat target already binds the original `sfx_ty1003` effect to the current live Actor. The overhead health bar consumes received full82/HP85 values and existing source atlas pixels. Death is opcode171; opcode83 removes the object. An actual83 then new82 replaces its local creation/Actor; stale selection is cleared by current-scope/creation/death checks. These features are not reimplemented by this patch. Existing documented Godot projection and HP0/minimum-slider differences remain unchanged.

## Small missing display

Original `UnitIcon2D.ResetInternal` appends `({Unit.Level})` to non-NPC names, and `Unit.Level` reads signed I32 slot4. `Creature.IsNPC()` means `charElite==1`. Static source-schema decoding of the original worlddb validates all3376 char_prototype rows, no duplicates and zero unread bytes: admitted1183 has charElite6/level9; current1116/1166/1449/1797 each have charElite1/level80.

The existing Creature1183 full82 projection validates I32[4] but did not expose it. It now projects that exact received integer. The actor label formats its current received name plus that level only for the already admitted Creature1183 asset. The underlying `Name` is unchanged; the four NPC assets and remote Player keep their original display names. No HP, target selection, death, map, server, packet or combat rule changes. Missing/nonpositive formatter values retain the raw name; the full82 admission's existing invalid-level rejection remains intact. There is no hard-coded level9 fallback, assumed max HP or synthetic respawn.

## Validation scope

2026-10-17 integrated validation completed: focused C# build zero warnings/errors; all8 pure formatter checks passed with natural exit0; production Godot C# build zero warnings/errors with natural exit0. The exact production consumer was compiled together with the retained Field Wander, HP shortcut and DensityChase source.

The8 checks cover two positive received levels, received rename, NPC and Player name preservation, and null/zero/negative values. Logs are `integration/validation/overhead-level-focused-build-first.log`, `overhead-level-focused-first.log`, and `overhead-level-godot-build-first.log`. This is focused format and production compilation coverage. No new TCP, Godot render session or screenshot was run or claimed; the existing82/85/171/83 lifecycle was source-reviewed and is unchanged.
