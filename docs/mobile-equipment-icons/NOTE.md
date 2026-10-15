# Equipment preview original icons and click gate

Independent successor to equipment-preview client/server. Original Item.GetIconId (Item.cs224–226) reads ItemPrototype.itemIconId; RoleBagSlot.cs82 and RoleEquipItemSlot.cs200 pass it to DataManager.GetIconPath. DataManager.cs287–330 resolves ResourceTexture.strFile then the original sprite/atlas. The six original worlddb rows were decoded again: 1001→10001/wea_bla_003a0;1010→30597/wea_can_003a0;2249→32595/wea_swd_023a0;2171→32578/wea_bla_014a0;2177→32694/wea_can_014a0;7595→32872/man1_arm_013a0.

This change reuses existing CombatTestItemIconCatalog atlas rectangles and the existing texture cache directly by those icon IDs. It creates no test inventory object and does not derive icons from actor model IDs. The original $icon control receives the cached atlas sprite. Unknown or unreadable resources retain the existing missing-icon diagnostic and item-name fallback. Texture cache ownership remains unchanged.

The same actual item-button bind now sets MouseFilter.Stop and FocusMode.None, as the existing item UI does. The original prefab buttons default to Ignore, which prevented hit testing even after enabling them. Existing binding/state/epoch guards remain intact.

Validation: exact six original item/icon/sprite link checks and input-gate source check; one Godot Debug compilation. No actual engine rendering/click-through or Windows runtime claim. No networking or frozen equipment core changes.
