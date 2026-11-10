using Godot;
namespace Jianxia2.Client.Business;
// Explicit scope fixture, NOT the complete production Main or OpenInventory implementation.
public partial class NewConfiguredWorldMain:Node
{
 internal bool EntryReady=true,OwnerPresent=true,BagOpen,MenuOpen;
 internal int Opens;
 private bool SourceHudVisible=>EntryReady&&!BagOpen;
 private object? InventoryOwner=>OwnerPresent?this:null;
 private sealed record Hud(bool NavigationMenuOpen);
 private Hud? sourceHud=>new(MenuOpen);
 private void OpenInventory(){if(!SourceHudVisible||InventoryOwner is null)return;Opens++;BagOpen=true;}
 public override void _UnhandledInput(InputEvent input){HandleInventoryShortcut(input);}
}
