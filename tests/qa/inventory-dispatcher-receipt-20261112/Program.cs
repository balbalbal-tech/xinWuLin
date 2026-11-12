using System.Collections.Immutable;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
internal static class Program
{
 static int assertions,cases;
 static string H(char c)=>new(c,64);
 static void A(bool value,string why){assertions++;if(!value)throw new InvalidDataException(why);}
 static NewTrainingEquipmentClientContext C(NewConfiguredWorldMain h)=>h.TrainingEquipmentReplyContext!;
 static NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentRequest q,bool equipped=false)=>new(q.Owner,14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,equipped?8:7,H(equipped?'d':'c'),NewConfiguredInventoryRead.InventorySha256(ImmutableArray.Create(new NewInventoryReadRow(NewTrainingEquipmentProtocol.RawKey,1))),NewTrainingEquipmentProtocol.RawKey,NewTrainingEquipmentProtocol.DisplayItemType,1,true,equipped,H('f'),H(equipped?'e':'b'),NewTrainingEquipmentProtocol.DamagePolicySha256,equipped?43:25,equipped?43:25,equipped?61:25);
 static NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q,string code,bool equipped=false,NewTrainingEquipmentPrompt? prompt=null)=>new(1,q.Mode,q.RequestId,true,code,Snapshot(q,equipped),prompt);
 static NewTrainingEquipmentRequest Need(NewTrainingEquipmentRequest? r)=>r??throw new InvalidDataException("fixture request missing");

 static async Task Receive(NewConfiguredWorldMain h,NewTrainingEquipmentReply r){h.Feed(r);await h.Queued(1);var d=h.Drain();A(d.Packets==1&&d.Stop==ReceiveDrainStop.Empty,"one real packet");}
 static async Task Ready(NewConfiguredWorldMain h){var q=Need(h.trainingEquipment.Open(C(h)));await Receive(h,Reply(q,"state"));A(h.manualLevel.Calls==0,"read not commit");}
 static async Task<NewTrainingEquipmentReply> Commit(NewConfiguredWorldMain h){var q=Need(h.trainingEquipment.Prepare(C(h),NewTrainingEquipmentAction.Equip,false,0));await Receive(h,Reply(q,"prepared",prompt:new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),NewTrainingEquipmentAction.Equip,10000,NewTrainingEquipmentProtocol.Notice)));A(h.trainingEquipment.CanConfirm(C(h)),"confirmable");return Reply(Need(h.trainingEquipment.Confirm(C(h),h.trainingEquipment.ViewGeneration)),"committed",true);}
 static async Task Run(string name,Func<NewConfiguredWorldMain,Task> test){await using(var h=new NewConfiguredWorldMain()){await Ready(h);await test(h);}cases++;Console.WriteLine("CASE "+name+" PASS");}
 public static async Task Main()
 {
  await Run("known_replay_unknown_real_queue",async h=>{var r=await Commit(h);h.Feed(r with{RequestId=r.RequestId+999});h.Feed(r);h.Feed(r);await h.Queued(3);var d=h.Drain();A(d.Packets==3&&d.Stop==ReceiveDrainStop.Empty,"three dispatched");A(h.manualLevel.Calls==1&&!h.trainingEquipment.ConfirmPending,"only actual consumption schedules");});
  await Run("hidden_commit_real_queue",async h=>{var r=await Commit(h);h.trainingEquipment.Close(C(h));await Receive(h,r);A(h.manualLevel.Calls==1&&!h.trainingEquipment.IsOpen,"hidden consumed");});
  await Run("budget64_defers_commit",async h=>{var r=await Commit(h);for(int j=0;j<64;j++)h.Feed(new Packet(65000,Array.Empty<byte>()));h.Feed(r);await h.Queued(65);var first=h.Drain();A(first.Packets==64&&first.Stop==ReceiveDrainStop.Budget&&h.manualLevel.Calls==0&&h.Other==64,"budget consumes unknown slots");var last=h.Drain();A(last.Packets==1&&last.Stop==ReceiveDrainStop.Empty&&h.manualLevel.Calls==1,"next drain commits");});
  await Run("owner_replaced_after_first_packet",async h=>{var r=await Commit(h);h.Feed(r);h.Feed(r);await h.Queued(2);int before=h.Admitted;h.AfterDispatch=h.ReplaceOwner;var d=h.Drain();A(d.Packets==1&&d.Stop==ReceiveDrainStop.OwnerChanged&&h.Admitted==before+1,"no second old-owner callback");A(h.manualLevel.Calls==1,"first callback completed prefix");});
  await Run("current_malformed_rejected",async h=>{await Commit(h);h.Feed(new Packet(NewTrainingEquipmentProtocol.Reply,new byte[]{255}));await h.Queued(1);var d=h.Drain();A(d.Packets==1&&d.Stop==ReceiveDrainStop.Rejected&&h.Rejected==1&&h.manualLevel.Calls==0,"current malformed rejected");});
  await Run("replacement_inside_throwing_callback",async h=>{await Commit(h);h.Feed(new Packet(65000,Array.Empty<byte>()));await h.Queued(1);h.BeforeDispatch=()=>{h.ReplaceOwner();throw new InvalidDataException("old callback failed");};var d=h.Drain();A(d.Packets==1&&d.Stop==ReceiveDrainStop.OwnerChanged&&h.Rejected==0&&h.Closed==0,"old error cannot hit new owner");});
  await Run("eof_blocks_queued_commit",async h=>{var r=await Commit(h);h.Feed(r);await h.Queued(1);h.Stream.Eof();await h.ReaderEnded.WaitAsync(TimeSpan.FromSeconds(2));var d=h.Drain();A(d.Packets==0&&d.Stop==ReceiveDrainStop.Closed&&h.Closed==1&&h.manualLevel.Calls==0,"closed queue is not admitted");});
  await Run("frontend_notice_preempts_drain",async h=>{var r=await Commit(h);h.Feed(r);await h.Queued(1);h.Stream.Eof();await h.ReaderEnded.WaitAsync(TimeSpan.FromSeconds(2));A(h.FrontendTick() is null&&h.NoticeStops==1&&h.Closed==0&&h.manualLevel.Calls==0,"notice gate precedes dispatcher");});
  Console.WriteLine($"PASS real dispatcher receipt seam: {cases} cases, {assertions} assertions; owned stream and frontend/presentation/scheduling doubles; no full Main or network proof.");
 }
}
