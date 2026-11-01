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
var create=directory.PrepareCreate(owner,list.Revision,Guid.NewGuid(),"伤害测试",1);directory.ConfirmCreate(owner,create);list=directory.List(owner);var row=list.Rows.Single();
var selected=directory.Select(owner,list.Revision,row.SlotId);
using var game=directory.OpenGameplay(owner,selected);
var save=game.WorldSave;
var tokenPath=Path.Combine(root,"directory/characters",row.SlotId,NewConfiguredManualLevelWorldSave.TokenFile);
if(!File.Exists(tokenPath))throw new InvalidDataException("actual_root_credential_required");

var checks=new List<string>();var codes=new List<string>();var hits=new List<object>();var lifeEvents=new List<object>();string? failure=null;
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(80));
var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,stop.Token,npc,false,true,ordinaryWarningEnabled:false);
using var client=new TcpClient();await client.ConnectAsync("127.0.0.1",port,stop.Token);client.NoDelay=true;var stream=client.GetStream();
const uint targetId=100013714;NewConfiguredWorldPosition position=save.Position;NewOrdinaryPlayerLifeState? life=null;NewConfiguredAll31HealthRow? health=null;NewOrdinaryMonsterPoseRow? pose=null;long poseRevision=0,sequence=1,attackSequence=1;
NewTrainingEquipmentReply? equipmentReply=null;NewConfiguredAll31AttackResult? attackReply=null;Task<Packet?>? pending=null;
T Decode<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null packet");
Task Send<T>(ushort code,T value)=>FrameCodec.WriteJsonAsync(stream,code,value,stop.Token);
void Require(bool good,string label){if(!good)throw new Exception(label);checks.Add(label);}
async Task<bool> Pump(int ms=50)
{
 pending??=FrameCodec.ReadAsync(stream,stop.Token);Packet? p;
 try{p=await pending.WaitAsync(TimeSpan.FromMilliseconds(ms),stop.Token);}catch(TimeoutException){return false;}pending=null;
 if(p is null)throw new Exception("unexpected EOF");
 if(p.Opcode==NewConfiguredWorldContract.JoinResult){var j=Decode<NewConfiguredWorldJoinResult>(p);Require(j.Accepted&&j.TrainingEquipmentMode==NewTrainingEquipmentProtocol.Mode,"actual newdamage14 Join admitted");position=j.Position!;}
 if(p.Opcode==NewConfiguredWorldContract.State)position=Decode<NewConfiguredWorldState>(p).Position;
 if(p.Opcode==NewConfiguredWorldContract.Roster){var r=Decode<NewConfiguredWorldRosterPage>(p);await Send(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page));}
 if(p.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State){var r=Decode<NewOrdinaryPlayerLifeMessage>(p);life=r.State;lifeEvents.Add(new{r.Code,life.Hp,life.HealthRevision,life.LifeSequence});if(life.Hp==0)throw new Exception("actual player died, no synthetic healing");}
 if(p.Opcode==NewConfiguredAll31CombatProtocol.HealthPage){var r=Decode<NewConfiguredAll31HealthPage>(p);if(r.MapId==3&&r.MapEpoch==position.MapEpoch)health=r.Rows.FirstOrDefault(x=>x.EntityId==targetId)??health;}
 if(p.Opcode==NewConfiguredOrdinaryPoseProtocol.State){var r=Decode<NewOrdinaryMonsterPosePage>(p);poseRevision=r.PoseRevision;pose=r.Rows.FirstOrDefault(x=>x.EntityId==targetId)??pose;}
 if(p.Opcode==NewTrainingEquipmentProtocol.Reply)equipmentReply=NewTrainingEquipmentProtocol.DecodeReply(p.Payload);
 if(p.Opcode==NewConfiguredAll31CombatProtocol.Result)attackReply=Decode<NewConfiguredAll31AttackResult>(p);
 if(p.Opcode==NewConfiguredWorldContract.Rejected)throw new Exception("world rejected "+Decode<NewConfiguredWorldRejected>(p).Code);
 return true;
}
async Task Drain(int milliseconds){long until=Environment.TickCount64+milliseconds;while(Environment.TickCount64<until)await Pump((int)Math.Min(50,until-Environment.TickCount64+1));}
double Distance(double x,double z,double a,double b)=>Math.Sqrt(Math.Pow(x-a,2)+Math.Pow(z-b,2));
NewTrainingEquipmentOwner Owner()=>new(life!.Scope.CharacterId,life.Scope.ConnectionGeneration,position.ClientMapId,position.MapEpoch,position.Revision,life.LifeSequence);
async Task<NewTrainingEquipmentReply> Equipment(NewTrainingEquipmentRequest r)
{
 equipmentReply=null;await FrameCodec.WriteAsync(stream,NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(r),stop.Token);
 while(equipmentReply is null)await Pump();Require(equipmentReply.RequestId==r.RequestId,"exact equipment response correlation");Require(equipmentReply.Accepted,"equipment action accepted no retry");codes.Add(equipmentReply.Code);return equipmentReply;
}
async Task<NewTrainingEquipmentSnapshot> Read()
{
 var r=await Equipment(new(1,NewTrainingEquipmentProtocol.Mode,sequence++,Owner(),NewTrainingEquipmentOperation.Read,NewTrainingEquipmentAction.None,-1,"",Guid.Empty,0));
 Require(r.Code=="state"&&r.State is not null,"real readonly equipment snapshot");return r.State!;
}
async Task<NewTrainingEquipmentSnapshot> Mutate(NewTrainingEquipmentAction action)
{
 var s=await Read();uint entity=action==NewTrainingEquipmentAction.Claim?NewTrainingEquipmentProtocol.TrainingNpcEntity:0;
 var p=await Equipment(new(1,NewTrainingEquipmentProtocol.Mode,sequence++,s.Owner,NewTrainingEquipmentOperation.Prepare,action,s.StoreRevision,s.AggregateSha256,Guid.Empty,entity));
 Require(p.Code=="prepared"&&p.Prompt is not null&&p.State is not null,"explicit fresh Prepare");s=p.State!;
 var r=await Equipment(new(1,NewTrainingEquipmentProtocol.Mode,sequence++,s.Owner,NewTrainingEquipmentOperation.Confirm,action,s.StoreRevision,s.AggregateSha256,p.Prompt!.Ticket,entity));
 Require(r.Code=="committed"&&r.State is not null&&r.State.StoreRevision==s.StoreRevision+1,"unique Confirm one equipment CAS");return r.State!;
}
async Task MoveTo(double x,double z)
{
 _=catalog.FindAuthoritativePath(position.ClientMapId,position.X,position.Z,x,z)??throw new Exception("real route unavailable");long old=position.Revision;
 await Send(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,old,x,z));
 while(position.Revision==old||Distance(position.X,position.Z,x,z)>.06||save.Aggregate.Read().Position!=NewConfiguredQuest1201Save.Stored(position))await Pump();
 Require(position.Revision>old,"real authoritative Move arrived and checkpointed");
}
async Task AttackOnce(int expectedBefore,int expectedAfter,int basis)
{
 await Drain(800);Require(health is not null&&pose is not null&&health.Hp==expectedBefore,"actual target before hit");var before=save.Aggregate.Read();long id=attackSequence++;
 attackReply=null;await Send(NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,id,position.ClientMapId,position.MapEpoch,position.Revision,targetId,health!.Generation,health.TargetRevision){RuntimePoseRevision=poseRevision});
 while(attackReply is null||attackReply.RequestSequence!=id)await Pump();codes.Add(attackReply.Code);
 Require(attackReply.Code=="Committed","actual single attack committed; no retry on ambiguous result");
 while(health.Hp==expectedBefore)await Pump();Require(health.Hp==expectedAfter,"expected same-life HP delta");
 var after=save.Aggregate.Read();hits.Add(new{requestSequence=id,beforeHp=expectedBefore,afterHp=health.Hp,actualDamage=expectedBefore-health.Hp,expectedBase=basis,beforeStore=before.StoreRevision,afterStore=after.StoreRevision,targetGeneration=health.Generation,targetRevision=health.TargetRevision,playerHp=life!.Hp});
}
try
{
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","test",catalog.IdentitySha256,File.ReadAllText(tokenPath).Trim(),npc.IdentitySha256,((INewConfiguredQuestPersistence)save).Policy.Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=save.DefaultGenericIdentity,TrainingEquipmentMode=NewTrainingEquipmentProtocol.Mode};
 await Send(NewConfiguredWorldContract.JoinRequest,join);while(life is null)await Pump();Require(life.Hp==100&&position.ClientMapId==25,"fresh real player at map25");
 await MoveTo(74.41600036621094,79.4822998046875);var claimed=await Mutate(NewTrainingEquipmentAction.Claim);
 Require(claimed.OwnedQuantity==1&&!claimed.Equipped&&claimed.BaseDamage==25,"one actual Claim leaves base25");string claim=claimed.ClaimReceiptSha256;
 var entry=catalog.Entry(25);await MoveTo(entry.X,entry.Z);long epoch=position.MapEpoch;_=travel.Prepare(position,"NEW-guide:25:3",position.MapEpoch,position.Revision);
 await Send(NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(position.MapEpoch,position.Revision,"NEW-guide:25:3"));
 while(position.ClientMapId!=3||position.MapEpoch<=epoch||life!.Scope.MapId!=3||health is null||pose is null)await Pump();
 var source=save.Registry.Monsters[targetId];Require(source.PrototypeId==1182&&source.SpawnId==13714&&health.Hp==100,"actual source13714 full life, no target injection");long generation=health.Generation;
 await MoveTo(pose.X,pose.Z);await Drain(150);Require(Distance(position.X,position.Z,pose.X,pose.Z)<=1.5,"actual source pose in unchanged range");
 await AttackOnce(100,75,25);
 var equipped=await Mutate(NewTrainingEquipmentAction.Equip);Require(equipped.BaseDamage==27&&equipped.Equipped&&equipped.OwnedQuantity==1&&equipped.ClaimReceiptSha256==claim,"real mid-life Equip switches future basis only");
 await AttackOnce(75,48,27);await AttackOnce(48,21,27);await AttackOnce(21,0,27);
 Require(health.Generation==generation&&health.Hp==0&&save.Aggregate.Read().Equipment!.Operations.Length==2,"same source life four attacks and only Claim+Equip");
 var final=await Read();Require(final.OwnedQuantity==1&&final.Equipped&&final.BaseDamage==27&&final.ClaimReceiptSha256==claim,"final current Read barrier keeps one owned reservation");
 Require(save.Aggregate.Read().TotalExperience==0&&life!.Hp>0,"no reward invented or healing/player-death bypass");
}
catch(Exception e){failure=e.GetType().Name+": "+e.Message;}
finally{client.Close();stop.Cancel();try{await host;}catch(OperationCanceledException){}}
var result=new{passed=failure is null,classification="one actual trustedfactory fresh14 + authenticatedTCP mixed25/27/27/21 same source life; not Main/Creator UI",targetEntity=targetId,hits,lifeEvents,checks,codes,error=failure,warningEnabled=false};
File.WriteAllText(ready,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));return failure is null?0:1;
