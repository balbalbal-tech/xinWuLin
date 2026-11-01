using System.Collections.Immutable;
using System.Text.Json;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
var checks=new List<string>();
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks.Add(label);}
const string Aggregate="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
var transport=new object();
var owner=new NewInventoryClientOwner(transport,1,1,new("unit-only-synthetic-owner",1,25,1,10));
NewInventoryClientIngress Ingress(NewInventoryClientOwner o)=>new(o.Transport,o.LocalGeneration,o.ReceiveGeneration);
byte[] Empty(NewInventoryReadRequest request,long? world=null)=>NewConfiguredInventoryRead.EncodeReply(new(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Page","ok",new(request.Owner.CharacterId,request.Owner.ConnectionGeneration,request.Owner.MapId,request.Owner.MapEpoch,world??request.Owner.WorldRevision,7,Aggregate,NewConfiguredInventoryRead.InventorySha256(ImmutableArray<NewInventoryReadRow>.Empty)),new(0,0,1,ImmutableArray<NewInventoryReadRow>.Empty)));
(NewConfiguredInventoryReadClientState state,Clock clock,NewInventoryReadRequest request) Fresh(NewInventoryClientOwner? o=null){var c=new Clock();var s=new NewConfiguredInventoryReadClientState(c);var current=o??owner;s.Activate(current,NewConfiguredInventoryRead.Mode);return(s,c,s.Refresh(current)!);}
{
 var(s,c,r)=Fresh();Check(s.IsOpen&&s.Loading,"fresh explicit refresh is pending");Check(s.Refresh(owner) is null,"no duplicate refresh while pending");Check(s.Receive(Ingress(owner),owner,true,Empty(r)),"empty same-owner reply accepted");Check(s.Status=="Confirmed"&&s.Display(owner)!.Entries.IsEmpty,"confirmed empty snapshot, no item grant");Check(!s.Receive(Ingress(owner),owner,true,Empty(r)),"duplicate completed reply ignored");
 s.Retire();Check(!s.Receive(Ingress(owner),owner,true,new byte[]{255}),"closed malformed late reply ignored before decode");Check(!s.IsOpen&&s.Display(owner) is null,"late reply cannot reopen retired state");
 s.Activate(owner,NewConfiguredInventoryRead.Mode);var newer=s.Refresh(owner)!;Check(newer.RequestId>r.RequestId,"reopen advances request sequence");Check(!s.Receive(Ingress(owner),owner,true,Empty(r))&&s.Loading,"old same-owner request cannot satisfy reopened pending read");Check(s.Receive(Ingress(owner),owner,true,Empty(newer))&&s.Status=="Confirmed","new reopened request independently succeeds");
}
foreach(var changed in new[]{owner with{Transport=new object()},owner with{LocalGeneration=2},owner with{ReceiveGeneration=2},owner with{Source=owner.Source with{CharacterId="unit-only-other"}},owner with{Source=owner.Source with{ConnectionGeneration=2}},owner with{Source=owner.Source with{MapId=3}},owner with{Source=owner.Source with{MapEpoch=2}}}){
 var(s,c,r)=Fresh();Check(!s.Receive(Ingress(owner),changed,true,new byte[]{255}),"changed authenticated owner retires before malformed decode");Check(!s.IsOpen&&s.Display(changed) is null,"changed owner cannot retain old snapshot");s.Activate(changed,NewConfiguredInventoryRead.Mode);var next=s.Refresh(changed)!;Check(!s.Receive(Ingress(owner),changed,false,Empty(r))&&s.Loading,"late old ingress cannot satisfy new owner");Check(s.Receive(Ingress(changed),changed,true,Empty(next)),"current owner read works after retirement");
}
{
 var(s,c,r)=Fresh();Check(!s.Receive(Ingress(owner) with{ReceiveGeneration=2},owner,true,new byte[]{255})&&s.Loading,"mismatched captured ingress ignored without decoding");Check(!s.Receive(Ingress(owner),owner,false,new byte[]{255})&&s.Loading,"retired actual receive lease ignored without decoding");Check(s.Receive(Ingress(owner),owner,true,Empty(r)),"valid owner request survives foreign ingress");
}
{
 var(s,c,r)=Fresh();c.Now=9999;Check(s.Receive(Ingress(owner),owner,true,Empty(r)),"reply before 10000ms accepted");var refresh=s.Refresh(owner)!;c.Now=19999;Check(!s.Receive(Ingress(owner),owner,true,Empty(refresh)),"reply exactly at 10000ms expired without Tick");Check(s.Status=="TimedOut"&&!s.Loading&&s.Display(owner) is not null,"timeout retains explicitly last-confirmed snapshot only");var retry=s.Refresh(owner)!;Check(retry.RequestId>refresh.RequestId,"timeout retry requires explicit new Refresh");Check(s.Receive(Ingress(owner),owner,true,Empty(retry)),"explicit post-timeout refresh succeeds");
}
{
 var(s,c,r)=Fresh();c.Now=10000;s.Tick(owner);Check(s.Status=="TimedOut"&&!s.Loading&&s.Display(owner) is null,"Tick timeout leaves no invented snapshot");Check(!s.Receive(Ingress(owner),owner,true,Empty(r)),"post-timeout reply not admitted");
}
{
 var(s,c,r)=Fresh();Check(s.Receive(Ingress(owner),owner,true,Empty(r,11)),"future observed world snapshot can be buffered");Check(s.Status=="AwaitingWorld"&&s.Display(owner) is null,"future world snapshot hidden until owner catches up");var advanced=owner with{Source=owner.Source with{WorldRevision=11}};Check(s.Display(advanced) is not null&&s.Status=="Confirmed","world catchup reveals already verified snapshot without new query");s.Retire();Check(s.Display(advanced) is null,"closed view state remains closed after world catchup");
}
{
 var(s,c,r)=Fresh();Check(!s.Observe(owner with{Source=owner.Source with{WorldRevision=9}})&&!s.IsOpen,"world revision regression retires state");
}
{
 var(s,c,r)=Fresh();var wrong=r with{Owner=r.Owner with{WorldRevision=11}};bool fault=false;try{s.Receive(Ingress(owner),owner,true,Empty(wrong));}catch(InvalidDataException){fault=true;}Check(fault&&!s.IsOpen&&s.Status=="Faulted","authenticated pending owner echo mismatch fails closed");
}
byte[] Owned(NewInventoryReadRequest request,string key=NewTrainingEquipmentProtocol.RawKey,int quantity=1){var rows=ImmutableArray.Create(new NewInventoryReadRow(key,quantity));return NewConfiguredInventoryRead.EncodeReply(new(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Page","ok",new(request.Owner.CharacterId,request.Owner.ConnectionGeneration,request.Owner.MapId,request.Owner.MapEpoch,request.Owner.WorldRevision,7,Aggregate,NewConfiguredInventoryRead.InventorySha256(rows)),new(1,0,1,rows)));}
{
 var(s,c,r)=Fresh();Check(!NewTrainingEquipmentInventoryEntry.CanOpen(s.Status,s.Display(owner)),"loading cannot open from inventory");s.Receive(Ingress(owner),owner,true,Owned(r));var snapshot=s.Display(owner)!;
 Check(NewTrainingEquipmentInventoryEntry.CanOpen(s.Status,snapshot),"confirmed exact1009 owned1 allows read-only destination without equipment snapshot");
 var moved=owner with{Source=owner.Source with{WorldRevision=11}};Check(NewTrainingEquipmentInventoryEntry.CanOpen(s.Status,s.Display(moved)),"normal movement need not retain exact old equipment world/root to open read destination");
 Check(!NewTrainingEquipmentInventoryEntry.CanOpen("Loading",snapshot)&&!NewTrainingEquipmentInventoryEntry.CanOpen("TimedOut",snapshot),"old confirmed display not current confirmed status rejects entry");
 Check(!NewTrainingEquipmentInventoryEntry.CanOpen("Confirmed",snapshot,"NEW-mobile-item-v1:1010")&&!NewTrainingEquipmentInventoryEntry.CanOpen("Confirmed",snapshot,"1009"),"no arbitrary/raw key interpretation");
 Check(!NewTrainingEquipmentInventoryEntry.CanOpen("Confirmed",snapshot with{Entries=ImmutableArray<NewInventoryReadRow>.Empty}),"empty inventory not granted item");
 Check(!NewTrainingEquipmentInventoryEntry.CanOpen("Confirmed",snapshot with{Entries=ImmutableArray.Create(new NewInventoryReadRow(NewTrainingEquipmentProtocol.RawKey,2))}),"quantity outside single-piece scope rejected");
 Check(!NewTrainingEquipmentInventoryEntry.CanOpen("Confirmed",snapshot with{Entries=ImmutableArray.Create(new NewInventoryReadRow(NewTrainingEquipmentProtocol.RawKey,1),new NewInventoryReadRow(NewTrainingEquipmentProtocol.RawKey,1))}),"duplicate exact row rejected defensively");
 s.Retire();Check(!NewTrainingEquipmentInventoryEntry.CanOpen(s.Status,s.Display(moved)),"closed snapshot cannot reopen destination");
}
foreach(var changed in new[]{owner with{Transport=new object()},owner with{LocalGeneration=2},owner with{ReceiveGeneration=2},owner with{Source=owner.Source with{CharacterId="other"}},owner with{Source=owner.Source with{MapId=3}},owner with{Source=owner.Source with{MapEpoch=2}}}){var(s,c,r)=Fresh();s.Receive(Ingress(owner),owner,true,Owned(r));Check(!NewTrainingEquipmentInventoryEntry.CanOpen(s.Status,s.Display(changed)),"changed authenticated inventory owner cannot open training destination");}
{
 var(s,c,r)=Fresh();s.Receive(Ingress(owner),owner,true,Owned(r,"opaque:1009"));Check(!NewTrainingEquipmentInventoryEntry.CanOpen(s.Status,s.Display(owner)),"opaque lookalike not supported item");
}
{
 var clock=new Clock();var context=new NewTrainingEquipmentClientContext(transport,1,1,new("unit-only-synthetic-owner",1,25,1,10,1));var equipment=new NewTrainingEquipmentClientState(clock);equipment.Authenticate(context,NewTrainingEquipmentProtocol.PolicySha256);
 NewTrainingEquipmentSnapshot Snapshot()=>new(context.Owner,NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,7,Aggregate,new string('b',64),NewTrainingEquipmentProtocol.RawKey,1009,1,true,false,new string('c',64),new string('d',64),NewTrainingEquipmentProtocol.DamagePolicySha256,25,18,36);
 NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q)=>NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,true,"state",Snapshot(),null)));
 var background=equipment.ReadBackground(context)!;Check(background.Operation==NewTrainingEquipmentOperation.Read&&!equipment.IsOpen,"background read pending without panel");var opened=equipment.Open(context)!;Check(opened.Operation==NewTrainingEquipmentOperation.Read&&opened.RequestId>background.RequestId,"explicit entry retires background read and sends only fresh Read");
 Check(!equipment.CanPrepare(context,NewTrainingEquipmentAction.Equip,false)&&!equipment.CanConfirm(context),"no write grant before fresh server state");Check(!equipment.Receive(Reply(background),context)&&equipment.Pending&&equipment.Last is null,"late background reply cannot override explicit fresh Read");
 equipment.Receive(Reply(opened),context);Check(equipment.CanPrepare(context,NewTrainingEquipmentAction.Equip,false)&&!equipment.CanConfirm(context),"fresh owned state permits only original Prepare, never automatic Confirm");equipment.Close(context,false);Check(!equipment.IsOpen&&!equipment.Receive(Reply(opened),context),"late reply after page close cannot reopen");
 var reopen=equipment.Open(context)!;Check(!equipment.Receive(Reply(opened),context)&&equipment.Pending,"old closed read cannot cover newly opened request");equipment.Receive(Reply(reopen),context);var prepare=equipment.Prepare(context,NewTrainingEquipmentAction.Equip,false,0)!;Check(prepare.Operation==NewTrainingEquipmentOperation.Prepare,"mutation still requires explicit original Prepare");equipment.Close(context,false);Check(equipment.MutationPending&&equipment.Open(context) is null,"close Prepare still blocks opening another read page until settlement");equipment.TransportFailed(prepare.RequestId);Check(equipment.OutcomeUnknown&&equipment.Open(context) is null,"unknown mutation cannot be cleared by inventory navigation");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scope="production InventoryClientState plus readonly entry helper synthetic protocol snapshots; no network/Host/save/actual UI or mutation authority",checks=checks.Count,labels=checks}));
sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
