using System.Collections.Immutable;
using System.Text.Json;
using Jianxia2.Client.Business.Inventory;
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
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scope="pure InventoryClientState tests with empty protocol snapshots only; no network, Host, save edits, items or UI rendering",checks=checks.Count,labels=checks}));
sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
