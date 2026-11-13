// Controlled external boundaries. These are NOT Godot, native navigation, or real Main.
using Jianxia2.Shared.ConfiguredWorld;
namespace Godot
{
 public enum Key {None,Escape,Space,M,Key1,Kp1,Other}
 public enum MouseButton {Left,Right,Middle,Other}
 public class InputEvent {}
 public sealed class InputEventMouseButton:InputEvent {public bool Pressed{get;set;}public MouseButton ButtonIndex{get;set;}}
 public sealed class InputEventScreenTouch:InputEvent {public bool Pressed{get;set;}}
 public sealed class InputEventKey:InputEvent {public bool Pressed{get;set;}public bool Echo{get;set;}public Key Keycode{get;set;}}
 public class Label
 {
  private string text="";
  public int Writes {get;private set;}
  public Action? NextWrite {get;set;}
  public string Text {get=>text;set{text=value;Writes++;var action=NextWrite;NextWrite=null;action?.Invoke();}}
 }
}
namespace Jianxia2.Client.World
{
 // Intentionally a controlled plan facade. No native path/arrival proof is claimed.
 internal sealed class NewConfiguredNpcApproachPlan
 {
  internal NewConfiguredEntityState Target {get;}
  internal double X {get;} internal double Z {get;}
  private readonly NewConfiguredWorldPosition start;
  internal NewConfiguredNpcApproachPlan(NewConfiguredWorldPosition from,NewConfiguredEntityState target,double x,double z)
  {start=from;Target=target;X=x;Z=z;}
  internal static bool ValidTarget(NewConfiguredEntityState? target)=>target is{Alive:true,Generation:>0}&&target.Entity.IsNpc;
  internal bool MatchesStart(NewConfiguredWorldPosition p,NewConfiguredEntityState target)=>p==start&&target==Target;
  internal bool HasNativeArrival(NewConfiguredWorldPosition p)=>p.X==X&&p.Z==Z;
 }
}
