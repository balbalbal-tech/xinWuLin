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
  string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);var npcs=startup.NpcSource;
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
  var travel=new NewConfiguredWorldTravel(catalog,portals,true);var q=startup.Binding.Get(1204);
  foreach(int career in new[]{1,2})
  {
   string dir=Path.Combine(fresh,"career"+career);using var save=new NewConfiguredManualLevelWorldSave(dir,catalog,1,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(career));
   using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(90));var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
   var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,cancel.Token,npcs,false,false);string token=File.ReadAllText(Path.Combine(dir,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
   try
   {
    if(career==1){using var plain=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,cancel.Token,false);Check("unnegotiated ordinary response omits new field",!plain.HasDefaultBindingField&&plain.Join!.GenericTalkMode is null&&save.Aggregate.Read().GenericRoot is null);await plain.Move(q.Publisher.X,q.Publisher.Z,cancel.Token);Check("unnegotiated ordinary native movement remains usable",plain.Position!.X==q.Publisher.X&&save.Aggregate.Read().PlayerLife!.Hp==100);}
    using(var wire=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,cancel.Token))
    {
     Check("normal handshake no old mode career"+career,wire.Join!.GenericTalkMode is null&&wire.Join.DefaultGenericBindingIdentity==startup.Binding.Identity&&wire.Life!.Hp==100);
     await wire.Move(q.Publisher.X,q.Publisher.Z,cancel.Token);var accept=await wire.Inspect(q.Publisher,cancel.Token);
     if(career==1){Check("default Career1 source eligibility rejected",accept.Status=="Rejected"&&save.Aggregate.Read().Quest.Genesis.CareerEnum==1&&save.Aggregate.Read().TotalExperience==0);continue;}
     Check("real publisher Accept cap",accept.Capability?.Action=="Accept");var accepted=await wire.Execute(accept,cancel.Token);Check("same root accepted no XP",accepted.Status=="Committed"&&accepted.Snapshot!.Phase=="Active"&&accepted.Snapshot.RootExperience==0);
     var epoch=wire.Position!.MapEpoch;var guide=catalog.Entry(1);await wire.Move(guide.X,guide.Z,cancel.Token);await wire.Travel(25,cancel.Token);Check("active quest survives real map25 entry same connection",wire.Position!.ClientMapId==25&&save.Aggregate.Read().GenericRoot!.Transaction.Kind=="Accept");await wire.Travel(1,cancel.Token);Check("real return entry no duplicate Attach RootResume",wire.Position!.MapEpoch==epoch+2&&save.Aggregate.Read().GenericRoot!.Transaction.Kind=="Accept");
     await wire.Move(q.Verifier.X,q.Verifier.Z,cancel.Token);var talk=await wire.Inspect(q.Verifier,cancel.Token);Check("source verifier Talk cap",talk.Capability?.Action=="Talk");var page=await wire.Execute(talk,cancel.Token);Check("original source page delivered not credited",page.Status=="Page"&&page.Page!.GroupId==1204200&&save.Aggregate.Read().TotalExperience==0);
     while(page.Status=="Page")page=await wire.Acknowledge(page,cancel.Token);
     Check("exact final page ACK ready without reward",page.Status=="Committed"&&page.Snapshot!.Phase=="Ready"&&page.Snapshot.RootExperience==0);
     var submit=await wire.Inspect(q.Verifier,cancel.Token);Check("source Submit cap",submit.Capability?.Action=="Submit");var done=await wire.Execute(submit,cancel.Token);Check("single source70XP reward receipt",done.Status=="Committed"&&done.Snapshot!.Phase=="Completed"&&done.Snapshot.RootExperience==70&&done.Snapshot.RewardReceiptId.Length==64);
     var duplicate=await wire.Execute(submit,cancel.Token);Check("old Submit cap rejected no double reward",duplicate.Status=="Rejected"&&save.Aggregate.Read().TotalExperience==70&&save.Aggregate.Read().PlayerLife!.Hp==100);
    }
    using var rejoined=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,cancel.Token);Check("real reconnect restores one receipt",save.Aggregate.Read().TotalExperience==70&&save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1204).Phase.ToString()=="Completed"&&rejoined.Life!.Hp==100);
   }
   finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
  }
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_NORMAL_HOST_TCP_SOURCE1204_CAREER1_REJECT_CAREER2_FRESH_ONLY");
 }
 sealed class Wire:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;readonly string binding;long sequence;long poseWorld=-1;bool fullPose;public bool HasDefaultBindingField;public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;readonly Dictionary<uint,NewConfiguredEntityState> entities=[];readonly Dictionary<long,NewTalkFamilyReply> replies=[];
  Wire(TcpClient c,string b){client=c;stream=c.GetStream();binding=b;}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npc,string policy,string binding,CancellationToken ct,bool negotiate=true)
  {
   var client=new TcpClient(){NoDelay=true};await client.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(client,binding);
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npc.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=negotiate?binding:null},ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);return w;
  }
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("empty");
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    var p=await FrameCodec.ReadAsync(stream,ct)??throw new Exception("closed");switch(p.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:using(var doc=JsonDocument.Parse(p.Payload))HasDefaultBindingField=doc.RootElement.TryGetProperty("defaultGenericBindingIdentity",out _);Join=Read<NewConfiguredWorldJoinResult>(p);if(!Join.Accepted)throw new Exception(Join.Code);Position=Join.Position;break;
     case NewConfiguredWorldContract.Roster:var r=Read<NewConfiguredWorldRosterPage>(p);if(r.Page==0)entities.Clear();foreach(var e in r.Entities)entities[e.Entity.EntityId]=e;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page),ct);break;
     case NewConfiguredWorldContract.State:Position=Read<NewConfiguredWorldState>(p).Position;break;
     case NewConfiguredOrdinaryPoseProtocol.State:var pose=Read<NewOrdinaryMonsterPosePage>(p);if(pose.Page==pose.Pages-1){poseWorld=pose.WorldRevision;fullPose=true;}break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:Life=Read<NewOrdinaryPlayerLifeMessage>(p).State;break;
     case NewConfiguredTalkFamily.Reply:var reply=NewConfiguredTalkFamily.DecodeReply(p.Payload);replies[reply.RequestId]=reply;Console.WriteLine($"QUEST {reply.RequestId} {reply.Status} {reply.Code}");break;
     case NewConfiguredWorldContract.Rejected:throw new Exception("host reject:"+Read<NewConfiguredWorldRejected>(p).Code);
    }
   }
  }
  public async Task Move(double x,double z,CancellationToken ct){var p=Position!;if(Math.Abs(p.X-x)<.01&&Math.Abs(p.Z-z)<.01)return;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Math.Abs(Position.X-x)<.01&&Math.Abs(Position.Z-z)<.01&&poseWorld==Position.Revision,ct);}
  public async Task Travel(uint target,CancellationToken ct){var p=Position!;fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(p.MapEpoch,p.Revision,$"NEW-guide:{p.ClientMapId}:{target}"),ct);await Until(()=>Position!.ClientMapId==target&&Position.MapEpoch>p.MapEpoch&&fullPose&&Life!.Scope.MapEpoch==Position.MapEpoch,ct);}
  async Task<NewTalkFamilyReply> Send(NewTalkFamilyRequest request,CancellationToken ct){await FrameCodec.WriteJsonAsync(stream,NewConfiguredTalkFamily.Request,request,ct);await Until(()=>replies.ContainsKey(request.RequestId),ct);return replies[request.RequestId];}
  public Task<NewTalkFamilyReply> Inspect(NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Inspect,new(1204,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewTalkFamilyReply> Execute(NewTalkFamilyReply reply,CancellationToken ct)=>Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Execute,reply.Scope!,reply.Capability!.Action,reply.Capability.Token),ct);
  public Task<NewTalkFamilyReply> Acknowledge(NewTalkFamilyReply reply,CancellationToken ct){var p=reply.Page!;return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Acknowledge,reply.Scope!,"Talk",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce),ct);}
  public void Dispose()=>client.Dispose();
 }
}
