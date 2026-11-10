using Godot;
namespace Jianxia2.Client.Business;
// NEW select-only keyboard convenience; GUI focus and existing Tab traversal take priority.
internal static class NewConfiguredTargetCycleShortcut
{
 internal static bool Matches(InputEvent input,bool worldReady,bool anyGuiFocus,bool modalOpen)=>
  worldReady&&!anyGuiFocus&&!modalOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.T} key&&
  !key.CtrlPressed&&!key.AltPressed&&!key.MetaPressed&&!key.ShiftPressed;
}
