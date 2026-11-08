using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.UI;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
var root=args[0];var assets=args[1];var populationPath=Path.Combine(assets,"config/new-configured-world/population.packed.v1.json");int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
void Reject(Action action,string code){bool rejected=false;try{action();}catch(InvalidOperationException e){rejected=e.Message=="configured_world_travel_"+code;}Check(rejected,code);}
byte[] raw=File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json"));var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(raw,NewConfiguredWorldContract.Json)!;
var scope=config with{Maps=config.Maps.Where(m=>m.ClientMapId is 8 or 25).ToArray()};var navHashes=new Dictionary<string,string>();
byte[] Navigation(NewConfiguredMap map){var p=Path.Combine(assets,"client/assets/maps",map.ResourceName,"navigation.json.gz");var bytes=File.ReadAllBytes(p);navHashes[map.ResourceName]=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();return bytes;}
var catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(scope,NewConfiguredWorldContract.Json),Navigation,semanticIdentity:true);Check(catalog.PlayableMaps.Count==2,"both existing maps have real navigation");
var population=NewConfiguredPopulationCatalog.Load(populationPath,semanticIdentity:true);
var entries=population.AllEntities.Where(e=>e.IsPortal&&(e.ClientMapId is 8 or 25)&&(e.DestinationMapId is 8 or 25)).ToArray();Check(entries.Length>0,"retained original pair exists, no invented entry");
// Same retained-row projection as the formal Host startup. No synthetic guides.
var original=entries.Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1)).ToArray();
var travel=new NewConfiguredWorldTravel(catalog,original,includeNewWorldGuides:false);Check(travel.Portals.Count==entries.Length,"no guide substitutes");
var ui=new WorldMapCatalog(catalog.IdentitySha256,scope.Maps.Select(m=>new WorldMapCatalogMap(m.ClientMapId,m.DisplayName)),travel.Portals.Select(s=>new WorldMapCatalogPortal(s.Portal.Key,s.Portal.SourceClientMapId,s.Portal.SpawnId,s.Portal.Name,s.Portal.X,s.Portal.Z,s.Portal.TargetClientMapId,s.Portal.Rule,s.Available,s.Code)),Array.Empty<WorldMapCatalogNpc>());
var evidence=new List<object>();int available=0;
foreach(var status in travel.Portals){var p=status.Portal;var state=new WorldMapWindowState();state.SetCatalog(ui);state.SetLocation(p.SourceClientMapId,p.X,p.Z,7);Check(state.Open(),"actual client state opens source map");
 var request=state.RequestPortal(p.Key,p.SourceClientMapId,p.SpawnId,state.ViewGeneration);
 if(!status.Available){Check(request is null,"unavailable source row cannot issue selection");evidence.Add(new{p.Key,status.Available,status.Code});continue;}
 available++;Check(state.RequestPortal(p.Key,p.SourceClientMapId,p.SpawnId+1,state.ViewGeneration) is null,"wrong spawn cannot reuse key");Check(request==new WorldMapPortalSelection(p.Key,p.SourceClientMapId,p.SpawnId,7),"exact current client identity");
 var current=new NewConfiguredWorldPosition(p.SourceClientMapId,NewConfiguredWorldContract.RuntimeMapId(p.SourceClientMapId),7,19,p.X,p.Z);
 var distant=catalog.Entry(p.SourceClientMapId,7,19);double dx=distant.X-p.X,dz=distant.Z-p.Z;Check(dx*dx+dz*dz>NewConfiguredWorldContract.PortalContactRadius*NewConfiguredWorldContract.PortalContactRadius,"real map entry is outside this portal contact radius");Reject(()=>travel.Prepare(distant,p.Key,7,19),"portal_contact_required");
 var proposal=travel.Prepare(current,request!.Key,request.OwnerEpoch,current.Revision);travel.ValidateCommit(current,proposal);checks++;
 Check(proposal.After.ClientMapId==p.TargetClientMapId&&proposal.After.X==p.TargetX&&proposal.After.Z==p.TargetZ&&proposal.After.MapEpoch==8&&proposal.After.Revision==20,"exact source destination and revision");
 Check(catalog.Contains(proposal.After.ClientMapId,proposal.After.X,proposal.After.Z),"arrival lies on actual target navigation");
 Reject(()=>travel.Prepare(current,p.Key,6,19),"stale_scope");Reject(()=>travel.Prepare(current,p.Key,7,18),"stale_scope");Reject(()=>travel.ValidateCommit(proposal.After,proposal),"commit_stale");
 var otherTravel=new NewConfiguredWorldTravel(catalog,original,false);Reject(()=>otherTravel.ValidateCommit(current,proposal),"commit_stale");
 var wrong=current with{ClientMapId=p.TargetClientMapId,RuntimeMapId=NewConfiguredWorldContract.RuntimeMapId(p.TargetClientMapId),X=p.TargetX,Z=p.TargetZ};Reject(()=>travel.Prepare(wrong,p.Key,7,19),"source_scope");
 var generation=state.ViewGeneration;state.Close();Check(state.RequestPortal(p.Key,p.SourceClientMapId,p.SpawnId,generation)==null,"closed client selection retired");
 evidence.Add(new{p.Key,p.SpawnId,p.PrototypeId,p.SourceClientMapId,p.X,p.Z,p.TargetClientMapId,p.TeleportPointId,p.TargetX,p.TargetZ,status.Available,status.Code});
}
Check(available>0,"at least one real retained connection validated");Check(config.Maps.Single(m=>m.ClientMapId==518).Availability!=NewConfiguredWorldContract.NavigationReady,"518 still disabled");
var result=new{checks,retainedRows=entries.Length,available,portals=evidence,navigationSha256=navHashes,populationSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(populationPath))).ToLowerInvariant(),actualCurrentClientSelection=true,actualCurrentServerTravel=true,networkOrStoreInvoked=false,originalServerEligibilityClaimed=false,map518Opened=false};
File.WriteAllText(args[2],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine($"PASS {checks} checks, {available}/{entries.Length} retained portals; no network/store invoked");
