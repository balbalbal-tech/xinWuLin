using Godot;
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewConfiguredCombatHealthRow(uint EntityId); public sealed record NewConfiguredCombatAttack(uint EntityId); public sealed record NewConfiguredCombatResult;
}
namespace Jianxia2.Client.World
{
 using Jianxia2.Shared.ConfiguredWorld;
 public sealed record NewWorldCombatMotionScope(long Generation,long MapEpoch,string InstanceId);
 public partial class NewWorldSourceMotionPresentation:Node
 {
  public string Diagnostic=>"fixture";public int Cancellations;public bool Active=true;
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
  private void CancelClickAttack(){AttackCancels++;AttackActive=false;}private void CancelNpcApproach(){ApproachCancels++;ApproachActive=false;}private void CancelAll31Motion(){MotionCancels++;All31MotionActive=false;}private void ClearAll31Motion(){}private void ObserveClickAttackInput(InputEvent input){InputObservations++;}private void ObserveNpcApproachInput(InputEvent input){}
  public NewConfiguredWorldMain(){options=new(true,false);sourceMotion=new();AddChild(sourceMotion);}
  internal int InputObservations,UnhandledObservations,CycleRequests;internal bool WorldReady=true,CycleModal;
  public override void _UnhandledInput(InputEvent input)
  {UnhandledObservations++;if(NewConfiguredTargetCycleShortcut.Matches(input,WorldReady,GetViewport().GuiGetFocusOwner() is not null,CycleModal)){CycleRequests++;GetViewport().SetInputAsHandled();}}

  internal int SourceCancels=>sourceMotion!.Cancellations;
 }
}
