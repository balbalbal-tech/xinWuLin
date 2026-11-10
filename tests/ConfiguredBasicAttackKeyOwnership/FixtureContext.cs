using Godot;
namespace Jianxia2.Client.Business;
// Outer owner and attack collaborator are spies. Actual extracted handler is compiled unchanged.
public partial class NewConfiguredWorldMain:Node
{
 private sealed record Options(bool All31CombatEnabled);
 private sealed class Hud {internal bool NavigationMenuOpen;}
 private Options? options=new(true);private Hud? sourceHud=new();
 private bool BasicAttackModalOpen; internal int Attempts,Handled;
 private void AttackSelectedBasicTarget()=>Attempts++;
 public override void _UnhandledInput(InputEvent input){if(HandleBasicAttackShortcut(input))Handled++;}
 internal void Modal(bool b)=>BasicAttackModalOpen=b;
 internal void Menu(bool b)=>sourceHud!.NavigationMenuOpen=b;
 internal void Enabled(bool b)=>options=new(b);
}
