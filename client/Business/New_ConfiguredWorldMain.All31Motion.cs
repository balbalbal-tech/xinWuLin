using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private All31SourceMotionPresentation? all31Motion;
 private MotionScope? all31MotionScope;
 private MotionScope? CurrentAll31MotionScope=>options?.All31MotionEnabled==true&&PlayerHealthAllowsAction&&ready&&combatJoined&&position is not null&&all31MapRegistry is not null&&all31Client.HasPublished&&all31Client.InstanceId.Length==32?new(generation,position.ClientMapId,all31MapRegistry.RuntimeMapId,position.MapEpoch,all31Client.InstanceId):null;
 private void ObserveAll31MotionHealth(NewConfiguredAll31HealthSnapshot snapshot)
 {
  if(CurrentAll31MotionScope is not{} scope||hero is null||presentation is null||all31MapRegistry is null)return;
  if(all31Motion is null){all31Motion=new(){Name="All31SourceMotionPresentation"};AddChild(all31Motion);}
  if(all31MotionScope!=scope){all31Motion.Clear();all31MotionScope=scope;all31Motion.Bind(scope,all31MapRegistry,hero,id=>presentation?.ResolveAll31ReceiptTarget(scope.MapEpoch,id));}
  all31Motion.AcceptedHealth(scope,snapshot);SetMeta("all31_source_motion",all31Motion.Diagnostic);
 }
 private void ObserveAll31MotionIssued(NewConfiguredAll31Attack request)
 {if(CurrentAll31MotionScope is{} scope&&all31MotionScope==scope&&all31Client.Published.TryGetValue(request.EntityId,out var before))all31Motion?.Issued(scope,request,before,all31Client.PublishedRevision);}
 private void ObserveAll31MotionResult(NewConfiguredAll31AttackResult result)
 {if(CurrentAll31MotionScope is{} scope&&all31MotionScope==scope)all31Motion?.AcceptedResult(scope,result);}
 private void CancelAll31Motion()=>all31Motion?.Cancel();
 private void ClearAll31Motion(){all31Motion?.Clear();all31MotionScope=null;}
}
