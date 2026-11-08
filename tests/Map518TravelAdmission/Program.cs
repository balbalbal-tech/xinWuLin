using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
var root=args[0];var baseRoot=args[1];byte[] production=File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json"));
var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(production,NewConfiguredWorldContract.Json)!;
var baseline=original with{Maps=original.Maps.Where(m=>m.ClientMapId is 1 or 67 or 518).ToArray()};
byte[] nav518=File.ReadAllBytes(Path.Combine(root,"tests/Map518ClientNavigation/resources/navigation.json.gz"));
byte[] Read(NewConfiguredMap r)=>r.ClientMapId==518?nav518:File.ReadAllBytes(Path.Combine(baseRoot,"client/assets/maps",r.ResourceName,"navigation.json.gz"));
byte[] Bytes(NewConfiguredWorldConfiguration c)=>JsonSerializer.SerializeToUtf8Bytes(c,NewConfiguredWorldContract.Json);
var contract=NewConfiguredMapSourceContracts.Load(Path.Combine(root,"tests/Map518SourceContract/selection.json"));int checks=0;
void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
var legacy=NewConfiguredWorldCatalog.Compile(Bytes(baseline),Read,semanticIdentity:true);var disabled=NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(baseline),Read,contract);
Check(new NewConfiguredWorldTravel(legacy,[]).Portals.SequenceEqual(new NewConfiguredWorldTravel(disabled,[]).Portals),"existing1/67 guide graph unchanged");
var row=baseline.Maps.Single(m=>m.ClientMapId==518) with{Availability=NewConfiguredWorldContract.NavigationReady,NavigationSha256=Convert.ToHexString(SHA256.HashData(nav518)).ToLowerInvariant(),EntryX=26.525400161743164,EntryZ=35.26380157470703,EntryPolicy=NewConfiguredMapSourceContracts.OriginalTeleportPolicy};
var candidate=baseline with{Maps=baseline.Maps.Select(m=>m.ClientMapId==518?row:m).ToArray()};var catalog=NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(candidate),Read,contract);
Check(catalog.PlayableMaps.Count==3,"navigation candidate exists only in memory");Check(catalog.RequiresTravelAdmission(518)&&!catalog.RequiresTravelAdmission(1)&&!legacy.RequiresTravelAdmission(518),"explicit source-contract scope only");
Check(catalog.WithPlayableRestriction(new HashSet<uint>{1,518}).RequiresTravelAdmission(518),"restriction retains travel gate");
NewConfiguredPortal Portal(uint from,uint to){var a=catalog.Entry(from);var b=catalog.Entry(to);return new($"NEW-fixture:{from}:{to}",from,123,0,"fixture",a.X,a.Z,to,0,b.X,b.Z,"NEW-test-source-travel");}
var incoming=Portal(1,518);var outgoing=Portal(518,67);var ordinary=Portal(1,67);var travel=new NewConfiguredWorldTravel(catalog,[incoming,outgoing,ordinary]);
Check(travel.Portals.Count(p=>p.Portal.Key.StartsWith("NEW-guide:"))==2,"only1-to67 and67-to1 synthetic guides");
Check(travel.Portals.Where(p=>p.Portal.Key.StartsWith("NEW-guide:")).All(p=>p.Portal.SourceClientMapId!=518&&p.Portal.TargetClientMapId!=518),"no synthetic prison ingress or release");
foreach(var p in new[]{incoming,outgoing})
{
 var status=travel.Portals.Single(s=>s.Portal==p);Check(!status.Available&&status.Code==NewConfiguredMapSourceContracts.TravelAdmissionPending,"explicit portal fails closed");var position=catalog.Entry(p.SourceClientMapId);bool rejected=false;try{travel.Prepare(position,p.Key,position.MapEpoch,position.Revision);}catch(InvalidOperationException e){rejected=e.Message=="configured_world_travel_portal_unavailable";}Check(rejected,"prepare cannot bypass gate");
}
var current=catalog.Entry(1);var proposal=travel.Prepare(current,ordinary.Key,current.MapEpoch,current.Revision);Check(proposal.After.ClientMapId==67,"ordinary explicit travel still works");travel.ValidateCommit(current,proposal);checks++;
using var evidence=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"docs/map518-original-entry-20261108/entry-candidate.json")));Check(!evidence.RootElement.GetProperty("mapInfo").GetProperty("flags").GetProperty("isFastTeleport").GetBoolean(),"source does not grant fast teleport");
Check(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")).SequenceEqual(production)&&original.Maps.Single(m=>m.ClientMapId==518).Availability!=NewConfiguredWorldContract.NavigationReady,"production518 unchanged and disabled");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SOURCE518_TRAVEL_REMAINS_UNAUTHORIZED",checks,productionMap518Opened=false,isolatedNavigationCandidateOnly=true}));
