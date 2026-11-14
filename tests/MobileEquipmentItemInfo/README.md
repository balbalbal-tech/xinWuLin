# NEW finite equipment item information

Baseline: `b3305c77`, `client/UI/GameUi.MobileEquipment.cs` blob
`50a64a285d650eae716bff2411317d4cd9fa2dd7`.

The existing slot tooltip showed only the equip/unequip action, name and icon
resource diagnostic. It now consistently shows the admitted item's name,
weapon/armor category, 1-based bag cell or equipped category, and quantity 1.
Quantity is the existing finite single-item invariant, not stack support:
`MobileEquipmentState.Read`, `ReadFemale` and `ReadTumo` all reject Count != 1.
Durability and equip requirements are marked “未提供”; no values or original-game
rules are inferred. The same action and icon diagnostic remain. No command,
permission, item identity, epoch guard, inventory order or server behavior changes.
The aggregate “测试属性” query is separate and unchanged.

## Validation on 2026-11-14 UTC

- Full changed UI partial compiled against official GodotSharp 4.6.3 and .NET 8
  reference assemblies with explicit compile-only outer facades. Exit 0. Two
  CS0649 warnings were unassigned `ModalOpen` / `_sourcePanel` facade fields.
  This is a narrow API compile, not a complete client build.
- First controlled compile failed: its separate record facade lacked
  `global using System.IO`, needed by the unchanged record's exception. The
  production file was not changed to accommodate it. That attempt did not run.
- Corrected facade-only attempt: compile 0, run 0, no diagnostics, four cases:
  first and last bag cells, equipped weapon and equipped armor. It checks
  quantity, unknown fields, action, preserved icon diagnostic and input identity.
  The harness extracts the exact `MobileEquipmentItemInfo` method into a minimal
  GameUi shell, changing only private visibility to internal for the test, and
  the exact MobileEquipmentItem record. Catalog lookups and ItemInSlot are outer
  seams; all four cases use the record's real hard-coded item names.
- Direct csc `/noconfig`, bounded 20/15/10-second stages with a 45-second total,
  512 MiB heap. Leaders reaped, no remaining process-group members. The API
  artifact was never executed. No Godot scene/layout/hover/wrapping, full client,
  or live server validation was performed.

`Program.cs` is the small controlled harness for that extracted production
formatter/record, not an independent duplicate implementation. Keep the existing
width-wrapping tooltip lifecycle and action owner checks in native acceptance.
