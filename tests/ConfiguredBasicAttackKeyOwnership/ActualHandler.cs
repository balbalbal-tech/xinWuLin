using Godot;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain:Node
{
    private bool HandleBasicAttackShortcut(InputEvent input)
    {
        if(!NewConfiguredBasicAttackShortcut.Matches(input,options?.All31CombatEnabled==true,
            GetViewport().GuiGetFocusOwner() is not null,BasicAttackModalOpen||sourceHud?.NavigationMenuOpen==true))return false;
        AttackSelectedBasicTarget();GetViewport().SetInputAsHandled();return true;
    }
}
