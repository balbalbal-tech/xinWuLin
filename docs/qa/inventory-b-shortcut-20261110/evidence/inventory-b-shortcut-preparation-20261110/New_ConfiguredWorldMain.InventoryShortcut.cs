using Godot;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // NEW B opens only. Already-open bag retains existing Esc/query handling, no reread.
 private bool HandleInventoryShortcut(InputEvent input)
 {
  if(!NewConfiguredInventoryShortcut.Matches(input,SourceHudVisible&&InventoryOwner is not null,
     GetViewport().GuiGetFocusOwner() is not null,sourceHud?.NavigationMenuOpen==true))return false;
  OpenInventory(); // Existing entry rechecks HUD and concrete owner; no new request type.
  GetViewport().SetInputAsHandled();return true;
 }
}
