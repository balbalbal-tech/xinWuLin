using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
static class Program
{
 static int checks;static void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static async Task Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh roots only",!Directory.Exists(fresh));
  string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);var npcs=startup.NpcSource;
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
  var travel=new NewConfiguredWorldTravel(catalog,portals,true);var q=startup.Binding.Get(1207);
  foreach(int career in new[]{3})
  {
   string dir=Path.Combine(fresh,"career"+career);
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup);
   var creation=factory.CreatePolicy("任务验证三",career);var descriptor=factory.Create(dir,creation);
   using var session=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(dir,creation);var save=session.WorldSave;
   var genesis=save.Aggregate.Read();
   Check("actual normal factory creates named career3 schema14",save.Aggregate.StorageSchemaVersion==14&&save.Aggregate.IsTrainingDamageProfile&&genesis.Quest.Genesis.CareerEnum==3&&descriptor.CharacterId==genesis.CharacterId&&creation.CreationPolicyId==OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId);
   Check("fresh official map25 has no injected tasks rewards or equipment",genesis.Position.MapId==25&&genesis.TotalExperience==0&&genesis.GenericRoot is null&&genesis.Inventory.Count==0&&genesis.Equipment is{WeaponItemKey:null,ClaimReceipt:null}&&save.Aggregate.CurrentTrainingBaseDamage==25);
   using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(240));var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
   var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,cancel.Token,npcs,false,false);string token=File.ReadAllText(Path.Combine(dir,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
   try
   {
    using(var wire=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token))
    {
     Check("normal handshake no old mode career"+career,wire.Join!.GenericTalkMode is null&&wire.Join.DefaultGenericBindingIdentity==startup.Identity&&wire.Life!.Hp==100&&wire.Join.TrainingEquipmentMode==NewTrainingEquipmentProtocol.Mode);
     await wire.Travel(1,cancel.Token);Check("normal source map1 entry from official map25 birth",wire.Position!.ClientMapId==1);
     await wire.Move(q.Publisher.X,q.Publisher.Z,cancel.Token);var accept=await wire.Inspect(q.Publisher,cancel.Token);
     Check("real publisher Accept cap",accept.Capability?.Action=="Accept");var accepted=await wire.Execute(accept,cancel.Token);Check("same root accepted no XP",accepted.Status=="Committed"&&accepted.Snapshot!.Phase=="Active"&&accepted.Snapshot.RootExperience==0);
     var epoch=wire.Position!.MapEpoch;var guide=catalog.Entry(1);await wire.Move(guide.X,guide.Z,cancel.Token);await wire.Travel(25,cancel.Token);Check("active quest survives real map25 entry same connection",wire.Position!.ClientMapId==25&&save.Aggregate.Read().GenericRoot!.Transaction.Kind=="Accept");await wire.Travel(1,cancel.Token);Check("real return entry no duplicate Attach RootResume",wire.Position!.MapEpoch==epoch+2&&save.Aggregate.Read().GenericRoot!.Transaction.Kind=="Accept");
     await wire.Move(q.Verifier.X,q.Verifier.Z,cancel.Token);var talk=await wire.Inspect(q.Verifier,cancel.Token);Check("source verifier Talk cap",talk.Capability?.Action=="Talk");var page=await wire.Execute(talk,cancel.Token);Check("original source page delivered not credited",page.Status=="Page"&&page.Page!.GroupId==1207200&&save.Aggregate.Read().TotalExperience==0);
     while(page.Status=="Page")page=await wire.Acknowledge(page,cancel.Token);
     Check("exact final page ACK ready without reward",page.Status=="Committed"&&page.Snapshot!.Phase=="Ready"&&page.Snapshot.RootExperience==0);
     var submit=await wire.Inspect(q.Verifier,cancel.Token);Check("source Submit cap",submit.Capability?.Action=="Submit");var done=await wire.Execute(submit,cancel.Token);Check("single source70XP reward receipt",done.Status=="Committed"&&done.Snapshot!.Phase=="Completed"&&done.Snapshot.RootExperience==70&&done.Snapshot.RewardReceiptId.Length==64);
     var duplicate=await wire.Execute(submit,cancel.Token);Check("old Submit cap rejected no double reward",duplicate.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==70&&save.Aggregate.Read().PlayerLife!.Hp==100);
     var k=startup.KillBinding.Get(1208);await wire.Move(k.Publisher.X,k.Publisher.Z,cancel.Token);
     var offer=await wire.InspectKill(k.Publisher,startup.KillBinding.Identity,cancel.Token);Check("real prerequisite permits1208 Accept",offer.Capability?.Action=="Accept");
     await wire.InvalidTalkInspectsPreserveKill(offer,q.Verifier,cancel.Token);var active=await wire.ExecuteKill(offer,startup.KillBinding.Identity,cancel.Token);Check("actual Kill Accept floor no reward",active.Status=="Committed"&&active.Snapshot!.CreditedCount==0&&save.Aggregate.Read().TotalExperience==70);
     var targets=k.Quest.KillTargets.Select(x=>population.AllEntities.Single(e=>e.EntityId==x.EntityId)).OrderBy(x=>Math.Pow(x.X-k.Publisher.X,2)+Math.Pow(x.Z-k.Publisher.Z,2)).Take(3).ToArray();Check("three exact owned source targets",targets.Length==3);
     foreach(var target in targets){await wire.Move(target.X,target.Z,cancel.Token);await wire.Kill(target.EntityId,target.X,target.Z,cancel.Token);Check("legitimate runtime-pose death credit",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1208).Progress>0);}
     await wire.Move(k.Verifier.X,k.Verifier.Z,cancel.Token);var ready=await wire.InspectKill(k.Verifier,startup.KillBinding.Identity,cancel.Token);Check("three source deaths ready",ready.Snapshot!.CreditedCount==3&&ready.Capability?.Action=="Submit");
     var reward=await wire.ExecuteKill(ready,startup.KillBinding.Identity,cancel.Token);Check("original200 source reward once total270",reward.Status=="Committed"&&save.Aggregate.Read().TotalExperience==270);
     var again=await wire.ExecuteKill(ready,startup.KillBinding.Identity,cancel.Token);Check("duplicate kill submit no reward",again.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==270);
    }
   }
   finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
  }
  ColdVerify(stage,Path.Combine(fresh,"career3"),catalog,population,startup);
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_NORMAL_SCHEMA14_FACTORY_HOST_TCP_TALK1207_KILL1208_AND_COLD_STORE");
 }
 static void ColdVerify(string stage,string directory,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewDefaultGenericQuestStartup startup)
 {
  string config=Path.Combine(stage,"config/new-configured-world");
  var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
  var creation=factory.CreatePolicy("任务验证三",3);string? previous=null;long revision=-1;
  for(int pass=1;pass<=2;pass++)
  {
   using var session=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(directory,creation);var save=session.WorldSave;var root=save.Aggregate.Read();var generic=root.GenericRoot!.Transaction.After;
   Check("cold schema14 career3 same named profile",save.Aggregate.StorageSchemaVersion==14&&root.Quest.Genesis.CareerEnum==3&&root.Name==creation.Name);
   Check("cold exact source1207 and1208 completed",generic.Quests.Length==2&&generic.Quests.Single(q=>q.QuestId==1207) is{Phase:XinWuLin.GenericNewQuest.QuestPhase.Completed,Progress:1}&&generic.Quests.Single(q=>q.QuestId==1208) is{Phase:XinWuLin.GenericNewQuest.QuestPhase.Completed,Progress:3});
   var talk=generic.Quests.Single(q=>q.QuestId==1207);var kill=generic.Quests.Single(q=>q.QuestId==1208);
   Check("cold canonical source identities",talk.SourceSha256==startup.Binding.Get(1207).Quest.SourceSha256&&kill.SourceSha256==startup.KillBinding.Get(1208).Quest.SourceSha256);
   Check("cold three unique postaccept source1087 deaths",generic.Deaths.Length==3&&generic.Deaths.Select(d=>d.DeathId).Distinct().Count()==3&&generic.Deaths.All(d=>d.QuestId==1208&&d.InstanceId==kill.InstanceId&&d.Evidence.ServerSequence>kill.AcceptedDeathFloor&&startup.KillBinding.Get(1208).Quest.KillTargets.Contains(d.Evidence.Identity)));
   Check("cold original70 and200 unique receipts total270",generic.Rewards.Length==2&&generic.Rewards.Select(r=>r.ReceiptId).Distinct().Count()==2&&generic.Rewards.Single(r=>r.QuestId==1207).Experience==70&&generic.Rewards.Single(r=>r.QuestId==1208).Experience==200&&generic.TotalEarned==270&&root.TotalExperience==270);
   if(previous is not null)Check("second cold open leaves committed root and revision unchanged",root.AggregateSha256==previous&&root.StoreRevision==revision);
   previous=root.AggregateSha256;revision=root.StoreRevision;
  }
 }
 sealed class Wire:IDisposable
 {
  readonly List<NewConfiguredAll31HealthPage> healthPages=[];readonly List<NewOrdinaryMonsterPosePage> posePages=[];
  Task<Packet?>? pendingRead;long nextAttackAt;NewConfiguredWorldCatalog nav=null!;long reviveSequence;long attackSequence,poseRevision,poseCombat,combatRevision;readonly Dictionary<uint,NewConfiguredAll31HealthRow> health=[];readonly Dictionary<long,NewConfiguredAll31AttackResult> attacks=[];readonly Dictionary<long,NewKillTaskReply> kills=[];
  readonly TcpClient client;readonly NetworkStream stream;readonly string binding;long sequence,manualSequence;readonly Dictionary<long,NewManualLevelReply> manualReplies=[];long poseWorld=-1;bool fullPose;public bool HasDefaultBindingField;public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;readonly Dictionary<uint,NewConfiguredEntityState> entities=[];readonly Dictionary<long,NewTalkFamilyReply> replies=[];
  Wire(TcpClient c,string b){client=c;stream=c.GetStream();binding=b;}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npc,string policy,string binding,string normalIdentity,CancellationToken ct,bool negotiate=true)
  {
   var client=new TcpClient(){NoDelay=true};await client.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(client,binding);w.nav=catalog;
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npc.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=negotiate?normalIdentity:null,TrainingEquipmentMode=NewTrainingEquipmentProtocol.Mode},ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);return w;
  }
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("empty");
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    ct.ThrowIfCancellationRequested();pendingRead??=FrameCodec.ReadAsync(stream,ct);if(await Task.WhenAny(pendingRead,Task.Delay(25,ct))!=pendingRead)continue;var p=await pendingRead??throw new Exception("closed");pendingRead=null;switch(p.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:using(var doc=JsonDocument.Parse(p.Payload))HasDefaultBindingField=doc.RootElement.TryGetProperty("defaultGenericBindingIdentity",out _);Join=Read<NewConfiguredWorldJoinResult>(p);if(!Join.Accepted)throw new Exception(Join.Code);Position=Join.Position;break;
     case NewConfiguredWorldContract.Roster:var r=Read<NewConfiguredWorldRosterPage>(p);if(r.Page==0)entities.Clear();foreach(var e in r.Entities)entities[e.Entity.EntityId]=e;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page),ct);break;
     case NewConfiguredWorldContract.State:Position=Read<NewConfiguredWorldState>(p).Position;break;
     case NewConfiguredOrdinaryPoseProtocol.State:var pose=Read<NewOrdinaryMonsterPosePage>(p);if(pose.Full){if(pose.Page==0)posePages.Clear();posePages.Add(pose);}if(pose.Page==pose.Pages-1){poseWorld=pose.WorldRevision;poseRevision=pose.PoseRevision;poseCombat=pose.CombatRevision;fullPose=true;}break;
     case NewConfiguredAll31CombatProtocol.HealthPage:var hp=Read<NewConfiguredAll31HealthPage>(p);if(hp.Page==0)healthPages.Clear();healthPages.Add(hp);if(hp.Page==0)health.Clear();foreach(var h in hp.Rows)health[h.EntityId]=h;combatRevision=hp.CombatRevision;break;
     case NewConfiguredAll31CombatProtocol.Result:var ar=Read<NewConfiguredAll31AttackResult>(p);attacks[ar.RequestSequence]=ar;Console.WriteLine($"ATTACK {ar.RequestSequence} {ar.Code} {ar.SourceDamageOutcome}");break;
     case NewConfiguredKillTaskTransport.Reply:var kr=NewConfiguredKillTask.DecodeReply(p.Payload);kills[kr.RequestId]=kr;Console.WriteLine($"KILL {kr.RequestId} {kr.Status} {kr.Code}");break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:Life=Read<NewOrdinaryPlayerLifeMessage>(p).State;break;
     case NewConfiguredManualLevelProtocol.State:
     case NewConfiguredManualLevelProtocol.Reply:var manual=Read<NewManualLevelReply>(p);manualReplies[manual.RequestId]=manual;Console.WriteLine($"MANUAL {manual.RequestId} {manual.Accepted} {manual.Code}");break;
     case NewConfiguredTalkFamily.Reply:var reply=NewConfiguredTalkFamily.DecodeReply(p.Payload);replies[reply.RequestId]=reply;Console.WriteLine($"QUEST {reply.RequestId} {reply.Status} {reply.Code}");break;
     case NewConfiguredWorldContract.Rejected:throw new Exception("host reject:"+Read<NewConfiguredWorldRejected>(p).Code);
    }
   }
  }
  public async Task Move(double x,double z,CancellationToken ct){var p=Position!;var route=nav.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,x,z)??throw new Exception("fixture native path missing");var goal=route[^1];if(p.X==goal.X&&p.Z==goal.Z)return;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Position.X==goal.X&&Position.Z==goal.Z&&poseWorld==Position.Revision,ct);}
  public async Task<NewManualLevelReply> Manual(NewManualLevelOperation operation,CancellationToken ct,Guid capability=default){var p=Position!;long id=++manualSequence;await FrameCodec.WriteJsonAsync(stream,NewConfiguredManualLevelProtocol.Action,new NewManualLevelRequest(1,id,p.ClientMapId,p.MapEpoch,p.Revision,operation,capability),ct);await Until(()=>manualReplies.ContainsKey(id),ct);return manualReplies[id];}
  public async Task Travel(uint target,CancellationToken ct){var p=Position!;fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(p.MapEpoch,p.Revision,$"NEW-guide:{p.ClientMapId}:{target}"),ct);await Until(()=>Position!.ClientMapId==target&&Position.MapEpoch>p.MapEpoch&&fullPose&&Life!.Scope.MapEpoch==Position.MapEpoch,ct);}
  async Task<NewTalkFamilyReply> Send(NewTalkFamilyRequest request,CancellationToken ct){replies.Remove(request.RequestId);await FrameCodec.WriteJsonAsync(stream,NewConfiguredTalkFamily.Request,request,ct);await Until(()=>replies.ContainsKey(request.RequestId),ct);return replies[request.RequestId];}
  public Task<NewTalkFamilyReply> Inspect(NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1207,++sequence,NewTalkFamilyOperation.Inspect,new(1207,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewTalkFamilyReply> Execute(NewTalkFamilyReply reply,CancellationToken ct)=>Send(new(1,NewConfiguredTalkFamily.Mode,binding,1207,++sequence,NewTalkFamilyOperation.Execute,reply.Scope!,reply.Capability!.Action,reply.Capability.Token),ct);
  public Task<NewTalkFamilyReply> Acknowledge(NewTalkFamilyReply reply,CancellationToken ct){var p=reply.Page!;return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1207,++sequence,NewTalkFamilyOperation.Acknowledge,reply.Scope!,"Talk",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce),ct);}
  async Task<NewKillTaskReply> SendKill(NewKillTaskRequest r,CancellationToken ct){await FrameCodec.WriteJsonAsync(stream,NewConfiguredKillTaskTransport.Request,r,ct);await Until(()=>kills.ContainsKey(r.RequestId),ct);return kills[r.RequestId];}
  public Task<NewKillTaskReply> InspectKill(NewKillTaskNpc n,string identity,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return SendKill(new(1,NewConfiguredKillTask.Mode,identity,1208,++sequence,NewKillTaskOperation.Inspect,new(1208,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewKillTaskReply> ExecuteKill(NewKillTaskReply r,string identity,CancellationToken ct)=>SendKill(new(1,NewConfiguredKillTask.Mode,identity,1208,++sequence,NewKillTaskOperation.Execute,r.Scope!,r.Capability!.Action,r.Capability.Token),ct);
  public async Task InvalidTalkInspectsPreserveKill(NewKillTaskReply valid,NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var row=entities[(uint)id.EntityId];var scope=new NewTalkFamilyScope(1207,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,row.Generation,id.SourceSha256,valid.Scope!.RootRevision,valid.Scope.RootSha256);var cases=new[]{scope with{QuestId=999999},scope with{RootRevision=scope.RootRevision-1},scope with{SpawnId=scope.SpawnId+1},scope with{Generation=scope.Generation+1}};foreach(var wrong in cases){var r=await Send(new(1,NewConfiguredTalkFamily.Mode,binding,wrong.QuestId,++sequence,NewTalkFamilyOperation.Inspect,wrong),ct);Check("invalid same-owner Talk Inspect rejected while Kill cap held",r.Status=="Rejected");}var replay=await Send(new(1,NewConfiguredTalkFamily.Mode,binding,1207,1,NewTalkFamilyOperation.Inspect,scope),ct);Check("replayed Talk Inspect rejected while Kill cap held",replay.Status=="Rejected");}
  async Task Revive(double x,double z,CancellationToken ct){var before=Life!;Check("natural death before real revive",before.Hp==0);fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,++reviveSequence,before.Scope,Position!.Revision,before.LifeSequence,before.HealthRevision,before.DeathNonce),ct);await Until(()=>Life!.LifeSequence>before.LifeSequence&&Life.Hp==100&&Position!.MapEpoch>before.Scope.MapEpoch&&fullPose&&poseWorld==Position.Revision,ct);Check("actual revive entry complete and alive",Life!.Hp==100);await Move(x,z,ct);}
  public async Task Kill(uint id,double x,double z,CancellationToken ct){while(true){await Until(()=>Life!.Hp==0||Environment.TickCount64>=nextAttackAt,ct);if(Life!.Hp==0)await Revive(x,z,ct);await Until(()=>health.ContainsKey(id)&&poseWorld==Position!.Revision&&poseCombat==combatRevision,ct);var target=health[id];if(target.Hp==0)return;var p=Position!;long request=++attackSequence;var intent=new NewConfiguredAll31Attack(1,request,p.ClientMapId,p.MapEpoch,p.Revision,id,target.Generation,target.TargetRevision){RuntimePoseRevision=poseRevision};await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,intent,ct);await Until(()=>attacks.ContainsKey(request),ct);Check("actual attack committed",attacks[request].Code=="Committed");nextAttackAt=Environment.TickCount64+800;await Until(()=>AttackWaitEvidence.Complete(intent,target,attacks[request],healthPages,posePages),ct);if(health[id].Hp==0)return;}}
  public void Dispose()=>client.Dispose();
 }
}
