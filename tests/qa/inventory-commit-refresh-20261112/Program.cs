using System;
using System.IO;
using System.Collections.Immutable;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
internal static class Program
{
 static int assertions,cases;
 static string H(char c)=>new(c,64);
 static void A(bool value,string why){assertions++;if(!value)throw new InvalidDataException(why);}
 static void Case(string name,Action test){test();cases++;Console.WriteLine("CASE "+name+" PASS");}
 static NewTrainingEquipmentClientContext C(NewConfiguredWorldMain h)=>h.TrainingEquipmentReplyContext!;
 static NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentRequest q,bool equipped=false)=>new(q.Owner,14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,equipped?8:7,H(equipped?'d':'c'),NewConfiguredInventoryRead.InventorySha256(ImmutableArray.Create(new NewInventoryReadRow(NewTrainingEquipmentProtocol.RawKey,1))),NewTrainingEquipmentProtocol.RawKey,NewTrainingEquipmentProtocol.DisplayItemType,1,true,equipped,H('f'),H(equipped?'e':'b'),NewTrainingEquipmentProtocol.DamagePolicySha256,equipped?43:25,equipped?43:25,equipped?61:25);
 static NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q,string code,bool equipped=false,NewTrainingEquipmentPrompt? prompt=null)=>new(1,q.Mode,q.RequestId,true,code,Snapshot(q,equipped),prompt);
 static NewTrainingEquipmentRequest Need(NewTrainingEquipmentRequest? r)=>r??throw new InvalidDataException("fixture request missing");
 static NewConfiguredWorldMain Ready(){var h=new NewConfiguredWorldMain();var q=Need(h.trainingEquipment.Open(C(h)));h.Deliver(Reply(q,"state"));A(h.manualLevel.Calls==0&&h.trainingEquipment.Last is not null,"read setup");return h;}
 static NewTrainingEquipmentRequest Prepare(NewConfiguredWorldMain h){var q=Need(h.trainingEquipment.Prepare(C(h),NewTrainingEquipmentAction.Equip,false,0));h.Deliver(Reply(q,"prepared",prompt:new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),NewTrainingEquipmentAction.Equip,10000,NewTrainingEquipmentProtocol.Notice)));A(h.trainingEquipment.CanConfirm(C(h)),"valid prompt");return q;}
 static NewTrainingEquipmentReply Commit(NewConfiguredWorldMain h){Prepare(h);return Reply(Need(h.trainingEquipment.Confirm(C(h),h.trainingEquipment.ViewGeneration)),"committed",true);}
 static void Throws(Action a){bool threw=false;try{a();}catch(InvalidDataException){threw=true;}A(threw,"expected invalid data");}
 static NewTrainingEquipmentReply Codec(NewTrainingEquipmentReply r)=>NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(r));
 public static void Main()
 {
  Case("current_confirm_consumed",()=>{var h=Ready();var r=Commit(h);h.Deliver(r);A(h.manualLevel.Calls==1&&h.manualLevel.Scheduled&&!h.trainingEquipment.ConfirmPending&&h.trainingEquipment.Last!.Equipped,"valid commit schedules once");});
  Case("replay_is_not_a_second_commit",()=>{var h=Ready();var r=Commit(h);h.Deliver(r);h.Deliver(r);
#if BASELINE
   A(h.manualLevel.Calls==2,"baseline witness: replay schedules again");
#else
   A(h.manualLevel.Calls==1,"replay does not schedule");
#endif
  });
  Case("unknown_request_is_not_accepted",()=>{var h=Ready();var r=Commit(h);h.Deliver(r with{RequestId=r.RequestId+999});A(h.trainingEquipment.ConfirmPending&&!h.trainingEquipment.Last!.Equipped,"unknown cannot consume flight");
#if BASELINE
   A(h.manualLevel.Calls==1,"baseline witness: unknown schedules");
#else
   A(h.manualLevel.Calls==0,"unknown does not schedule");
#endif
  });
  Case("owner_and_captured_lease_boundaries",()=>{var h=Ready();var r=Commit(h);h.TrainingEquipmentReplyContext=C(h) with{Owner=C(h).Owner with{CharacterId="replacement"}};h.Deliver(r);
#if BASELINE
   A(h.manualLevel.Calls==1,"baseline witness: state-rejected owner schedules");
#else
   A(h.manualLevel.Calls==0,"state-rejected owner no schedule");
#endif
   foreach(int changed in new[]{0,1}){var late=Ready();var receipt=Commit(late);var prior=late.trainingEquipment.Last;var ctx=C(late);late.TrainingEquipmentReplyContext=ctx with{Owner=changed==0?ctx.Owner with{Map=26,Epoch=22,WorldRevision=32}:ctx.Owner with{LifeSequence=42}};late.Deliver(receipt);A(late.manualLevel.Calls==1&&!late.trainingEquipment.ConfirmPending,"same session late commit still schedules current readonly refresh");A(ReferenceEquals(late.trainingEquipment.Last,prior)&&late.trainingEquipment.VerifiedSnapshot is null&&late.trainingEquipment.Display(C(late)) is null,"old receipt not promoted into new entry display or appearance");}
   foreach(int changed in new[]{0,1,2,3}){var other=Ready();var receipt=Commit(other);var ctx=C(other);other.TrainingEquipmentReplyContext=changed switch{0=>ctx with{Transport=new object()},1=>ctx with{LocalGeneration=2},2=>ctx with{ReceiveGeneration=2},_=>ctx with{Owner=ctx.Owner with{Connection=12}}};bool visible=other.trainingEquipment.Receive(Codec(receipt),C(other),out bool accepted);A(!visible&&!accepted&&other.trainingEquipment.ConfirmPending,"different authenticated session cannot consume commit");}
   foreach(var lease in new[]{new NewKillTaskInboundLease(new LeaseTransport(),1,1),new(h.connection,2,1),new(h.connection,1,2)}){int before=h.manualLevel.Calls;h.Raw(lease,new(NewTrainingEquipmentProtocol.Reply,new byte[]{255}));A(h.manualLevel.Calls==before,"stale reader rejected before malformed decode");}});
  Case("closed_view_still_accepts_commit",()=>{var h=Ready();var r=Commit(h);h.trainingEquipment.Close(C(h));A(!h.trainingEquipment.IsOpen,"closed");h.Deliver(r);A(h.manualLevel.Calls==1&&!h.trainingEquipment.ConfirmPending,"hidden commit schedules");});
  Case("deadline_late_commit_keeps_unknown_lock",()=>{var h=Ready();var r=Commit(h);h.Clock.Now=30001;h.Deliver(r);A(h.manualLevel.Calls==1&&h.trainingEquipment.OutcomeUnknown&&h.trainingEquipment.Open(C(h)) is null,"late accepted but remains locked");});
  Case("noncommit_and_rejection_do_not_schedule",()=>{var h=Ready();Prepare(h);var cancel=Need(h.trainingEquipment.Close(C(h)));h.Deliver(Reply(cancel,"cancelled"));A(h.manualLevel.Calls==0,"state/prepared/cancelled no commit");var h2=Ready();var q=Need(h2.trainingEquipment.Read(C(h2)));h2.Deliver(new(1,q.Mode,q.RequestId,false,"Rejected:player_dead"));A(h2.manualLevel.Calls==0,"rejected no commit");});
  Case("invalid_confirm_never_sets_out_commit",()=>{foreach(int mutation in new[]{0,1,2,3,4}){var h=Ready();var r=Commit(h);r=mutation switch{0=>r with{State=r.State! with{Owner=r.State!.Owner with{CharacterId="other"}}},1=>r with{Code="state"},2=>r with{State=r.State! with{StoreRevision=9}},3=>r with{State=r.State! with{LastOperationReceiptSha256=H('b')}},_=>r with{State=r.State! with{Equipped=false,BaseDamage=25,SourceWeaponMinimum=25,SourceWeaponMaximum=25}}};bool accepted=true;Throws(()=>h.trainingEquipment.Receive(Codec(r),C(h),out accepted));A(!accepted&&h.trainingEquipment.Faulted&&h.manualLevel.Calls==0,"full validation before out commit");}});
  Case("cannot_reopen_pending_confirm_but_hidden_receipt_settles",()=>{var h=Ready();var r=Commit(h);h.trainingEquipment.Close(C(h));A(h.trainingEquipment.Open(C(h)) is null,"pending mutation blocks reopening");h.Deliver(r);A(h.manualLevel.Calls==1&&h.trainingEquipment.Open(C(h)) is not null,"settled receipt permits fresh view");});
  Case("visible_bool_compatibility_and_raw_accepted_distinction",()=>{foreach(bool close in new[]{false,true}){var h=Ready();var r=Commit(h);if(close)h.trainingEquipment.Close(C(h));bool visible=h.trainingEquipment.Receive(Codec(r),C(h),out bool accepted);A(visible==!close&&accepted,"visibility independent of accepted commit");A(!h.trainingEquipment.Receive(Codec(r),C(h),out accepted)&&!accepted,"out reset on replay");var old=Ready();var oldReply=Commit(old);if(close)old.trainingEquipment.Close(C(old));A(old.trainingEquipment.Receive(Codec(oldReply),C(old))==!close,"two argument compatibility");}var x=Ready();var q=Need(x.trainingEquipment.Read(C(x)));A(x.trainingEquipment.Receive(Codec(Reply(q,"state")),C(x),out bool raw)&&!raw,"raw accepted read not committed");});
  Console.WriteLine($"PASS receipt refresh seam: {cases} cases, {assertions} assertions; actual state/codec and exact Main receive method; lease/presentation/refresh scheduling doubles; no full Main or network proof.");
 }
}
