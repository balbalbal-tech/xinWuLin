extern alias GodotApi;
namespace Godot
{
 public class Node
 {
  public const int NotificationWMWindowFocusOut=(int)GodotApi::Godot.Node.NotificationWMWindowFocusOut,NotificationApplicationFocusOut=(int)GodotApi::Godot.Node.NotificationApplicationFocusOut,NotificationWMCloseRequest=(int)GodotApi::Godot.Node.NotificationWMCloseRequest;
  public virtual void _Input(InputEvent input){} public virtual void _Notification(int what){}
  public void AddChild(object child){} public void SetMeta(string key,object value){} public Viewport GetViewport()=>new();
 }
 public sealed class Viewport{public void SetInputAsHandled(){}}
 public class InputEvent{} public class InputEventMouseButton:InputEvent{public bool Pressed{get;set;}} public class InputEventKey:InputEvent{public bool Pressed{get;set;}public bool Echo{get;set;}} public class InputEventScreenTouch:InputEvent{public bool Pressed{get;set;}}
}
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewConfiguredCombatHealthRow(uint EntityId); public sealed record NewConfiguredCombatAttack(uint EntityId); public sealed record NewConfiguredCombatResult;
}
namespace Jianxia2.Client.World
{
 using Jianxia2.Shared.ConfiguredWorld;
 public sealed record NewWorldCombatMotionScope(long Generation,long MapEpoch,string InstanceId);
 public sealed class NewWorldSourceMotionPresentation
 {
  public string Name{get;set;}="";public string Diagnostic=>"fixture";public int Cancellations;public bool Active=true;
  public void Clear(){} public void Bind(NewWorldCombatMotionScope s,object hero,Func<uint,object?> resolve){} public void AcceptedFullHealth(NewWorldCombatMotionScope s,long revision,IReadOnlyCollection<NewConfiguredCombatHealthRow> rows){} public void Issued(NewWorldCombatMotionScope s,NewConfiguredCombatAttack q,NewConfiguredCombatHealthRow before,long rev){} public void AcceptedResult(NewWorldCombatMotionScope s,NewConfiguredCombatResult result){}
  public void Cancel(){Cancellations++;Active=false;}
 }
}
namespace Jianxia2.Client.Business
{
 using Godot;using Jianxia2.Client.World;using Jianxia2.Shared.ConfiguredWorld;
 public partial class NewConfiguredWorldMain:Node
 {
  private sealed record Options(bool SourceMotionEnabled,bool All31MotionEnabled);
  private sealed record Position(long MapEpoch);
  private sealed class Combat {public Dictionary<uint,NewConfiguredCombatHealthRow> Published=new();public string InstanceId="";public long PublishedRevision=0;}
  private sealed class Presentation {public object? ResolveNewWorldMotionTarget(long epoch,uint id)=>null;}
  private sealed class Hud {public bool TryDismissMenu(InputEvent input)=>false;}
  private Options? options;private bool combatJoined=false,ready=false;private Position? position=null;private long generation=1;private Combat combatClient=new();private object? hero=null;private Presentation? presentation=null;private Hud? sourceHud=null;
  internal bool AttackActive=true,ApproachActive=true,All31MotionActive=true;internal int AttackCancels,ApproachCancels,MotionCancels;internal readonly object SelectedTarget=new(),AcceptedRequest=new();internal int Sends=0;
  private void CancelClickAttack(){AttackCancels++;AttackActive=false;}private void CancelNpcApproach(){ApproachCancels++;ApproachActive=false;}private void CancelAll31Motion(){MotionCancels++;All31MotionActive=false;}private void ClearAll31Motion(){}private void ObserveClickAttackInput(InputEvent input){}private void ObserveNpcApproachInput(InputEvent input){}
  internal NewConfiguredWorldMain(bool motion){options=new(motion,false);sourceMotion=new();}
  internal int SourceCancels=>sourceMotion!.Cancellations;
 }
}
