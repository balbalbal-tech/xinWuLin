using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
var root=args[0];var assets=args[1];var stage=args[2];if(Directory.Exists(stage))throw new Exception("fresh fixture stage required");Directory.CreateDirectory(stage);int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
void Reject(Action action,string code){bool rejected=false;try{action();}catch(InvalidOperationException e){rejected=e.Message=="configured_world_travel_"+code;}Check(rejected,code);}
var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;
var scope=original with{Maps=original.Maps.Where(m=>m.ClientMapId is 8 or 25).ToArray()};
var catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(scope,NewConfiguredWorldContract.Json),m=>File.ReadAllBytes(Path.Combine(assets,"client/assets/maps",m.ResourceName,"navigation.json.gz")),semanticIdentity:true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(assets,"config/new-configured-world/population.packed.v1.json"),semanticIdentity:true);
var portals=population.AllEntities.Where(e=>e.IsPortal&&(e.ClientMapId is 8 or 25)&&(e.DestinationMapId is 8 or 25)).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1)).ToArray();
var travel=new NewConfiguredWorldTravel(catalog,portals,false);Check(travel.Portals.Count==2&&travel.Portals.All(p=>p.Available),"two retained validated links");var reports=new List<object>();
foreach(var p in portals){string dir=Path.Combine(stage,"portal-"+p.SpawnId),statePath=Path.Combine(dir,NewConfiguredWorldSave.StateFile);
 using(var fresh=new NewConfiguredWorldSave(dir,catalog,p.SourceClientMapId)){Check(fresh.Position==catalog.Entry(p.SourceClientMapId),"formal fresh save at real configured entry");}
 // Synthetic nonempty inventory is seeded only into this newly created test root.
 // No item grant API or live player inventory is claimed.
 var seed=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(File.ReadAllBytes(statePath),NewConfiguredWorldContract.Json)!;
 var inventory=new Dictionary<string,int>{{"fixture-retained-object",3},{"fixture-second-object",7}};
 File.WriteAllBytes(statePath,JsonSerializer.SerializeToUtf8Bytes(seed with{Inventory=inventory},NewConfiguredWorldContract.Json));
 NewConfiguredWorldTravelProposal proposal;int pathSteps=0;NewConfiguredWorldPosition before;
 using(var save=new NewConfiguredWorldSave(dir,catalog,p.SourceClientMapId)){
  var initial=save.Position;Reject(()=>travel.Prepare(initial,p.Key,initial.MapEpoch,initial.Revision),"portal_contact_required");
  var path=catalog.FindAuthoritativePath(p.SourceClientMapId,initial.X,initial.Z,p.X,p.Z);Check(path is{Count:>0},"real navigation path to original entry");
  foreach(var point in path!){var current=save.Position;Check(catalog.ContainsSegment(current.ClientMapId,current.X,current.Z,point.X,point.Z),"every fixture positioning segment is on actual navigation");save.Commit(current with{Revision=checked(current.Revision+1),X=point.X,Z=point.Z});pathSteps++;}
  before=save.Position;proposal=travel.Prepare(before,p.Key,before.MapEpoch,before.Revision);travel.ValidateCommit(before,proposal);save.Commit(proposal.After);Check(save.Position==proposal.After&&!save.IsFaulted,"actual atomic save commits travel destination");
 }
 byte[] committed=File.ReadAllBytes(statePath);var saved=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(committed,NewConfiguredWorldContract.Json)!;
 Check(saved.Inventory.Count==2&&inventory.All(pair=>saved.Inventory.GetValueOrDefault(pair.Key)==pair.Value),"whole nonempty inventory retained");Check(saved.Name==seed.Name&&saved.CatalogSha256==seed.CatalogSha256,"name and catalog identity retained");
 using(var cold=new NewConfiguredWorldSave(dir,catalog,p.SourceClientMapId)){
  Check(cold.Position==proposal.After,"cold reopen retains exact destination and epochs");Reject(()=>travel.ValidateCommit(cold.Position,proposal),"commit_stale");
  bool oldRejected=false;try{cold.Commit(before);}catch(InvalidDataException e){oldRejected=e.Message=="configured_world_save_scope_or_navigation";}Check(oldRejected,"store rejects pre-travel scope rollback");Check(File.ReadAllBytes(statePath).SequenceEqual(committed),"rejections leave state bytes unchanged");
 }
 Check(!Directory.EnumerateFiles(dir).Any(f=>Path.GetFileName(f).Contains(".tmp-")),"no abandoned atomic-write temporary files");
 reports.Add(new{p.Key,p.SourceClientMapId,p.TargetClientMapId,p.SpawnId,p.TeleportPointId,pathSteps,before,after=proposal.After,stateSha256=Convert.ToHexString(SHA256.HashData(committed)).ToLowerInvariant(),inventoryRetained=true});
}
Check(original.Maps.Single(m=>m.ClientMapId==518).Availability!=NewConfiguredWorldContract.NavigationReady,"518 stays disabled");
var result=new{checks,portals=reports,actualWorldSave=true,coldReopen=true,networkInvoked=false,playerSaveRead=false,fixtureInventoryOnly=true,hostMovementTimingTested=false,credentialsLogged=false,map518Opened=false};File.WriteAllText(args[3],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine($"PASS {checks} checks; real Save.Commit and cold reopen for {reports.Count} retained portals; no credentials logged");
