# Ordinary training weapon keyboard loop (NEW interaction)

Existing ordinary Adventure starter inventory already supports equipping and unequipping the exact source training weapon (0/0/10015). The service swaps an occupied weapon slot atomically. This change does not add an equipment operation or permission.

The item details dialog starts on Back. For the already-authorized training weapon only, Tab cycles between Back and the existing Equip/Unequip action, which can be activated with Enter/Space. Other item use actions are not newly keyboard-enabled. Existing modal, view epoch, current context, busy, character and source gates remain.

After an exact accepted saved equipment response, focus returns to that same instance and generation at its confirmed real bag cell or weapon slot. An unrelated, expired, unsaved, stale, duplicate-ID or differently sourced response does not select a replacement item. Changed updates cannot manufacture an operation correlation. No automatic equip, unequip, retry, transfer or item use is added.

There are no authoritative attack/defence comparison values in this DTO, and the existing appearance preview is explicitly not an equipment renderer. This patch invents neither values nor asset bindings and does not cross to Configured or CombatTest roots.

Validation: eight small pure projection groups passed. The complete 1615-source Client graph compiled successfully against actual published 04fe27af sources plus this three-source candidate, retaining the official Godot API and generator. Existing external references are pinned, not all rebuilt here. Native Godot keyboard input/layout and live server transactions have not been run.

The reusable pure check compiles Checks.cs, GlobalUsings.cs and the actual StarterEquipmentFocus.cs against the project Shared DTO assembly on .NET 8. This is not a simulated server transaction or native input test.
