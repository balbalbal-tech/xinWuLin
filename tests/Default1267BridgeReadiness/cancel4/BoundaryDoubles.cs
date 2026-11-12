namespace Probe;
public class InputEvent{} public enum Key {Escape,Other}
public sealed class InputEventKey:InputEvent { public bool Pressed=true,Echo,CtrlPressed,AltPressed,MetaPressed,ShiftPressed;public Key Keycode=Key.Escape; }
public sealed class View {public int Calls;public uint Target=9; public void SelectNewCombatTarget(uint n){Calls++;Target=n;}}
public sealed class Options {public bool All31CombatEnabled=true;}
public sealed class Label {public string Text="";}
public sealed class Viewport {public int Calls;public void SetInputAsHandled(){Calls++;}}
public partial class Subject {
 public View? presentation;public Options? options=new();public bool BasicAttackTextFocused,BasicAttackModalOpen;public int Canceled,Cleared;public Label status=new();public Viewport viewport=new();
 private void CancelClickAttack(){Canceled++;} private void ClearBasicAttackSelection(){Cleared++;} private Viewport GetViewport()=>viewport;
 public bool Invoke(InputEvent e)=>HandleCancelBasicAttackShortcut(e);
}
