using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // NEW T selects only; GUI keeps focus and normal Tab traversal. No command is constructed here.
 private bool HandleTargetCycleShortcut(InputEvent input)
 {
  if(!NewConfiguredTargetCycleShortcut.Matches(input,ClickAttackAdmitted,
     GetViewport().GuiGetFocusOwner() is not null,BasicAttackModalOpen||sourceHud?.NavigationMenuOpen==true))return false;
  GetViewport().SetInputAsHandled();
  if(BasicAttackOwner is not{} owner||ClickAttackOwner is not{} transport||all31MapRegistry is not{} registry||
     presentation is not{} view||camera is not{} eye||position is not{} at||registry.MapId!=owner.MapId||
     registry.RuntimeMapId!=owner.RuntimeMapId||view.Epoch!=owner.MapEpoch||!view.Current)return true;
  var published=all31Client.Published;string instance=all31Client.InstanceId;
  var choices=new List<MobilePracticeCycleEntry>();
  foreach(var pair in published)
  {
   var hp=pair.Value;
   if(hp.EntityId!=pair.Key||hp.Generation<1||hp.TargetRevision<1||hp.Hp<=0||hp.MaxHp<=0||hp.Hp>hp.MaxHp||
      hp.LifeId!=$"{instance}:{pair.Key}:{hp.Generation}"||!registry.Candidates.TryGetValue(pair.Key,out var source)||
      source.EntityId!=pair.Key||!view.IsAll31CyclePickable(eye,pair.Key,hp.Generation))continue;
   choices.Add(new(pair.Key,source,hp,true,true,true));
  }
  bool selected=basicAttackSelection.TryResolve(owner,instance,published,true,true,out uint previous);
  var next=MobilePracticeTargetCycle.Next(choices,selected?choices.FirstOrDefault(x=>x.Id==previous):null);
  // Geometry is only a filter. Commit the local selection only while every captured authority input remains current.
  if(!ClickAttackAdmitted||GetViewport().GuiGetFocusOwner() is not null||BasicAttackModalOpen||sourceHud?.NavigationMenuOpen==true||
     BasicAttackOwner!=owner||!SameTargetCycleTransport(transport,ClickAttackOwner)||!ReferenceEquals(position,at)||
     !ReferenceEquals(all31MapRegistry,registry)||!ReferenceEquals(all31Client.Published,published)||
     all31Client.InstanceId!=instance||!ReferenceEquals(presentation,view)||!view.Current)return true;
  CancelClickAttack(); // Only attack approach/repetition. Unrelated NPC/task navigation and accepted paths remain owned elsewhere.
  if(next is null)
  {ClearBasicAttackSelection();view.SelectNewCombatTarget(0);status.Text="当前视野没有已确认可选择的存活目标；未发送攻击或移动。";RefreshSourceHud();return true;}
  if(!published.TryGetValue(next.Id,out var chosen)||!ReferenceEquals(chosen,next.Life)||
     !registry.Candidates.TryGetValue(next.Id,out var admitted)||!ReferenceEquals(admitted,next.Creation)||
     !basicAttackSelection.TryCaptureSelection(owner,instance,published,next.Id,chosen.Generation))return true;
  view.SelectNewCombatTarget(next.Id);RefreshBasicAttackBar();RefreshSourceHud();
  status.Text=$"已选择目标 {next.Id}；T 切换，1 普攻。只选择不会自动攻击或移动。";return true;
 }
 // Clicking already selected this life visually. Capture it before approach so subsequent local cancellation retains the choice.
 private bool RememberClickedTargetBeforeApproach(uint entity,long life,NewClickAttackOwner expected)
 {
  if(BasicAttackOwner is not{} owner||!SameTargetCycleTransport(expected,ClickAttackOwner)||
     all31MapRegistry is not{} registry||registry.MapId!=owner.MapId||registry.RuntimeMapId!=owner.RuntimeMapId||
     !registry.Candidates.ContainsKey(entity)||!all31Client.HasPublished)return false;
  return basicAttackSelection.TryCaptureSelection(owner,all31Client.InstanceId,all31Client.Published,entity,life);
 }
 private static bool SameTargetCycleTransport(NewClickAttackOwner a,NewClickAttackOwner? b)=>b is not null&&
  ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&
  a.MapId==b.MapId&&a.MapEpoch==b.MapEpoch&&a.InstanceId==b.InstanceId;
}
