using Godot;
namespace Jianxia2.Client.Business;
// Isolated proposed NEW key binding; no default Main registration yet.
internal static class NewConfiguredTargetCycleShortcut
{
 internal static bool Matches(InputEvent input,bool worldReady,bool anyGuiFocus,bool modalOpen)=>
  worldReady&&!anyGuiFocus&&!modalOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.T} key&&
  !key.CtrlPressed&&!key.AltPressed&&!key.MetaPressed&&!key.ShiftPressed;
}
