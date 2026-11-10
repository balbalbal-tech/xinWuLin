using Godot;
namespace Jianxia2.Client.Business;
// NEW ordinary-attack keyboard routing only. GUI focus and foreground menus own input.
internal static class NewConfiguredBasicAttackShortcut
{
 internal static bool Matches(InputEvent input,bool enabled,bool anyGuiFocus,bool modalOpen)=>
  enabled&&!anyGuiFocus&&!modalOpen&&input is InputEventKey{Pressed:true,Echo:false} key&&
  (key.Keycode is Key.Key1 or Key.Kp1)&& !key.CtrlPressed&&!key.AltPressed&&!key.MetaPressed&&!key.ShiftPressed;
}
