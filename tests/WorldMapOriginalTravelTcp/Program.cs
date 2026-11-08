extern alias realhost;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Host=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldHost;
using Catalog=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldCatalog;
using Population=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredPopulationCatalog;
using Travel=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldTravel;
using Save=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldSave;
if(args.Length is not (4 or 5)||(args.Length==5&&args[4]!="--reconnect"))throw new ArgumentException("expected root assets fresh-stage report [--reconnect]");
bool reconnect=args.Length==5;int connections=0;
var root=args[0];var assets=args[1];var stage=args[2];if(Directory.Exists(stage))throw new Exception("fresh fixture stage required");int checks=0,states=0,pages=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
string module=typeof(Host).Assembly.Location;using var pe=new PEReader(File.OpenRead(module));var md=pe.GetMetadataReader();using var symbols=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(module,"pdb")));var reader=symbols.GetMetadataReader();
Check(typeof(Host).Assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"loaded actual Host PE");var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"actual Host PE/PDB pair");
Check(typeof(Catalog).Assembly==typeof(Host).Assembly&&typeof(Save).Assembly==typeof(Host).Assembly&&typeof(Travel).Assembly==typeof(Host).Assembly&&typeof(Population).Assembly==typeof(Host).Assembly,"actual source closure types, no old Host substitution");
var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/WorldMapOriginalTravelTcp/obj/source-pins.json")));var paths=pins.RootElement.EnumerateArray().Select(x=>x.GetProperty("path").GetString()!).ToArray();Check(paths.Length==116,"known source closure membership");
foreach(var path in paths){var hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,path)))).ToLowerInvariant();Check(docs.Count(d=>d.Path.EndsWith("/"+path)&&d.Hash==hash)==1,"current compiled Host source "+path);}
Directory.CreateDirectory(stage);
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;var scope=config with{Maps=config.Maps.Where(m=>m.ClientMapId is 8 or 25).ToArray()};
var catalog=Catalog.Compile(JsonSerializer.SerializeToUtf8Bytes(scope,NewConfiguredWorldContract.Json),m=>File.ReadAllBytes(Path.Combine(assets,"client/assets/maps",m.ResourceName,"navigation.json.gz")),semanticIdentity:true);var population=Population.Load(Path.Combine(assets,"config/new-configured-world/population.packed.v1.json"),semanticIdentity:true);
var original=population.AllEntities.Where(e=>e.IsPortal&&(e.ClientMapId is 8 or 25)&&(e.DestinationMapId is 8 or 25)).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1)).ToArray();var travel=new Travel(catalog,original,false);Check(original.Length==2&&travel.Portals.All(s=>s.Available),"real retained pair, no guide substitution");
NewConfiguredWorldPosition? final=null;var legs=new List<object>();long rosterEpoch=0;var rosterPortals=new Dictionary<string,NewConfiguredPortalStatus>();
using(var save=new Save(Path.Combine(stage,"save"),catalog,8))using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(45))){
 var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();Task host=Host.RunAsync(port,catalog,population,travel,save,timeout.Token);
 try{
  for(int connection=0;connection<(reconnect?2:1);connection++){
  rosterEpoch=0;rosterPortals.Clear();
  using var socket=new TcpClient();await socket.ConnectAsync(IPAddress.Loopback,port,timeout.Token);var stream=socket.GetStream();
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",catalog.IdentitySha256,save.AccessToken),timeout.Token);
  var packet=await FrameCodec.ReadAsync(stream,timeout.Token)??throw new Exception("join EOF");Check(packet.Opcode==NewConfiguredWorldContract.JoinResult,"actual JoinResult");var joined=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload,NewConfiguredWorldContract.Json)!;Check(joined.Accepted&&joined.Position?.ClientMapId==8,"authenticated actual Host entry");
  async Task<Packet> Read(){var p=await FrameCodec.ReadAsync(stream,timeout.Token)??throw new Exception("unexpected EOF");if(p.Opcode==NewConfiguredWorldContract.Roster){var page=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(p.Payload,NewConfiguredWorldContract.Json)!;pages++;if(page.Page==0){rosterPortals.Clear();Check(page.PlayableMapIds.SequenceEqual(new uint[]{8,25}),"actual roster scope excludes518");}foreach(var item in page.Portals)rosterPortals[item.Portal.Key]=item;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page),timeout.Token);if(page.Page==page.Pages-1)rosterEpoch=page.MapEpoch;}return p;}
  async Task<NewConfiguredWorldPosition> State(Func<NewConfiguredWorldPosition,bool> accept){while(true){var p=await Read();if(p.Opcode==NewConfiguredWorldContract.Rejected)throw new Exception("unexpected rejection "+JsonSerializer.Deserialize<NewConfiguredWorldRejected>(p.Payload,NewConfiguredWorldContract.Json)!.Code);if(p.Opcode!=NewConfiguredWorldContract.State)continue;states++;var pos=JsonSerializer.Deserialize<NewConfiguredWorldState>(p.Payload,NewConfiguredWorldContract.Json)!.Position;Check(catalog.Contains(pos.ClientMapId,pos.X,pos.Z),"wire pose on actual navigation");if(rosterEpoch==pos.MapEpoch&&accept(pos))return pos;}}
  async Task Reject(string code){while(true){var p=await Read();if(p.Opcode!=NewConfiguredWorldContract.Rejected)continue;var r=JsonSerializer.Deserialize<NewConfiguredWorldRejected>(p.Payload,NewConfiguredWorldContract.Json)!;Check(r.Code==code,"actual rejection "+code);return;}}
  var current=await State(p=>p==joined.Position);connections++;
  if(final is not null){
   Check(current.ClientMapId==final.ClientMapId&&current.X==final.X&&current.Z==final.Z,"reconnect retains exact committed arrival");
   Check(current.MapEpoch==final.MapEpoch+1&&current.Revision==final.Revision+1,"new connection retires old epoch and revision");
   Check(save.Position==current,"reconnect entry is persisted before roster completion");
   byte[] before=File.ReadAllBytes(Path.Combine(stage,"save",Save.StateFile));
   var stalePortal=original.Single(p=>p.SourceClientMapId==final.ClientMapId);
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(final.MapEpoch,final.Revision,stalePortal.Key),timeout.Token);
   await Reject("configured_world_travel_stale_scope");
   Check(File.ReadAllBytes(Path.Combine(stage,"save",Save.StateFile)).SequenceEqual(before),"old connection portal choice cannot change committed reconnect entry");
  }
  var first=original.Single(p=>p.SourceClientMapId==8);await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(current.MapEpoch,current.Revision,first.Key),timeout.Token);await Reject("configured_world_travel_portal_contact_required");
  foreach(uint source in new uint[]{8,25}){
   var portal=original.Single(p=>p.SourceClientMapId==source);Check(rosterPortals.TryGetValue(portal.Key,out var live)&&live.Available&&live.Portal==portal,"exact original portal advertised by actual Host");var start=current;int startStates=states;var timer=Stopwatch.StartNew();
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(current.MapEpoch,current.Revision,portal.X,portal.Z),timeout.Token);
   current=await State(p=>p.ClientMapId==source&&p.Revision>start.Revision&&Math.Abs(p.X-portal.X)<.001&&Math.Abs(p.Z-portal.Z)<.001);timer.Stop();
   double straight=Math.Sqrt(Math.Pow(start.X-portal.X,2)+Math.Pow(start.Z-portal.Z,2));Check(timer.Elapsed.TotalSeconds>=straight/NewConfiguredWorldContract.Speed-.5,"real movement timing, not direct preposition");Check(states>startStates+1,"intermediate authoritative motion frames");
   var old=current;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(old.MapEpoch,old.Revision,portal.Key),timeout.Token);
   current=await State(p=>p.ClientMapId==portal.TargetClientMapId&&p.MapEpoch==old.MapEpoch+1);Check(current.Revision==old.Revision+1&&current.X==portal.TargetX&&current.Z==portal.TargetZ,"exact source arrival and authority increment");Check(save.Position==current,"Host committed WorldSave before completed entry");
   byte[] committed=File.ReadAllBytes(Path.Combine(stage,"save",Save.StateFile));await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(old.MapEpoch,old.Revision,portal.Key),timeout.Token);await Reject("configured_world_travel_stale_scope");Check(File.ReadAllBytes(Path.Combine(stage,"save",Save.StateFile)).SequenceEqual(committed),"replay cannot mutate persisted arrival");
   legs.Add(new{connection,portal.Key,portal.SourceClientMapId,portal.TargetClientMapId,movementSeconds=timer.Elapsed.TotalSeconds,sourceRevision=old.Revision,arrival=current});
  }
  final=current;
  }
 }finally{timeout.Cancel();await host;}
}
using(var cold=new Save(Path.Combine(stage,"save"),catalog,8)){Check(cold.Position==final,"cold reopen retains TCP roundtrip arrival");}
Check(connections==(reconnect?2:1)&&legs.Count==connections*2,"all requested connections and roundtrips completed");
Check(config.Maps.Single(m=>m.ClientMapId==518).Availability!=NewConfiguredWorldContract.NavigationReady,"518 remains disabled");
File.WriteAllText(args[3],JsonSerializer.Serialize(new{checks,connections,reconnect,verifiedCurrentHostSources=116,hostModuleSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(module))).ToLowerInvariant(),hostModuleMvid=typeof(Host).Assembly.ManifestModule.ModuleVersionId,states,rosterPages=pages,legs,actualHostTcp=true,actualHostMovement=true,actualWorldSave=true,coldReopen=true,credentialsLogged=false,map518Opened=false,clientEngineInvoked=false},new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine($"PASS {checks} checks, actual Host TCP roundtrip, {states} states, {pages} roster pages; credentials not logged");
