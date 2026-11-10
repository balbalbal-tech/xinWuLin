using Godot;
namespace Jianxia2.Client.Business;
// NEW default readonly bag convenience; does not replace entry authority checks.
internal static class NewConfiguredInventoryShortcut
{
 internal static bool Matches(InputEvent input,bool entryAvailable,bool anyGuiFocus,bool menuOpen)=>
  entryAvailable&&!anyGuiFocus&&!menuOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.B} key&&
  !key.CtrlPressed&&!key.AltPressed&&!key.MetaPressed&&!key.ShiftPressed;
}
