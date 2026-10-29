using Jianxia2.BusinessHost;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
int checks=0;
void Check(bool yes){if(!yes)throw new Exception("check_"+checks);checks++;}
void Reject(Action action,string code){try{action();throw new Exception("accepted_bad_drain");}catch(InvalidDataException e){Check(e.Message==code);}}
// All inputs normally first pass the actual strict DecodeRequest in Host.
// Three contexts: ordinary transfer, health transfer, same-map health revive.
foreach(var kind in new[]{"ordinary_transfer","health_transfer","health_revive"})
{
 var before=new NewConfiguredWorldPosition(39,1000039,6,22,1,2);
 var after=new NewConfiguredWorldPosition(kind=="health_revive"?39u:3u,kind=="health_revive"?1000039:1000003,7,23,4,5);
 var request=new NewInventoryReadRequest(1,NewConfiguredInventoryRead.Mode,1,new("owner",9,39,6,22));
 long Drain(NewInventoryReadRequest q,NewConfiguredWorldPosition? b=null,NewConfiguredWorldPosition? a=null)=>NewConfiguredInventoryRosterDrain.RequireRetired(q,"owner",9,b??before,a??after);
 Check(Drain(request)==6);Check(Drain(request with{Owner=request.Owner with{WorldRevision=1}})==6);
 foreach(var owner in new[]{request.Owner with{CharacterId="other"},request.Owner with{ConnectionGeneration=10},request.Owner with{MapId=3},request.Owner with{MapEpoch=5},request.Owner with{MapEpoch=7},request.Owner with{WorldRevision=0},request.Owner with{WorldRevision=23}})
  Reject(()=>Drain(request with{Owner=owner}),"inventory_roster_retired_owner_scope");
 Reject(()=>NewConfiguredInventoryRosterDrain.RequireRetired(request,"owner",9,null,after),"inventory_roster_retired_transition");
 Reject(()=>Drain(request,a:after with{MapEpoch=8}),"inventory_roster_retired_transition");
 Reject(()=>Drain(request,a:after with{Revision=24}),"inventory_roster_retired_transition");
}
if(checks!=36)throw new Exception("count");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="pure queued-read exact retired-owner validation; no Host/Store/socket"}));
