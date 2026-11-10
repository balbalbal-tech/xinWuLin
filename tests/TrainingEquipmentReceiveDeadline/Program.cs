using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static int checks;
 static string H(char c)=>new(c,64);
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 static bool Complete(string s)=>s.StartsWith("水火棍已领取并保存")||s.StartsWith("已装备这件水火棍并保存")||s.StartsWith("已卸下水火棍并保存");
 sealed class Clock:TimeProvider{long stamp;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>stamp;public void Advance(long milliseconds=30001)=>stamp+=milliseconds;}
 sealed record Flow(NewTrainingEquipmentClientState State,NewTrainingEquipmentClientContext Context,NewTrainingEquipmentRequest Confirm,NewTrainingEquipmentSnapshot After,Clock Clock);
 static NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q,string code,NewTrainingEquipmentSnapshot state,NewTrainingEquipmentPrompt? prompt=null)=>NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,true,code,state,prompt)));
 static Flow Prepare(NewTrainingEquipmentAction action)
 {
  var clock=new Clock();var state=new NewTrainingEquipmentClientState(clock);var c=new NewTrainingEquipmentClientContext(new(),1,1,new("synthetic-owner",1,25,1,1,1));
  bool owned=action!=NewTrainingEquipmentAction.Claim,equipped=action==NewTrainingEquipmentAction.Unequip;
  var before=new NewTrainingEquipmentSnapshot(c.Owner,NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,1,H('a'),H('b'),NewTrainingEquipmentProtocol.RawKey,1009,owned?1:0,owned,equipped,owned?H('c'):"",owned?H('d'):"",NewTrainingEquipmentProtocol.DamagePolicySha256,equipped?43:25,equipped?43:25,equipped?61:25);
  state.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);var read=state.Open(c)!;
  Check(state.Receive(Reply(read,"state",before),c)&&!Complete(state.Status),action+"_read_not_completion");
  var prepare=state.Prepare(c,action,true,NewTrainingEquipmentProtocol.TrainingNpcEntity)!;
  Check(prepare is not null&&!Complete(state.Status),action+"_prepare_request_not_completion");
  Check(state.Receive(Reply(prepare!,"prepared",before,new(Guid.NewGuid(),action,10000,NewTrainingEquipmentProtocol.Notice)),c)&&state.CanConfirm(c)&&!Complete(state.Status),action+"_prepared_not_completion");
  var confirm=state.Confirm(c,state.ViewGeneration)!;Check(confirm is not null&&!Complete(state.Status),action+"_confirm_pending_not_completion");
  bool nextEquipped=action==NewTrainingEquipmentAction.Equip;
  var after=before with{StoreRevision=2,AggregateSha256=H('e'),InventorySha256=action==NewTrainingEquipmentAction.Claim?H('f'):before.InventorySha256,OwnedQuantity=1,Claimed=true,Equipped=nextEquipped,ClaimReceiptSha256=action==NewTrainingEquipmentAction.Claim?H('1'):before.ClaimReceiptSha256,LastOperationReceiptSha256=H('2'),BaseDamage=nextEquipped?43:25,SourceWeaponMinimum=nextEquipped?43:25,SourceWeaponMaximum=nextEquipped?61:25};
  return new(state,c,confirm!,after,clock);
 }
 static void Main()
 {
  foreach(var action in new[]{NewTrainingEquipmentAction.Claim,NewTrainingEquipmentAction.Equip,NewTrainingEquipmentAction.Unequip})
  {
   var f=Prepare(action);Check(f.State.Receive(Reply(f.Confirm,"committed",f.After),f.Context),action+"_matched_receipt_admitted");
   string expected=action switch{NewTrainingEquipmentAction.Claim=>"水火棍已领取并保存；尚未装备。",NewTrainingEquipmentAction.Equip=>"已装备这件水火棍并保存；总持有仍为1。",_=>"已卸下水火棍并保存；总持有仍为1。"};
   Check(f.State.Status.StartsWith(expected)&&f.State.Status.Contains("可能未命中"),action+"_exact_action_feedback");
   Check(f.State.Display(f.Context)==f.After&&!f.State.Pending&&!f.State.OutcomeUnknown,action+"_authority_and_pending_preserved");
   string status=f.State.Status;Check(!f.State.Receive(Reply(f.Confirm,"committed",f.After),f.Context)&&f.State.Status==status,action+"_duplicate_receipt_ignored");
  }
  foreach(bool timeout in new[]{false,true})
  {
   var f=Prepare(NewTrainingEquipmentAction.Claim);if(timeout){f.Clock.Advance();f.State.Tick(f.Context);}else f.State.TransportFailed(f.Confirm.RequestId);
   Check(f.State.OutcomeUnknown&&!Complete(f.State.Status),"unknown_before_late_"+timeout);
   f.State.Receive(Reply(f.Confirm,"committed",f.After),f.Context);
   Check(f.State.OutcomeUnknown&&f.State.Status.StartsWith("已收到迟到回执")&&!Complete(f.State.Status)&&!f.State.CanPrepare(f.Context,NewTrainingEquipmentAction.Claim,true),"late_receipt_keeps_unknown_"+timeout);
  }
  var rejected=Prepare(NewTrainingEquipmentAction.Equip);rejected.State.Receive(new(1,NewTrainingEquipmentProtocol.Mode,rejected.Confirm.RequestId,false,"Rejected:test"),rejected.Context);Check(rejected.State.Status=="服务端拒绝：Rejected:test"&&!Complete(rejected.State.Status),"rejection_not_success");
  var stale=Prepare(NewTrainingEquipmentAction.Claim);Check(!stale.State.Receive(Reply(stale.Confirm,"committed",stale.After),stale.Context with{Transport=new object()})&&stale.State.Pending&&!Complete(stale.State.Status),"foreign_session_ignored");
  foreach(string bad in new[]{"owner","revision","receipt","conservation"})
  {
   var f=Prepare(NewTrainingEquipmentAction.Equip);var s=bad switch{"owner"=>f.After with{Owner=f.After.Owner with{CharacterId="other"}},"revision"=>f.After with{StoreRevision=3},"receipt"=>f.After with{LastOperationReceiptSha256=H('d')},_=>f.After with{Equipped=false,BaseDamage=25,SourceWeaponMinimum=25,SourceWeaponMaximum=25}};
   bool threw=false;try{f.State.Receive(Reply(f.Confirm,"committed",s),f.Context);}catch(InvalidDataException){threw=true;}
   Check(threw&&f.State.Faulted&&f.State.OutcomeUnknown&&f.State.Last is null&&!Complete(f.State.Status),"invalid_"+bad+"_cannot_report_success");
  }
  foreach(var action in new[]{NewTrainingEquipmentAction.Claim,NewTrainingEquipmentAction.Equip,NewTrainingEquipmentAction.Unequip})
  foreach(long delay in new long[]{29999,30000,30001})
  {
   var f=Prepare(action);f.Clock.Advance(delay);bool late=delay>=30000;
   Check(f.State.Receive(Reply(f.Confirm,"committed",f.After),f.Context),action+"_receive_before_tick_admitted_"+delay);
   Check(f.State.OutcomeUnknown==late&&Complete(f.State.Status)==!late,action+"_receive_enforces_deadline_"+delay);
   Check(!f.State.Pending&&f.State.Last==f.After&&(late?f.State.VerifiedSnapshot is null:f.State.VerifiedSnapshot is not null),action+"_late_still_reconciles_without_projection_"+delay);
   if(late)Check(f.State.Status.StartsWith("已收到迟到回执")&&!f.State.CanPrepare(f.Context,NewTrainingEquipmentAction.Unequip,false),action+"_late_locked_"+delay);
  }
  foreach(bool foreignRequest in new[]{false,true})
  {
   var f=Prepare(NewTrainingEquipmentAction.Claim);f.Clock.Advance();var response=Reply(f.Confirm,"committed",f.After);
   Check(!f.State.Receive(foreignRequest?response with{RequestId=response.RequestId+99}:response,foreignRequest?f.Context:f.Context with{Transport=new object()})&&!f.State.OutcomeUnknown&&f.State.Pending,"unmatched_reply_cannot_set_unknown_"+foreignRequest);
   f.State.Receive(response,f.Context);Check(f.State.OutcomeUnknown&&!Complete(f.State.Status),"matching_late_after_unmatched_locked_"+foreignRequest);
  }
  var malformed=Prepare(NewTrainingEquipmentAction.Equip);malformed.Clock.Advance();bool invalid=false;
  try{malformed.State.Receive(Reply(malformed.Confirm,"committed",malformed.After with{LastOperationReceiptSha256=H('d')}),malformed.Context);}catch(InvalidDataException){invalid=true;}
  Check(invalid&&malformed.State.Faulted&&malformed.State.OutcomeUnknown&&malformed.State.Last is null,"late_bad_receipt_still_fails_validation");
  foreach(long delay in new long[]{9999,10000,30000,30001})
  {
   var clock=new Clock();var state=new NewTrainingEquipmentClientState(clock);var c=new NewTrainingEquipmentClientContext(new(),1,1,new("prepare-owner",1,25,1,1,1));
   var before=new NewTrainingEquipmentSnapshot(c.Owner,NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,1,H('a'),H('b'),NewTrainingEquipmentProtocol.RawKey,1009,0,false,false,"","",NewTrainingEquipmentProtocol.DamagePolicySha256,25,25,25);
   state.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);var read=state.Open(c)!;state.Receive(Reply(read,"state",before),c);var q=state.Prepare(c,NewTrainingEquipmentAction.Claim,true,NewTrainingEquipmentProtocol.TrainingNpcEntity)!;clock.Advance(delay);
   Check(state.Receive(Reply(q,"prepared",before,new(Guid.NewGuid(),NewTrainingEquipmentAction.Claim,10000,NewTrainingEquipmentProtocol.Notice)),c),"prepare_reply_admitted_"+delay);
   Check(state.OutcomeUnknown==(delay>=30000)&&state.CanConfirm(c)==(delay<10000)&&!Complete(state.Status),"prepare_capability_and_mutation_deadlines_distinct_"+delay);
  }
  Console.WriteLine("TRAINING_EQUIPMENT_RECEIVE_DEADLINE PASS "+checks);
 }
}
