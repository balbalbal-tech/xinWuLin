using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private const string ClickAttackRunningNotice="正在接近已点击怪物；到普攻距离后按服务器确认连续普攻。新点击/界面/按键取消。";
 private const string ClickAttackEndedNotice="NEW 本次自动接近／连续普攻已结束；需要攻击时请重新点击怪物。已发送的攻击和步行仍由服务器处理。";
 private sealed record ClickAttackStatusOwner(NewClickAttackOwner Intent,HeaderStatusLabel Label,object Write);
 private ClickAttackStatusOwner? clickAttackStatusOwner;
 private readonly NewConfiguredClickAttackIntent clickAttack=new();private (double X,double Z)? clickAttackGoal;private long clickAttackNextAt;
 private NewConfiguredAll31Attack? clickAttackIssuedRequest;private NewClickAttackOwner? clickAttackIssuedOwner;
 private long ClickAttackNow=>System.Environment.TickCount64;
 private NewClickAttackOwner? ClickAttackOwner
 {get{var lease=connection.CaptureReceiveLease();return lease.CanDrain&&position is{} p&&all31Client.InstanceId.Length==32?new(connection,generation,lease.Generation,p.ClientMapId,p.MapEpoch,all31Client.InstanceId):null;}}
 private void CancelClickAttack(){clickAttack.Cancel();clickAttackGoal=null;clickAttackIssuedRequest=null;clickAttackIssuedOwner=null;clickAttackStatusOwner=null;}
 private const string ClickAttackCancelledNotice="NEW 已取消本次自动接近／连续普攻；已发送的攻击和步行仍由服务器处理。";
 private void CancelClickAttackForUserAction()
 {
  var intentOwner=clickAttack.Owner;var noticeOwner=clickAttackStatusOwner;
  CancelClickAttack();
  if(!clickAttack.Active&&noticeOwner is{} notice&&ReferenceEquals(notice.Intent,intentOwner)&&notice.Intent.LocalGeneration==generation&&
   ReferenceEquals(status,notice.Label)&&notice.Label.OwnsWrite(notice.Write)&&status.Text==ClickAttackRunningNotice)
   status.Text=ClickAttackCancelledNotice;
 }
 private void ObserveClickAttackInput(InputEvent input)
 {
  if(!clickAttack.Active)return;
  if(input is InputEventMouseButton{Pressed:true}||input is InputEventScreenTouch{Pressed:true}||input is InputEventKey{Pressed:true,Echo:false})CancelClickAttackForUserAction();
 }
 private bool ClickAttackAdmitted=>!exiting&&connection.Connected&&ready&&TalkFamilyWorldAdmitted&&PlayerHealthAllowsAction&&!PlayerHealthHeroDead&&position is not null&&map is not null&&mountedEpoch==position.MapEpoch&&options?.All31CombatEnabled==true&&all31MapRegistry is not null&&all31Client.HasPublished&&!travelSent&&pendingPortal is null&&!BasicAttackModalOpen&&!BasicAttackTextFocused&&npcClient.Pending is null;
 private void RequestClickAttack(uint entity)
 {
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();pendingPortal=null;
  if(all31MapRegistry?.ReadOnly.ContainsKey(entity)==true){CloseNpc();status.Text=all31MapRegistry.ReadOnlyReason(entity);return;}
  if(!ClickAttackAdmitted||presentation is null||ClickAttackOwner is not{} owner||!all31MapRegistry!.Candidates.ContainsKey(entity)||!all31Client.Published.TryGetValue(entity,out var life)||life.Hp<=0)return;
  CloseNpc();pendingPortal=null;
  if(!RememberClickedTargetBeforeApproach(entity,life.Generation,owner))return;
  clickAttack.Begin(owner,entity,life.Generation,ClickAttackNow);presentation.SelectNewCombatTarget(entity);
  var noticeLabel=status;var noticeWrite=noticeLabel.WriteOwnedText(ClickAttackRunningNotice);
  if(ReferenceEquals(clickAttack.Owner,owner)&&owner.LocalGeneration==generation&&ReferenceEquals(status,noticeLabel)&&noticeLabel.OwnsWrite(noticeWrite))
   clickAttackStatusOwner=new(owner,noticeLabel,noticeWrite);
  TickClickAttack();
 }
 private bool ClickAttackTargetPosition(uint entity,NewConfiguredAll31HealthRow life,out double x,out double z)
 {
  x=z=0;if(ordinaryPoseNegotiated)return OrdinaryClickAttackPosition(entity,life,out x,out z);
  if(!RuntimeAttackPose(entity,out long? revision))return false;
  if(revision is null){if(all31MapRegistry is null||!all31MapRegistry.Candidates.TryGetValue(entity,out var source))return false;x=source.X;z=source.Z;return true;}
  if(options?.FieldAiV4Enabled==true&&CurrentFieldAiV4Scope is{} v4)return fieldAiV4.TryPosition(generation,v4,entity,life.Generation,life.TargetRevision,FieldAiNow,out x,out z);
  if(options?.FieldAiV3Enabled==true&&CurrentFieldAiV3Scope is{} v3)return fieldAiV3.TryPosition(generation,v3,entity,life.Generation,life.TargetRevision,FieldAiNow,out x,out z);
  if(options?.FieldAiV2Enabled==true&&CurrentFieldAiV2Scope is{} v2)return fieldAiV2.TryPosition(generation,v2,entity,life.Generation,life.TargetRevision,FieldAiNow,out x,out z);
  return CurrentFieldAiScope is{} v1&&fieldAi.TryPosition(v1,entity,life.Generation,life.TargetRevision,FieldAiNow,out x,out z);
 }
 private void TickClickAttack()
 {
  if(!clickAttack.Active)return;
  var intentOwner=clickAttack.Owner;var noticeOwner=clickAttackStatusOwner;
  if(!ClickAttackAdmitted||!all31Client.Published.TryGetValue(clickAttack.EntityId,out var life)||!clickAttack.Validate(ClickAttackOwner,life.Generation,life.Hp>0,ClickAttackNow))
  {
   CancelClickAttack();
   if(noticeOwner is{} notice&&ReferenceEquals(notice.Intent,intentOwner)&&notice.Intent.LocalGeneration==generation&&
    ReferenceEquals(status,notice.Label)&&notice.Label.OwnsWrite(notice.Write)&&status.Text==ClickAttackRunningNotice)
    status.Text=ClickAttackEndedNotice;
   return;
  }
  if(clickAttack.AwaitingCompleteHealth(life.TargetRevision,all31Client.Ready)||!all31Client.Ready)return;
  // A known non-commit pose rejection waits only for a strictly newer, fully admitted same-life pose.
  if(clickAttack.ReobserveAfterPose>0&&(!RuntimeAttackPose(clickAttack.EntityId,out long? refreshedPose)||clickAttack.AwaitingNewPose(refreshedPose)))return;
  if(clickAttackGoal is{} goal)
  {
   double gx=position!.X-goal.X,gz=position.Z-goal.Z;
   // Move acceptance increments revision BEFORE path traversal. Never attack just because ACK arrived.
   if(commandRevision is not null||queuedMove is not null||gx*gx+gz*gz>.08*.08)return;
   clickAttackGoal=null;
  }
  if(commandRevision is not null||queuedMove is not null)return;
  if(!ClickAttackTargetPosition(clickAttack.EntityId,life,out double tx,out double tz))return; // only fresh complete-frame pose, no visual transform fallback
  double dx=position!.X-tx,dz=position.Z-tz;
  // Ordinary native contact also needs the same direct segment as the Host hit geometry.
  // A nearby target across an obstacle follows the existing bounded approach instead.
  if(dx*dx+dz*dz<=NewConfiguredNearestAttack.Range*NewConfiguredNearestAttack.Range&&(!ordinaryPoseNegotiated||map!.UsesExperimentalPointRoad||map!.IsNativeOrdinarySegment(position.X,position.Z,tx,tz)))
  {
   if(ClickAttackNow<clickAttackNextAt)return;
   AttackAll31Monster(clickAttack.EntityId);return;
  }
  if(!clickAttack.AddLeg()||!map!.TryConfiguredClickAttackPath(position,tx,tz,out double x,out double z)){CancelClickAttack();status.Text="本次自动接近检查未确认路线；不代表目标不可达。请先走近或换位置，再点击怪物；未发送超距攻击。";return;}
  clickAttackGoal=(x,z);queuedMove=(x,z);FlushMove();
  if(queuedMove is not null||commandEpoch!=position.MapEpoch||commandRevision!=position.Revision){CancelClickAttack();status.Text="接近指令未被当前移动队列接纳；未发送攻击。";}
 }
 private void ObserveClickAttackIssued(NewConfiguredAll31Attack request)
 {
  clickAttackNextAt=checked(ClickAttackNow+NewConfiguredClickAttackIntent.RepeatIntervalMilliseconds);
  if(clickAttack.Active&&request.EntityId==clickAttack.EntityId&&request.Generation==clickAttack.LifeGeneration)
  {clickAttack.Issued(request.RequestSequence,request.TargetRevision);clickAttackIssuedRequest=request;clickAttackIssuedOwner=ClickAttackOwner;}
 }
 private void ObserveClickAttackResult(NewConfiguredAll31AttackResult result)
 {
  if(!clickAttack.Active||result.RequestSequence!=clickAttack.PendingSequence)return;
  var request=clickAttackIssuedRequest;var captured=clickAttackIssuedOwner;var current=ClickAttackOwner;
  // Never infer a safe retry from Diagnostic. AcceptAll31Result has admitted this reply;
  // additionally bind its complete request scope, since rejected replies permit newer world revisions upstream.
  var life=request is null?null:all31Client.Published.GetValueOrDefault(request.EntityId);
  bool exact=ordinaryPoseNegotiated&&NewConfiguredClickAttackIntent.CanReobservePoseReply(captured,current,request,result,
   position?.Revision,clickAttack.EntityId,clickAttack.LifeGeneration,life)&&clickAttack.Validate(current,life!.Generation,true,ClickAttackNow);
  if(result.Code=="Rejected:runtime_pose"&&exact&&request!.RuntimePoseRevision is >0&&
   clickAttack.ReobserveRejectedPose(result.RequestSequence,request.RuntimePoseRevision.Value))
  {clickAttackIssuedRequest=null;clickAttackIssuedOwner=null;return;} // New request/sequence only after fresh pose and original rate gates.
  clickAttack.Result(result.RequestSequence,result.Code=="Committed");
  clickAttackIssuedRequest=null;clickAttackIssuedOwner=null;if(!clickAttack.Active)clickAttackGoal=null;
 }
}

