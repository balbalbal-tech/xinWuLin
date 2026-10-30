using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
static class Program
{
 static NewGuide1206BindingInput clientBinding=null!;
 static int checks;static void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static async Task Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh roots only",!Directory.Exists(fresh));
  string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  clientBinding=NewGuide1206BindingInput.Compile(File.ReadAllBytes(Path.Combine(config,"ordinary-guide1206-source-deployment.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")),File.ReadAllBytes(Path.Combine(config,"talk-family-source-dialogue.v1.json")),File.ReadAllBytes(Path.Combine(config,"talk-kill-source-dialogue.v1.json")));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);var npcs=startup.NpcSource;
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
  var travel=new NewConfiguredWorldTravel(catalog,portals,true);var q=startup.Binding.Get(1204);
  foreach(int career in new[]{2})
  {
   string dir=Path.Combine(fresh,"career"+career);using var save=new NewConfiguredManualLevelWorldSave(dir,catalog,1,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(career));
   using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(240));var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
   var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,cancel.Token,npcs,false,false);string token=File.ReadAllText(Path.Combine(dir,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
   try
   {
    if(career==1){using var plain=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token,false);Check("unnegotiated ordinary response omits new field",!plain.HasDefaultBindingField&&plain.Join!.GenericTalkMode is null&&save.Aggregate.Read().GenericRoot is null);var legacy=await plain.Manual(NewManualLevelOperation.Read,cancel.Token);Check("unnegotiated legacy wire5 projection not physical schema",legacy.Accepted&&legacy.State!.StorageSchemaVersion==5&&legacy.State.StorageProfile==NewConfiguredManualLevelProtocol.StorageProfile&&legacy.State.UiContractId==NewConfiguredManualLevelProtocol.UiContractId&&save.Aggregate.StorageSchemaVersion==12);await plain.Move(q.Publisher.X,q.Publisher.Z,cancel.Token);Check("unnegotiated ordinary native movement remains usable",plain.Position!.X==q.Publisher.X&&save.Aggregate.Read().PlayerLife!.Hp==100);}
    using(var wire=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token))
    {
     Check("normal handshake no old mode career"+career,wire.Join!.GenericTalkMode is null&&wire.Join.DefaultGenericBindingIdentity==startup.Identity&&wire.Life!.Hp==100);
     await wire.Move(q.Publisher.X,q.Publisher.Z,cancel.Token);var accept=await wire.Inspect(q.Publisher,cancel.Token);
     if(career==1){Check("default Career1 source eligibility rejected",accept.Status=="Rejected"&&save.Aggregate.Read().Quest.Genesis.CareerEnum==1&&save.Aggregate.Read().TotalExperience==0);continue;}
     Check("real publisher Accept cap",accept.Capability?.Action=="Accept");var accepted=await wire.Execute(accept,cancel.Token);Check("same root accepted no XP",accepted.Status=="Committed"&&accepted.Snapshot!.Phase=="Active"&&accepted.Snapshot.RootExperience==0);
     var epoch=wire.Position!.MapEpoch;var guide=catalog.Entry(1);await wire.Move(guide.X,guide.Z,cancel.Token);await wire.Travel(25,cancel.Token);Check("active quest survives real map25 entry same connection",wire.Position!.ClientMapId==25&&save.Aggregate.Read().GenericRoot!.Transaction.Kind=="Accept");await wire.Travel(1,cancel.Token);Check("real return entry no duplicate Attach RootResume",wire.Position!.MapEpoch==epoch+2&&save.Aggregate.Read().GenericRoot!.Transaction.Kind=="Accept");
     await wire.Move(q.Verifier.X,q.Verifier.Z,cancel.Token);var talk=await wire.Inspect(q.Verifier,cancel.Token);Check("source verifier Talk cap",talk.Capability?.Action=="Talk");var page=await wire.Execute(talk,cancel.Token);Check("original source page delivered not credited",page.Status=="Page"&&page.Page!.GroupId==1204200&&save.Aggregate.Read().TotalExperience==0);
     while(page.Status=="Page")page=await wire.Acknowledge(page,cancel.Token);
     Check("exact final page ACK ready without reward",page.Status=="Committed"&&page.Snapshot!.Phase=="Ready"&&page.Snapshot.RootExperience==0);
     var submit=await wire.Inspect(q.Verifier,cancel.Token);Check("source Submit cap",submit.Capability?.Action=="Submit");var done=await wire.Execute(submit,cancel.Token);Check("single source70XP reward receipt",done.Status=="Committed"&&done.Snapshot!.Phase=="Completed"&&done.Snapshot.RootExperience==70&&done.Snapshot.RewardReceiptId.Length==64);
     var duplicate=await wire.Execute(submit,cancel.Token);Check("old Submit cap rejected no double reward",duplicate.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==70&&save.Aggregate.Read().PlayerLife!.Hp==100);
     var g=startup.GuideBinding!.Get(1206);await wire.Move(g.Publisher.X,g.Publisher.Z,cancel.Token);
     var denied=await wire.InspectGuide(g.Publisher,startup.GuideBinding.Identity,cancel.Token);Check("Guide1206 requires actual1205 prerequisite",denied.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==70&&!save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Any(x=>x.QuestId==1206));
     var k=startup.KillBinding.Get(1205);await wire.Move(k.Publisher.X,k.Publisher.Z,cancel.Token);
     var offer=await wire.InspectKill(k.Publisher,startup.KillBinding.Identity,cancel.Token);Check("real prerequisite permits1205 Accept",offer.Capability?.Action=="Accept");
     await wire.InvalidTalkInspectsPreserveKill(offer,q.Verifier,cancel.Token);var active=await wire.ExecuteKill(offer,startup.KillBinding.Identity,cancel.Token);Check("actual Kill Accept floor no reward",active.Status=="Committed"&&active.Snapshot!.CreditedCount==0&&save.Aggregate.Read().TotalExperience==70);
     var targets=k.Quest.KillTargets.Select(x=>population.AllEntities.Single(e=>e.EntityId==x.EntityId)).OrderBy(x=>Math.Pow(x.X-k.Publisher.X,2)+Math.Pow(x.Z-k.Publisher.Z,2)).Take(3).ToArray();Check("three exact owned source targets",targets.Length==3);
     foreach(var target in targets){await wire.Move(target.X,target.Z,cancel.Token);await wire.Kill(target.EntityId,target.X,target.Z,cancel.Token);Check("legitimate runtime-pose death credit",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1205).Progress>0);}
     await wire.Move(k.Verifier.X,k.Verifier.Z,cancel.Token);var ready=await wire.InspectKill(k.Verifier,startup.KillBinding.Identity,cancel.Token);Check("three source deaths ready",ready.Snapshot!.CreditedCount==3&&ready.Capability?.Action=="Submit");
     var reward=await wire.ExecuteKill(ready,startup.KillBinding.Identity,cancel.Token);Check("original200 source reward once total270",reward.Status=="Committed"&&save.Aggregate.Read().TotalExperience==270);
     var again=await wire.ExecuteKill(ready,startup.KillBinding.Identity,cancel.Token);Check("duplicate kill submit no reward",again.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==270);
     await wire.Move(g.Publisher.X,g.Publisher.Z,cancel.Token);var goffer=await wire.InspectGuide(g.Publisher,startup.GuideBinding.Identity,cancel.Token);Check("Guide1206 now offers actual Accept",goffer.Capability?.Action=="Accept");
     var firstGuidePage=await wire.ExecuteGuide(goffer,startup.GuideBinding.Identity,cancel.Token);Check("source guide accept starts seven original pages",firstGuidePage.Status=="Page"&&firstGuidePage.Page!.Count==7&&firstGuidePage.Page.GroupId==1206100&&!save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Any(x=>x.QuestId==1206));
     var gp=firstGuidePage;int pages=0;
     while(gp.Status=="Page"){pages++;gp=await wire.AckGuide(gp,startup.GuideBinding.Identity,cancel.Token);}
     Check("exact seventh ACK accepts1206 without XP",pages==7&&gp.Status=="Committed"&&gp.Snapshot!.Phase=="Active"&&save.Aggregate.Read().TotalExperience==270);
     var landmark=g.Quest.Guide!;var candidates=Enumerable.Range(0,16).Select(i=>(X:landmark.X+3*Math.Cos(i*Math.PI/8),Z:landmark.Z+3*Math.Sin(i*Math.PI/8))).Where(p=>catalog.Contains(1,p.X,p.Z)).ToArray();Check("source landmark has real outside native witness",candidates.Length>0);
     var outside=candidates.First(p=>catalog.FindAuthoritativePath(1,wire.Position!.X,wire.Position.Z,p.X,p.Z) is not null);await wire.Move(outside.X,outside.Z,cancel.Token);
     Check("outside actual source1.5 remains Active and zero visit receipts",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1206).Phase==XinWuLin.GenericNewQuest.QuestPhase.Active&&save.Aggregate.Read().GenericRoot!.Transaction.After.GuideVisits.Length==0&&save.Aggregate.Read().TotalExperience==270);
     await wire.Move(landmark.X,landmark.Z,cancel.Token);Check("actual authoritative arrival produces one zero-XP GuideVisit",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1206).Phase==XinWuLin.GenericNewQuest.QuestPhase.Ready&&save.Aggregate.Read().GenericRoot!.Transaction.After.GuideVisits.Length==1&&save.Aggregate.Read().TotalExperience==270);
     var early=await wire.InspectGuide(g.Verifier,startup.GuideBinding.Identity,cancel.Token);Check("landmark arrival is not NPC submission",early.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==270);
     await wire.Move(g.Verifier.X,g.Verifier.Z,cancel.Token);var gsubmit=await wire.InspectGuide(g.Verifier,startup.GuideBinding.Identity,cancel.Token);Check("source verifier offers Guide Submit",gsubmit.Capability?.Action=="Submit");var gdone=await wire.ExecuteGuide(gsubmit,startup.GuideBinding.Identity,cancel.Token);
     Check("Guide source650 once total920 same aggregate",gdone.Status=="Committed"&&gdone.Snapshot!.Phase=="Completed"&&save.Aggregate.Read().TotalExperience==920&&save.Aggregate.Read().GenericRoot!.Transaction.After.GuideVisits.Length==1);
     Check("production adapter cannot replay retired Submit display",wire.GuideReplaySuppressed()&&save.Aggregate.Read().TotalExperience==920);

    }
    using(var resumed=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token))
    {
     Check("same listener reconnect retains exactly one Guide visit and650 reward",save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1206).Phase==XinWuLin.GenericNewQuest.QuestPhase.Completed&&save.Aggregate.Read().GenericRoot!.Transaction.After.GuideVisits.Length==1&&save.Aggregate.Read().TotalExperience==920);
     var completed=await resumed.InspectGuide(startup.GuideBinding!.Get(1206).Verifier,startup.GuideBinding.Identity,cancel.Token);
     Check("completed Guide reconnect offers no new Submit",completed.Status=="Snapshot"&&completed.Snapshot!.Phase=="Completed"&&completed.Capability is null&&save.Aggregate.Read().TotalExperience==920);
    }
   }
   finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
  }
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_PRODUCTION_CLIENT_ADAPTER_REAL_HOST_TCP_GUIDE1206");
 }
 sealed class Wire:IDisposable
 {
  readonly Queue<NewGuide1206Request> guideOutbound=[];NewGuide1206ClientCoordinator guideAdapter=null!;NewSourceTaskFormSnapshot? guideSubmitDisplay;
  Task<Packet?>? pendingRead;long nextAttackAt;NewConfiguredWorldCatalog nav=null!;long reviveSequence;long attackSequence,poseRevision,poseCombat,combatRevision;readonly Dictionary<uint,NewConfiguredAll31HealthRow> health=[];readonly Dictionary<long,NewConfiguredAll31AttackResult> attacks=[];readonly Dictionary<long,NewKillTaskReply> kills=[];readonly Dictionary<long,NewGuide1206Reply> guideReplies=[];
  readonly TcpClient client;readonly NetworkStream stream;readonly string binding;long sequence,manualSequence;readonly Dictionary<long,NewManualLevelReply> manualReplies=[];long poseWorld=-1;bool fullPose;public bool HasDefaultBindingField;public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;readonly Dictionary<uint,NewConfiguredEntityState> entities=[];readonly Dictionary<long,NewTalkFamilyReply> replies=[];
  Wire(TcpClient c,string b){client=c;stream=c.GetStream();binding=b;}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npc,string policy,string binding,string normalIdentity,CancellationToken ct,bool negotiate=true)
  {
   var client=new TcpClient(){NoDelay=true};await client.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(client,binding);w.nav=catalog;
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npc.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=negotiate?normalIdentity:null},ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);w.guideAdapter=new(()=>new(w,1,w.Life!.Scope.CharacterId,w.Life.Scope.ConnectionGeneration,w.Position!,w.fullPose&&w.Life.Hp>0),id=>w.entities.GetValueOrDefault(id),w.guideOutbound.Enqueue);w.guideAdapter.Bind(clientBinding,true,normalIdentity);return w;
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
     case NewConfiguredOrdinaryPoseProtocol.State:var pose=Read<NewOrdinaryMonsterPosePage>(p);if(pose.Page==pose.Pages-1){poseWorld=pose.WorldRevision;poseRevision=pose.PoseRevision;poseCombat=pose.CombatRevision;fullPose=true;}break;
     case NewConfiguredAll31CombatProtocol.HealthPage:var hp=Read<NewConfiguredAll31HealthPage>(p);if(hp.Page==0)health.Clear();foreach(var h in hp.Rows)health[h.EntityId]=h;combatRevision=hp.CombatRevision;break;
     case NewConfiguredAll31CombatProtocol.Result:var ar=Read<NewConfiguredAll31AttackResult>(p);attacks[ar.RequestSequence]=ar;Console.WriteLine($"ATTACK {ar.RequestSequence} {ar.Code}");break;
     case NewConfiguredGuide1206.Reply:var gr=NewConfiguredGuide1206.DecodeReply(p.Payload);guideReplies[gr.RequestId]=gr;guideAdapter.Receive(gr);Console.WriteLine($"GUIDE {gr.RequestId} {gr.Status} {gr.Code}");break;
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
  public Task<NewTalkFamilyReply> Inspect(NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Inspect,new(1204,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewTalkFamilyReply> Execute(NewTalkFamilyReply reply,CancellationToken ct)=>Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Execute,reply.Scope!,reply.Capability!.Action,reply.Capability.Token),ct);
  public Task<NewTalkFamilyReply> Acknowledge(NewTalkFamilyReply reply,CancellationToken ct){var p=reply.Page!;return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Acknowledge,reply.Scope!,"Talk",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce),ct);}
  async Task<NewGuide1206Reply> SendGuide(NewGuide1206Request r,CancellationToken ct){await FrameCodec.WriteJsonAsync(stream,NewConfiguredGuide1206.Request,r,ct);await Until(()=>guideReplies.ContainsKey(r.RequestId),ct);return guideReplies[r.RequestId];}
  async Task<NewGuide1206Reply> DrainGuide(CancellationToken ct){NewGuide1206Reply? last=null;while(guideOutbound.TryDequeue(out var r)){Check("production adapter emitted strict Guide wire request",NewConfiguredGuide1206.RequestShape(r));last=await SendGuide(r,ct);}return last??throw new Exception("adapter emitted no request");}
  public Task<NewGuide1206Reply> InspectGuide(NewTalkFamilyNpc n,string identity,CancellationToken ct){Check("paired adapter identity",identity==clientBinding.Identity);guideAdapter.Activate(1206,entities[(uint)n.Identity.EntityId]);return DrainGuide(ct);}
  public Task<NewGuide1206Reply> ExecuteGuide(NewGuide1206Reply r,string identity,CancellationToken ct){var display=guideAdapter.Current??throw new Exception("adapter current required");var action=r.Capability!.Action=="Accept"?NewSourceTaskFormAction.Accept:NewSourceTaskFormAction.Submit;if(action==NewSourceTaskFormAction.Submit)guideSubmitDisplay=display;guideAdapter.Request(display,action);return DrainGuide(ct);}
  public Task<NewGuide1206Reply> AckGuide(NewGuide1206Reply r,string identity,CancellationToken ct,bool bad=false){if(bad)throw new Exception("no injected malformed ACK in adapter positive TCP");var shown=guideAdapter.Dialogue??throw new Exception("adapter source page required");Check("actual adapter source page matches actual Host page",shown.Page==r.Page);guideAdapter.Acknowledge(shown);return DrainGuide(ct);}
  public bool GuideReplaySuppressed(){if(guideSubmitDisplay is null)return false;int before=guideOutbound.Count;guideAdapter.Request(guideSubmitDisplay,NewSourceTaskFormAction.Submit);return guideOutbound.Count==before&&!guideAdapter.OutcomeUnknown;}
  async Task<NewKillTaskReply> SendKill(NewKillTaskRequest r,CancellationToken ct){await FrameCodec.WriteJsonAsync(stream,NewConfiguredKillTaskTransport.Request,r,ct);await Until(()=>kills.ContainsKey(r.RequestId),ct);return kills[r.RequestId];}
  public Task<NewKillTaskReply> InspectKill(NewKillTaskNpc n,string identity,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return SendKill(new(1,NewConfiguredKillTask.Mode,identity,1205,++sequence,NewKillTaskOperation.Inspect,new(1205,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewKillTaskReply> ExecuteKill(NewKillTaskReply r,string identity,CancellationToken ct)=>SendKill(new(1,NewConfiguredKillTask.Mode,identity,1205,++sequence,NewKillTaskOperation.Execute,r.Scope!,r.Capability!.Action,r.Capability.Token),ct);
  public async Task InvalidTalkInspectsPreserveKill(NewKillTaskReply valid,NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var row=entities[(uint)id.EntityId];var scope=new NewTalkFamilyScope(1204,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,row.Generation,id.SourceSha256,valid.Scope!.RootRevision,valid.Scope.RootSha256);var cases=new[]{scope with{QuestId=999999},scope with{RootRevision=scope.RootRevision-1},scope with{SpawnId=scope.SpawnId+1},scope with{Generation=scope.Generation+1}};foreach(var wrong in cases){var r=await Send(new(1,NewConfiguredTalkFamily.Mode,binding,wrong.QuestId,++sequence,NewTalkFamilyOperation.Inspect,wrong),ct);Check("invalid same-owner Talk Inspect rejected while Kill cap held",r.Status=="Rejected");}var replay=await Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,1,NewTalkFamilyOperation.Inspect,scope),ct);Check("replayed Talk Inspect rejected while Kill cap held",replay.Status=="Rejected");}
  async Task Revive(double x,double z,CancellationToken ct){var before=Life!;Check("natural death before real revive",before.Hp==0);fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,++reviveSequence,before.Scope,Position!.Revision,before.LifeSequence,before.HealthRevision,before.DeathNonce),ct);await Until(()=>Life!.LifeSequence>before.LifeSequence&&Life.Hp==100&&Position!.MapEpoch>before.Scope.MapEpoch&&fullPose&&poseWorld==Position.Revision,ct);Check("actual revive entry complete and alive",Life!.Hp==100);await Move(x,z,ct);}
  public async Task Kill(uint id,double x,double z,CancellationToken ct){while(true){await Until(()=>Life!.Hp==0||Environment.TickCount64>=nextAttackAt,ct);if(Life!.Hp==0)await Revive(x,z,ct);await Until(()=>health.ContainsKey(id)&&poseWorld==Position!.Revision&&poseCombat==combatRevision,ct);var target=health[id];if(target.Hp==0)return;var p=Position!;long request=++attackSequence;await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,request,p.ClientMapId,p.MapEpoch,p.Revision,id,target.Generation,target.TargetRevision){RuntimePoseRevision=poseRevision},ct);await Until(()=>attacks.ContainsKey(request),ct);Check("actual attack committed",attacks[request].Code=="Committed");nextAttackAt=Environment.TickCount64+800;await Until(()=>health.TryGetValue(id,out var row)&&row.Hp==target.Hp-25&&poseCombat==combatRevision,ct);if(health[id].Hp==0)return;}}
  public void Dispose()=>client.Dispose();
 }
}
