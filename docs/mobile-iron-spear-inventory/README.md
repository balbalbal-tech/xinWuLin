# NEW iron-spear test supply

This separate mobile test profile includes FieldCombat's original15 capabilities, Weituo, and the independently negotiated iron-spear capability. It uses a new save directory. The previously shipped FieldCombat and WeituoCombat launchers keep their own capability sets and saves.

1. Double-click `Start-MobileIronSpearCombat-Server.bat` and leave it open.
2. Double-click `Start-MobileIronSpearCombat-Client.bat`. The first client builds; choose reuse only after that build succeeds.
3. On map25, approach 野叟 (source NPC24849) and select **领取铁枪（NEW外观测试）**. Confirm the one-time grant. Open the original bag and equip the spear normally.
4. For Weituo, finish original task261, spend the earned EXP to reach level2, explicitly learn 罗汉拳 then 韦陀拳, and travel to map8. Claiming the spear itself grants no level, skill, damage, refill or revive.

The paired launcher reuses existing `Maps`, `NativeLibrary` and `Godot` paths from `runtime/business-launcher.local.json`, with optional path-only overrides in `runtime/mobile-field-combat.local.json`. It never imports those files' save/capability settings or writes them. Missing paths produce a readable error and the BAT pauses. No private paths belong in the repository.

The new save is `runtime/saves-mobile-iron-spear-combat-20261017-v1`. No existing save is copied or migrated. Explicit low-level opt-in is `--mobile-iron-spear true` on both processes, with equipment-crossmap, Starter261 and combat-practice parents. The flag is false by default. A saved spear requires the capability when reopened; an older peer is refused before82 on an enabled server.

Scope: one original GS(0,6,97) iron-spear appearance, mobile1006/model3008; male class7 Stand/Walk/Run from the separately pinned appearance batch. One item per character, original six-item IDs unchanged, medicine slots6/7 untouched. Original bag98/100 and server106/ACK/417 perform actual persistent swaps; this appearance-only test supply does not modify GS combat equipment stats.

Validated on2026-10-17: Host/Networking and Godot C# builds0 warnings/0 errors; one fresh actual TCP chain120 checks; paired PowerShell parameter/config checks32. The TCP chain covered one-time receipt, coexisting drugs, real swaps, same-map remote417, cold82 and one controlled after-replacement recovery. See `CONTRACT.md` for coverage and retained compile failures. Windows double-click and visual appearance still require local acceptance; this batch does not claim they were run.
