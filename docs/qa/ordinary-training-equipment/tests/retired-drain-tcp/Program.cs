using System.Text.Json;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
// Actual production fresh directory creation API + authenticated TCP gameplay.
// This is not actual Main/lobby UI coverage; no saved inventory or position injection.
if(args.Length!=5)throw new ArgumentException("repo fresh-training-directory port result-json case");
var repo=Path.GetFullPath(args[0]);var root=Path.GetFullPath(args[1]);var port=int.Parse(args[2]);var ready=Path.GetFullPath(args[3]);
if(Directory.Exists(root))throw new InvalidDataException("new_empty_training_directory_required");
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
var list=directory.List(owner);if(list.Rows.Length!=0)throw new Exception("fresh directory");
var create=directory.PrepareCreate(owner,list.Revision,Guid.NewGuid(),"装备测试",1);directory.ConfirmCreate(owner,create);list=directory.List(owner);var row=list.Rows.Single();
var selected=directory.Select(owner,list.Revision,row.SlotId);
using var game=directory.OpenGameplay(owner,selected);
var save=game.WorldSave;
var tokenPath=Path.Combine(root,"directory/characters",row.SlotId,NewConfiguredManualLevelWorldSave.TokenFile);
if(!File.Exists(tokenPath))throw new InvalidDataException("actual_root_credential_required");

string testCase=args[4];if(!new[]{"read64","read65","wrong-owner","prepare","confirm","cancel"}.Contains(testCase))throw new Exception("case");
var checks=new List<string>();string? failure=null;int sent=0,queuedReplies=0;bool disconnected=false,entered=false;long initialStore=0;
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(40));
var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,stop.Token,npc,false,true,ordinaryWarningEnabled:false);
using var client=new TcpClient();Stream? stream=null;NewConfiguredWorldPosition position=save.Position;NewOrdinaryPlayerLifeState? life=null;
T Decode<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null packet");
Task Send<T>(ushort code,T value)=>FrameCodec.WriteJsonAsync(stream!,code,value,stop.Token);
void Check(bool value,string name){if(!value)throw new Exception(name);checks.Add(name);}
try
{
 await client.ConnectAsync("127.0.0.1",port,stop.Token);stream=client.GetStream();
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","test",catalog.IdentitySha256,File.ReadAllText(tokenPath).Trim(),npc.IdentitySha256,((INewConfiguredQuestPersistence)save).Policy.Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=save.DefaultGenericIdentity,TrainingEquipmentMode=NewTrainingEquipmentProtocol.Mode};
 await Send(NewConfiguredWorldContract.JoinRequest,join);
 while(life is null)
 {
  var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("initial EOF");
  if(packet.Opcode==NewConfiguredWorldContract.JoinResult){var j=Decode<NewConfiguredWorldJoinResult>(packet);Check(j.Accepted&&j.TrainingEquipmentMode==NewTrainingEquipmentProtocol.Mode,"real new-profile Join");position=j.Position!;}
  if(packet.Opcode==NewConfiguredWorldContract.State)position=Decode<NewConfiguredWorldState>(packet).Position;
  if(packet.Opcode==NewConfiguredWorldContract.Roster){var page=Decode<NewConfiguredWorldRosterPage>(packet);await Send(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page));}
  if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State)life=Decode<NewOrdinaryPlayerLifeMessage>(packet).State;
 }
 var before=save.Aggregate.Read();initialStore=before.StoreRevision;
 var oldOwner=new NewTrainingEquipmentOwner(life.Scope.CharacterId,life.Scope.ConnectionGeneration,position.ClientMapId,position.MapEpoch,position.Revision,life.LifeSequence);
 var old=new NewTrainingEquipmentRequest(1,NewTrainingEquipmentProtocol.Mode,1000,oldOwner,NewTrainingEquipmentOperation.Read,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0);
 var queued=testCase switch{
  "wrong-owner"=>old with{Owner=old.Owner with{Connection=oldOwner.Connection+1}},
  "prepare"=>old with{Operation=NewTrainingEquipmentOperation.Prepare,Action=NewTrainingEquipmentAction.Claim,ExpectedStoreRevision=before.StoreRevision,ExpectedAggregateSha=before.AggregateSha256,NpcEntity=NewTrainingEquipmentProtocol.TrainingNpcEntity},
  "confirm"=>old with{Operation=NewTrainingEquipmentOperation.Confirm,Action=NewTrainingEquipmentAction.Claim,ExpectedStoreRevision=before.StoreRevision,ExpectedAggregateSha=before.AggregateSha256,NpcEntity=NewTrainingEquipmentProtocol.TrainingNpcEntity,Ticket=Guid.NewGuid()},
  "cancel"=>old with{Operation=NewTrainingEquipmentOperation.Cancel},_=>old};
 async Task Queue(int count){for(int i=0;i<count;i++){await FrameCodec.WriteAsync(stream,NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(queued with{RequestId=1000+sent}),stop.Token);sent++;}}
 // The real current guide validates contact. Travel is submitted once, never retried.
 _=travel.Prepare(position,"NEW-guide:25:1",position.MapEpoch,position.Revision);
 await Send(NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(position.MapEpoch,position.Revision,"NEW-guide:25:1"));await Queue(testCase is "read64" or "read65"?32:1);
 while(true)
 {
  Packet? packet;
  try{packet=await FrameCodec.ReadAsync(stream,stop.Token);}catch(IOException){disconnected=true;break;}
  if(packet is null){disconnected=true;break;}
  if(packet.Opcode==NewTrainingEquipmentProtocol.Reply){queuedReplies++;throw new Exception("retired request was executed/replied");}
  if(packet.Opcode==NewConfiguredWorldContract.State)position=Decode<NewConfiguredWorldState>(packet).Position;
  if(packet.Opcode==NewConfiguredWorldContract.Roster)
  {
   var page=Decode<NewConfiguredWorldRosterPage>(packet);
   if(page.MapEpoch==oldOwner.Epoch+1&&page.Page==1&&(testCase is "read64" or "read65"))await Queue(testCase=="read64"?32:33);
   await Send(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page));
  }
  if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State)
  {
   var current=Decode<NewOrdinaryPlayerLifeMessage>(packet).State;if(current.Scope.MapId!=1)continue;life=current;entered=true;break;
  }
 }
 if(testCase=="read64")
 {
  Check(entered&&!disconnected&&sent==64,"64 retired Read across pages admitted");
  var barrier=old with{RequestId=2000,Owner=new(life!.Scope.CharacterId,life.Scope.ConnectionGeneration,1,life.Scope.MapEpoch,life.WorldRevision,life.LifeSequence)};
  await FrameCodec.WriteAsync(stream,NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(barrier),stop.Token);
  while(true){var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("barrier EOF");if(packet.Opcode!=NewTrainingEquipmentProtocol.Reply)continue;var r=NewTrainingEquipmentProtocol.DecodeReply(packet.Payload);Check(r.RequestId==2000&&r.Accepted&&r.Code=="state","current owner Read barrier succeeds with zero retired replies");break;}
 }
 else Check(disconnected&&!entered,"65/wrong owner/write is rejected during roster");
}
catch(IOException)when(testCase!="read64"&&save.Aggregate.Read().Position.MapId==1){disconnected=true;checks.Add("actual socket closed after committed Travel for invalid retired traffic");}
catch(Exception e){failure=e.GetType().Name+": "+e.Message;}
finally{client.Close();stop.Cancel();try{await host;}catch(OperationCanceledException){}}
try{var after=save.Aggregate.Read();Check(after.Position.MapId==1&&after.StoreRevision>initialStore,"one legal Travel was persisted before drain outcome");Check(after.Equipment is{Revision:0,ClaimReceipt:null,WeaponItemKey:null}&&after.Equipment.Operations.IsEmpty&&after.Inventory.Count==0&&after.TotalExperience==0&&after.PlayerLife!.Hp==100,"no equipment mutation or extra grant from retired traffic");}catch(Exception e){failure??=e.GetType().Name+": "+e.Message;}
var result=new{passed=failure is null,testCase,sent,queuedReplies,entered,disconnected,checks,error=failure,classification="actual fresh Host TCP and legal guide Travel; queued retired Read/write boundary, not Main UI"};File.WriteAllText(ready,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));return failure is null?0:1;
