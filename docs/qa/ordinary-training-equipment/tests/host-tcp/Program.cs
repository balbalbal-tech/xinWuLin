using System.Text.Json;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
// Actual production fresh directory creation API + authenticated TCP gameplay.
// This is not actual Main/lobby UI coverage; no saved inventory or position injection.
if(args.Length!=4)throw new ArgumentException("repo fresh-training-directory port result-json");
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

var poseObservations=new List<object>();var checks=new List<string>();var codes=new List<string>();string? failure=null;int equipmentCommits=0,poseSyncs=0;
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(80));
var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,stop.Token,npc,false,true,ordinaryWarningEnabled:false);
TcpClient? client=null;Stream? stream=null;NewConfiguredWorldPosition position=save.Position;NewOrdinaryPlayerLifeState? life=null;long sequence=1;
T Decode<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null packet");
Task Send<T>(ushort code,T value)=>FrameCodec.WriteJsonAsync(stream!,code,value,stop.Token);
void Require(bool good,string check){if(!good)throw new Exception(check);checks.Add(check);}
async Task<Packet> Next()
{
 var p=await FrameCodec.ReadAsync(stream!,stop.Token)??throw new Exception("unexpected EOF");
 if(p.Opcode==NewConfiguredWorldContract.JoinResult){var j=Decode<NewConfiguredWorldJoinResult>(p);Require(j.Accepted&&j.TrainingEquipmentMode==NewTrainingEquipmentProtocol.Mode,"authenticated training Join negotiated");position=j.Position!;}
 if(p.Opcode==NewConfiguredWorldContract.State)position=Decode<NewConfiguredWorldState>(p).Position;
 if(p.Opcode==NewConfiguredWorldContract.Roster){var r=Decode<NewConfiguredWorldRosterPage>(p);await Send(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page));}
 if(p.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State)life=Decode<NewOrdinaryPlayerLifeMessage>(p).State;
 return p;
}
async Task Connect()
{
 client=new TcpClient();await client.ConnectAsync("127.0.0.1",port,stop.Token);client.NoDelay=true;stream=client.GetStream();life=null;sequence=1;
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","test",catalog.IdentitySha256,File.ReadAllText(tokenPath).Trim(),npc.IdentitySha256,((INewConfiguredQuestPersistence)save).Policy.Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=save.DefaultGenericIdentity,TrainingEquipmentMode=NewTrainingEquipmentProtocol.Mode};
 await Send(NewConfiguredWorldContract.JoinRequest,join);while(life is null)await Next();Require(life.Hp==100,"fresh lawful player alive");
}
NewTrainingEquipmentOwner Owner()=>new(life!.Scope.CharacterId,life.Scope.ConnectionGeneration,position.ClientMapId,position.MapEpoch,position.Revision,life.LifeSequence);
NewTrainingEquipmentRequest ReadRequest()=>new(1,NewTrainingEquipmentProtocol.Mode,sequence++,Owner(),NewTrainingEquipmentOperation.Read,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0);
async Task<NewTrainingEquipmentReply> Submit(NewTrainingEquipmentRequest r)
{
 await FrameCodec.WriteAsync(stream!,NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(r),stop.Token);
 while(true){var p=await Next();if(p.Opcode!=NewTrainingEquipmentProtocol.Reply)continue;var reply=NewTrainingEquipmentProtocol.DecodeReply(p.Payload);Require(reply.RequestId==r.RequestId,"exact request reply association");codes.Add(reply.Code);if(reply.Code=="committed")equipmentCommits++;return reply;}
}
string Root()=>save.Aggregate.Read().AggregateSha256;
async Task<NewTrainingEquipmentSnapshot> ReadState()
{
 var before=Root();var r=await Submit(ReadRequest());Require(r.Accepted&&r.Code=="state"&&r.State is not null,"actual equipment Read accepted");Require(Root()==before,"Read zero root writes");return r.State!;
}
NewTrainingEquipmentRequest ActionRequest(NewTrainingEquipmentSnapshot s,NewTrainingEquipmentAction action,Guid ticket=default)=>new(1,NewTrainingEquipmentProtocol.Mode,sequence++,s.Owner,ticket==Guid.Empty?NewTrainingEquipmentOperation.Prepare:NewTrainingEquipmentOperation.Confirm,action,s.StoreRevision,s.AggregateSha256,ticket,action==NewTrainingEquipmentAction.Claim?NewTrainingEquipmentProtocol.TrainingNpcEntity:0);
async Task<NewTrainingEquipmentReply> Prepare(NewTrainingEquipmentAction action,bool poseSync=false)
{
 var s=await ReadState();var r=await Submit(ActionRequest(s,action));Require(r.Accepted&&r.Code=="prepared"&&r.Prompt is not null&&r.State is not null,"actual Prepare issued capability");Require(r.State!.Owner==s.Owner&&r.State.OwnedQuantity==s.OwnedQuantity&&r.State.Equipped==s.Equipped&&r.State.ClaimReceiptSha256==s.ClaimReceiptSha256&&r.State.LastOperationReceiptSha256==s.LastOperationReceiptSha256,"Prepare never changed equipment");
 Require(r.State.StoreRevision==s.StoreRevision+(poseSync?1:0),"Prepare exact expected pose checkpoint count");if(poseSync)poseSyncs++;else Require(r.State.AggregateSha256==s.AggregateSha256,"in-place Prepare zero root writes");return r;
}
async Task<NewTrainingEquipmentSnapshot> Confirm(NewTrainingEquipmentReply prepared)
{
 var s=prepared.State!;var r=await Submit(ActionRequest(s,prepared.Prompt!.Action,prepared.Prompt.Ticket));Require(r.Accepted&&r.Code=="committed"&&r.State is not null,"actual Confirm committed exactly one equipment transaction");Require(r.State!.StoreRevision==s.StoreRevision+1&&r.State.Owner==s.Owner&&r.State.AggregateSha256!=s.AggregateSha256,"Confirm root CAS advanced once owner unchanged");return r.State;
}
async Task Reject(NewTrainingEquipmentRequest r,string reason,string? expectedCode=null)
{
 var hash=Root();var reply=await Submit(r);Require(!reply.Accepted&&reply.Prompt is null&&(expectedCode is null||reply.Code==expectedCode),reason);Require(hash==Root(),"rejected operation zero root writes");
}
async Task MoveTo(double x,double z,bool stopAtCurrent=false)
{
 long old=position.Revision;await Send(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,x,z));
 do{await Next();}while(position.Revision==old||(!stopAtCurrent&&(Math.Abs(position.X-x)>.05||Math.Abs(position.Z-z)>.05||save.Aggregate.Read().Position!=NewConfiguredQuest1201Save.Stored(position))));
 Require(position.Revision>old,"real Move accepted");
}
void ObservePose(string phase)
{
 var root=save.Aggregate.Read();poseObservations.Add(new{phase,root.StoreRevision,rootPosition=root.Position,livePosition=position,equipmentRevision=root.Equipment!.Revision,root.InventorySha256});
}
async Task MovingPrepareThenArrive(NewTrainingEquipmentAction action,double x,double z)
{
 ObservePose("before-moving-prepare-"+action);var origin=position;await Send(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,x,z));
 do{await Next();}while(position.Revision==origin.Revision||Math.Abs(position.X-origin.X)+Math.Abs(position.Z-origin.Z)<.02);
 Require(Math.Sqrt(Math.Pow(position.X-x,2)+Math.Pow(position.Z-z,2))>1&&save.Aggregate.Read().Position!=NewConfiguredQuest1201Save.Stored(position),"actual movement observed before arrival checkpoint");
 ObservePose("actual-moving-before-prepare-"+action);var prepared=await Prepare(action,true);var atPrepared=position;ObservePose("after-moving-prepare-"+action);
 do{await Next();}while(Math.Abs(position.X-x)>.05||Math.Abs(position.Z-z)>.05||save.Aggregate.Read().Position!=NewConfiguredQuest1201Save.Stored(position));
 Require(Math.Abs(position.X-atPrepared.X)+Math.Abs(position.Z-atPrepared.Z)>.5,"Prepare pose checkpoint did not clear or replace actual route");
 ObservePose("natural-arrival-"+action);await Reject(ActionRequest(prepared.State!,action,prepared.Prompt!.Ticket),"continuing movement invalidated prepared root");
}
try
{
 await Connect();var s=await ReadState();Require(!s.Claimed&&!s.Equipped&&s.OwnedQuantity==0,"fresh schema13 empty equipment");
 await Reject(ActionRequest(s,NewTrainingEquipmentAction.Equip),"unowned Equip denied");
 await Reject(ActionRequest(s,NewTrainingEquipmentAction.Unequip),"empty Unequip denied");
 await Reject(ActionRequest(s,NewTrainingEquipmentAction.Claim),"distant training NPC claim denied");
 var target=population.AllEntities.Single(x=>x.EntityId==NewTrainingEquipmentProtocol.TrainingNpcEntity);await MoveTo(target.X,target.Z);
 s=await ReadState();await Reject(ActionRequest(s,NewTrainingEquipmentAction.Claim) with{NpcEntity=NewTrainingEquipmentProtocol.TrainingNpcEntity+1},"wrong source NPC denied");
 await Reject(ActionRequest(s,NewTrainingEquipmentAction.Claim) with{ExpectedStoreRevision=s.StoreRevision+1},"future root Prepare denied");
 var p=await Prepare(NewTrainingEquipmentAction.Claim);var request=ActionRequest(p.State!,NewTrainingEquipmentAction.Claim,p.Prompt!.Ticket);
 await Reject(request with{RequestId=10000,Owner=request.Owner with{Connection=request.Owner.Connection+1}},"wrong owner high watermark denied");
 await Reject(request with{RequestId=10001,Owner=request.Owner with{Epoch=request.Owner.Epoch+1}},"future epoch high watermark denied");
 await Reject(request with{RequestId=10002,Owner=request.Owner with{LifeSequence=request.Owner.LifeSequence+1}},"wrong life high watermark denied");
 await Reject(request with{RequestId=10003,Owner=request.Owner with{CharacterId="wrong-character"}},"wrong character high watermark denied");
 var r=await Submit(request);Require(r.Accepted&&r.Code=="committed"&&r.State!.Claimed&&r.State.OwnedQuantity==1&&!r.State.Equipped,"one lawful training claim");s=r.State!;
 await Reject(request,"same request replay denied");await Reject(ActionRequest(p.State!,NewTrainingEquipmentAction.Claim,p.Prompt.Ticket),"same cap new request denied");await Reject(ActionRequest(s,NewTrainingEquipmentAction.Claim),"once claim cannot prepare again");
 string claim=s.ClaimReceiptSha256;
 // Observe the actual still-moving route, then allow natural arrival without modifying path or save.
 var entry=catalog.Entry(25);await MovingPrepareThenArrive(NewTrainingEquipmentAction.Equip,entry.X,entry.Z);p=await Prepare(NewTrainingEquipmentAction.Equip);s=await Confirm(p);Require(s.Equipped&&s.OwnedQuantity==1&&s.ClaimReceiptSha256==claim,"Equip reserves total-owned one");
 await MovingPrepareThenArrive(NewTrainingEquipmentAction.Unequip,target.X,target.Z);p=await Prepare(NewTrainingEquipmentAction.Unequip);s=await Confirm(p);Require(!s.Equipped&&s.OwnedQuantity==1&&s.ClaimReceiptSha256==claim,"Unequip clears reservation without creating item");
 p=await Prepare(NewTrainingEquipmentAction.Equip);var cancelled=await Submit(ReadRequest() with{Operation=NewTrainingEquipmentOperation.Cancel});Require(cancelled.Accepted,"explicit Cancel accepted");await Reject(ActionRequest(p.State!,NewTrainingEquipmentAction.Equip,p.Prompt!.Ticket),"cancelled cap denied","Rejected:ticket_stale_or_expired");
 p=await Prepare(NewTrainingEquipmentAction.Equip);await Task.Delay(10100,stop.Token);await Reject(ActionRequest(p.State!,NewTrainingEquipmentAction.Equip,p.Prompt!.Ticket),"expired 10s cap denied","Rejected:ticket_stale_or_expired");
 p=await Prepare(NewTrainingEquipmentAction.Equip);await MoveTo(entry.X,entry.Z);await Reject(ActionRequest(p.State!,NewTrainingEquipmentAction.Equip,p.Prompt!.Ticket),"old pose cap denied");
 p=await Prepare(NewTrainingEquipmentAction.Equip);s=await Confirm(p);Require(s.Equipped&&s.ClaimReceiptSha256==claim,"new explicit prepare after move can equip");
 p=await Prepare(NewTrainingEquipmentAction.Unequip);var old=p.State!.Owner;client!.Close();await Connect();s=await ReadState();Require(s.Owner.Connection>old.Connection&&s.Equipped&&s.OwnedQuantity==1&&s.ClaimReceiptSha256==claim,"reconnect preserves once grant and reservation");
 await Reject(ActionRequest(p.State!,NewTrainingEquipmentAction.Unequip,p.Prompt!.Ticket),"prior connection cap denied");
 await Reject(ActionRequest(s,NewTrainingEquipmentAction.Unequip,p.Prompt.Ticket),"retired cap cannot be rebound to new owner");
 s=await ReadState();Require(equipmentCommits==4&&poseSyncs==2,"exact claim equip unequip equip transaction counts");Require(save.Aggregate.Read().TotalExperience==0&&save.Aggregate.Read().PlayerLife!.Hp==100,"no experience or health equipment effects");
 Require(save.Aggregate.Read().Equipment!.Operations.Length==4&&s.Equipped&&s.OwnedQuantity==1,"durable operation history and ownership conserved");
}
catch(Exception e){failure=e.GetType().Name+": "+e.Message;}
finally{client?.Close();stop.Cancel();try{await host;}catch(OperationCanceledException){}}
var result=new{passed=failure is null,classification="actual fresh factory API and authenticated production Host TCP; no Main/UI or original GS equipment claim",equipmentCommits,poseSyncs,poseObservations,checks,codes,error=failure};File.WriteAllText(ready,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));return failure is null?0:1;
