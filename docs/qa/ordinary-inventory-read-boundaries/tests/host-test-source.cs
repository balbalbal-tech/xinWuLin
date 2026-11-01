using System.Text.Json;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
// TEST ONLY: authentic existing named root, full factory identity and catalogs.
// Production CLI and Host DLL bytes are unchanged. This is not lobby coverage.
if(args.Length!=5)throw new ArgumentException("repo copied-legitimate-save port result-json case");
var repo=Path.GetFullPath(args[0]);var root=Path.GetFullPath(args[1]);var port=int.Parse(args[2]);var ready=Path.GetFullPath(args[3]);
if(!File.Exists(Path.Combine(root,NewOrdinaryCharacterDirectoryBootstrap.Marker)))throw new InvalidDataException("existing_bytecopied_directory_required");
var config=Path.Combine(repo,"config/new-configured-world");var assets=Path.Combine(repo,"client");
var navigation=NewConfiguredWorldNavigationUseParser.Parse("NEW-map168-map170-point-agent-isolated-test-v1");
if(NewConfiguredWorldAssets.RequiredPresentation(assets) is string missing)throw new InvalidDataException(missing);
var all=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(assets,"assets/maps"),navigation,semanticIdentity:true);
var available=all.PlayableMaps.Where(m=>(m.ExperimentalNavigation is null?NewConfiguredWorldAssets.Missing(m,assets):NewConfiguredWorldRoadCandidateAssets.Missing(m,all.UnityRevision,assets)) is null).Select(m=>m.ClientMapId).ToHashSet();
var catalog=all.WithPlayableRestriction(available);
if(catalog.PlayableMaps.Count!=31)throw new InvalidDataException("complete_31_map_assets_required");
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),semanticIdentity:true);
var npc=NewConfiguredNpcSourceCatalog.Load(Path.Combine(config,"npc-readonly-source.v1.json.gz"));
foreach(var entity in population.AllEntities.Where(e=>e.IsNpc))npc.RequireEntity(entity);
var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
var travel=new NewConfiguredWorldTravel(catalog,portals,includeNewWorldGuides:true);
var startup=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npc.IdentitySha256,startup,NewConfiguredOrdinaryProximityPolicy.Pilot);
using var bootstrap=NewOrdinaryCharacterDirectoryBootstrap.OpenOrCreate(root,factory);
var directory=bootstrap.Directory;var owner=directory.Authenticate(File.ReadAllText(Path.Combine(root,NewOrdinaryCharacterDirectoryLaunch.TokenFile)).Trim());
var list=directory.List(owner);var row=list.Rows.Single();
var selected=directory.Select(owner,list.Revision,row.SlotId);
using var game=directory.OpenGameplay(owner,selected);
var save=game.WorldSave;
var tokenPath=Path.Combine(root,"directory/characters",row.SlotId,NewConfiguredManualLevelWorldSave.TokenFile);
if(!File.Exists(tokenPath))throw new InvalidDataException("actual_root_credential_required");

if(args[4]!="watermark")throw new ArgumentException("only watermark case supported");
var checks=new List<string>();var codes=new List<string>();string? failure=null;int readsSent=0;string? beforeRoot=null;string? finalRoot=null;
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(45));
var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,stop.Token,npc,false,true,ordinaryWarningEnabled:false);
using var client=new TcpClient();
void Require(bool ok,string label){if(!ok)throw new Exception(label);checks.Add(label);}
try
{
 await client.ConnectAsync("127.0.0.1",port,stop.Token);client.NoDelay=true;var stream=client.GetStream();
 T Decode<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null packet");
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","test",catalog.IdentitySha256,File.ReadAllText(tokenPath).Trim(),npc.IdentitySha256,((INewConfiguredQuestPersistence)save).Policy.Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=save.DefaultGenericIdentity,InventoryReadMode=NewConfiguredInventoryRead.Mode};
 await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,join,stop.Token);
 while(true){var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("EOF during Join");
  if(packet.Opcode==NewConfiguredWorldContract.JoinResult){var accepted=Decode<NewConfiguredWorldJoinResult>(packet);Require(accepted.Accepted&&accepted.InventoryReadMode==NewConfiguredInventoryRead.Mode,"real Join and inventory capability accepted");}
  if(packet.Opcode==NewConfiguredWorldContract.Roster){var page=Decode<NewConfiguredWorldRosterPage>(packet);await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page),stop.Token);}
  if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State){Require(Decode<NewOrdinaryPlayerLifeMessage>(packet).State.Hp==100,"actual HP100 owner admitted");break;}
 }
 var before=save.Aggregate.Read();beforeRoot=before.AggregateSha256;var position=save.Position;
 Require(before.Inventory.Count==0,"lawful source inventory is empty; no synthesized rows");
 var actual=new NewInventoryReadRequestOwner(before.CharacterId,save.ConnectionGeneration,position.ClientMapId,position.MapEpoch,position.Revision);
 async Task<NewInventoryReadReply> Read(NewInventoryReadRequest req)
 {
  readsSent++;await FrameCodec.WriteAsync(stream,NewConfiguredInventoryRead.Request,NewConfiguredInventoryRead.EncodeRequest(req),stop.Token);
  while(true){var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("EOF waiting inventory reply");if(packet.Opcode!=NewConfiguredInventoryRead.Reply)continue;
   var reply=NewConfiguredInventoryRead.DecodeReply(packet.Payload);Require(reply.RequestId==req.RequestId&&reply.RequestOwner==req.Owner,"exact request id and owner echo");codes.Add(reply.Code);Require(save.Aggregate.Read().AggregateSha256==beforeRoot,"inventory read or rejection preserves exact root");return reply;}
 }
 NewInventoryReadRequest Request(long id,NewInventoryReadRequestOwner? owner=null)=>new(1,NewConfiguredInventoryRead.Mode,id,owner??actual);
 void Success(NewInventoryReadReply r){Require(r.Status=="Page"&&r.Code=="ok"&&r.Scope!.AggregateSha256==beforeRoot,"authentic lower sequence read succeeds on same root");var snapshot=NewConfiguredInventoryRead.Complete(new[]{r});Require(snapshot.Entries.IsEmpty&&snapshot.Scope.InventorySha256==NewConfiguredInventoryRead.InventorySha256(System.Collections.Immutable.ImmutableArray<NewInventoryReadRow>.Empty),"server empty snapshot hash matches exact empty inventory");}
 Success(await Read(Request(100)));
 foreach(var wrong in new[]{actual with{CharacterId="invalid-test-owner"},actual with{ConnectionGeneration=actual.ConnectionGeneration+1},actual with{MapId=actual.MapId==25?3u:25u},actual with{MapEpoch=actual.MapEpoch+1},actual with{WorldRevision=actual.WorldRevision+1}})
 {var reject=await Read(Request(1_000_000,wrong));Require(reject.Status=="Rejected"&&reject.Code=="request_scope","wrong-scope high id rejected before watermark");}
 Success(await Read(Request(101)));
 var replay=await Read(Request(101));Require(replay.Status=="Rejected"&&replay.Code=="stale_request","same valid request replay rejected without root write");
 Success(await Read(Request(102)));
 var after=save.Aggregate.Read();finalRoot=after.AggregateSha256;
 Require(finalRoot==beforeRoot&&after.LevelProgress==before.LevelProgress&&after.TotalExperience==before.TotalExperience&&after.PlayerLife==before.PlayerLife,"all requested reads preserve level XP HP and aggregate");
}
catch(Exception e){failure=e.GetType().Name+": "+e.Message;}
finally{client.Close();stop.Cancel();await host;}
var result=new{passed=failure is null,testCase="watermark",readsSent,rootUnchanged=beforeRoot is not null&&beforeRoot==finalRoot,checks,codes,error=failure,classification="actual Host readonly inventory watermark on lawful empty saved branch; no nonempty fixture, grant, UI or network interception"};
File.WriteAllText(ready,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));return failure is null?0:1;
