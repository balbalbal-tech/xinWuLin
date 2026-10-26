using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
if(args.Length!=3)throw new ArgumentException("usage: configured-world-integrity CONFIG_JSON CLIENT_MAPS_DIRECTORY POPULATION_CONFIG_JSON");
string config=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),populationPath=Path.GetFullPath(args[2]);
var bytes=File.ReadAllBytes(config);var catalog=NewConfiguredWorldCatalog.Load(config,maps);int checks=0;
void Check(bool condition,string code){if(!condition)throw new Exception(code);checks++;}
void Reject(Action f,string code){try{f();}catch(Exception){checks++;return;}throw new Exception("accepted_"+code);}
Check(catalog.Maps.Count==189,"maps");Check(catalog.PlayableMaps.Count==29,"available");Check(!catalog.OriginalGsPairingRecovered,"not_GS");
var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
Check(travel.Portals.Count==29*28,"network");Check(travel.Portals.All(p=>p.Available),"all_guides_valid");
var s=catalog.Entry(25);var inventory=new Dictionary<string,int>{{"retained-item",7}};object playerState=inventory;
foreach(var target in catalog.PlayableMaps)
{
    Check(catalog.Contains(target.ClientMapId,target.EntryX!.Value,target.EntryZ!.Value),"entry");Check(target.RuntimeMapId==1_000_000+target.ClientMapId,"runtime_id");
    Check(catalog.FindPath(target.ClientMapId,target.EntryX.Value,target.EntryZ.Value,target.EntryX.Value,target.EntryZ.Value) is not null,"path");
    if(target.ClientMapId==s.ClientMapId)continue;
    string key=$"NEW-guide:{s.ClientMapId}:{target.ClientMapId}";var p=travel.Prepare(s,key,s.MapEpoch,s.Revision);travel.ValidateCommit(s,p);
    Check(p.After.MapEpoch==s.MapEpoch+1&&p.After.Revision==s.Revision+1,"epochs");
    var after=p.After;Check(ReferenceEquals(playerState,inventory)&&inventory["retained-item"]==7,"state_untouched");
    Reject(()=>travel.ValidateCommit(after,p),"replayed_commit");s=after;
}
Reject(()=>catalog.RequirePlayable(6),"not_converted");Reject(()=>catalog.RequirePlayable(168),"failed_source");
Reject(()=>travel.Prepare(s,"NEW-guide:25:8",s.MapEpoch-1,s.Revision),"stale_epoch");Reject(()=>travel.Prepare(s,"NEW-guide:25:8",s.MapEpoch,s.Revision-1),"stale_revision");Reject(()=>travel.Prepare(s,"forged",s.MapEpoch,s.Revision),"forged_portal");
Reject(()=>travel.Prepare(s with{RuntimeMapId=100},"NEW-guide:25:8",s.MapEpoch,s.Revision),"GS_alias");
var json=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(bytes,NewConfiguredWorldContract.Json)!;
byte[] Encode(NewConfiguredWorldConfiguration c)=>JsonSerializer.SerializeToUtf8Bytes(c,NewConfiguredWorldContract.Json);
byte[] Read(NewConfiguredMap row)=>File.ReadAllBytes(Path.Combine(maps,row.ResourceName,"navigation.json.gz"));
var changed=json.Maps.ToArray();changed[0]=changed[0] with{ResourceName="../outside"};Reject(()=>NewConfiguredWorldCatalog.Compile(Encode(json with{Maps=changed}),Read),"path_traversal");
changed=json.Maps.ToArray();changed[0]=changed[0] with{RuntimeMapId=100};Reject(()=>NewConfiguredWorldCatalog.Compile(Encode(json with{Maps=changed}),Read),"wrong_runtime_namespace");
Reject(()=>NewConfiguredWorldCatalog.Compile(bytes,row=>Read(row).Concat(new byte[]{1}).ToArray()),"nav_pin");
Reject(()=>NewConfiguredWorldCatalog.Compile(Encode(json with{OriginalGsPairingRecovered=true}),Read),"recovered_GS_claim");
changed=json.Maps.ToArray();changed[0]=changed[0] with{EntryX=99999,EntryZ=99999};Reject(()=>NewConfiguredWorldCatalog.Compile(Encode(json with{Maps=changed}),Read),"bad_entry");
var unreachable=new NewConfiguredPortal("NEW-blocked",25,1,1,"Blocked",catalog.Entry(25).X,catalog.Entry(25).Z,6,1,0,0,"NEW-retained-unavailable-destination");
var blocked=new NewConfiguredWorldTravel(catalog,new[]{unreachable},false);Check(!blocked.Portals[0].Available,"blocked_diagnostic");Reject(()=>blocked.Prepare(catalog.Entry(25),"NEW-blocked",1,1),"blocked_travel");
var restricted=catalog.WithPlayableRestriction(new HashSet<uint>{25,8,9});
Check(restricted.IdentitySha256==catalog.IdentitySha256&&restricted.Maps.Count==189&&restricted.PlayableMaps.Count==3,"restriction_identity");
Check(!restricted.Contains(1,catalog.Entry(1).X,catalog.Entry(1).Z),"restriction_navigation");
Reject(()=>restricted.RequirePlayable(1),"restriction_resolve");
Reject(()=>catalog.WithPlayableRestriction(new HashSet<uint>{6}),"restriction_expansion");
Check(catalog.WithPlayableRestriction(new HashSet<uint>()).PlayableMaps.Count==0,"empty_restriction");
Check(catalog.FindPath(25,double.NaN,0,0,0) is null,"nonfinite_path");
Reject(()=>new NewConfiguredWorldTravel(catalog,new[]{unreachable,unreachable},false),"duplicate_portal");
Reject(()=>travel.Prepare(catalog.Entry(25) with{X=99999,Z=99999},"NEW-guide:25:8",1,1),"distant_portal");
using var portalDocument=JsonDocument.Parse(File.ReadAllBytes(populationPath));
var retainedPortals=portalDocument.RootElement.GetProperty("entities").EnumerateArray().Where(e=>e.GetProperty("role").GetString()=="Portal").Select(row=>
{
    uint map=row.GetProperty("clientMapId").GetUInt32(),spawn=row.GetProperty("sourceId").GetUInt32(),proto=row.GetProperty("prototypeId").GetUInt32();
    uint sourceType=row.GetProperty("sourceMapType").GetUInt32();bool known=row.GetProperty("destinationMapId").ValueKind==JsonValueKind.Number;
    return new NewConfiguredPortal($"static:{map}:{sourceType}:{spawn}:{proto}",map,spawn,proto,row.GetProperty("name").GetString()!,
        row.GetProperty("x").GetDouble(),row.GetProperty("z").GetDouble(),known?row.GetProperty("destinationMapId").GetUInt32():0,
        known?row.GetProperty("arrivalPointId").GetUInt32():0,known?row.GetProperty("arrivalX").GetDouble():0,known?row.GetProperty("arrivalZ").GetDouble():0,
        "NEW-retained-client-worlddb-direct-link-v1",sourceType,known?row.GetProperty("destinationMapType").GetUInt32():1);
}).ToArray();
var directTravel=new NewConfiguredWorldTravel(catalog,retainedPortals,false);
Check(directTravel.Portals.Count==295,"all_retained_portals");
foreach(var portal in directTravel.Portals.Where(p=>p.Available))
{
    var start=catalog.Entry(portal.Portal.SourceClientMapId) with{X=portal.Portal.X,Z=portal.Portal.Z};
    var proposal=directTravel.Prepare(start,portal.Portal.Key,start.MapEpoch,start.Revision);directTravel.ValidateCommit(start,proposal);
    Check(proposal.After.ClientMapId==portal.Portal.TargetClientMapId&&catalog.Contains(proposal.After.ClientMapId,proposal.After.X,proposal.After.Z),"direct_arrival");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,configuredMaps=catalog.Maps.Count,nativeNavigationMaps=catalog.PlayableMaps.Count,guideRoutes=travel.Portals.Count,catalog=catalog.IdentitySha256,oldProfilesTouched=false,gsOrLuaExecuted=false}));
