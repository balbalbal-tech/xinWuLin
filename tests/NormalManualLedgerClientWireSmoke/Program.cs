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
    if(career==1){using var plain=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,cancel.Token,false);Check("unnegotiated ordinary response omits new field",!plain.HasDefaultBindingField&&plain.Join!.GenericTalkMode is null&&save.Aggregate.Read().GenericRoot is null);var legacy=await plain.Manual(NewManualLevelOperation.Read,cancel.Token);Check("unnegotiated legacy wire5 projection not physical schema",legacy.Accepted&&legacy.State!.StorageSchemaVersion==5&&legacy.State.StorageProfile==NewConfiguredManualLevelProtocol.StorageProfile&&legacy.State.UiContractId==NewConfiguredManualLevelProtocol.UiContractId&&save.Aggregate.StorageSchemaVersion==12);await plain.Move(q.Publisher.X,q.Publisher.Z,cancel.Token);Check("unnegotiated ordinary native movement remains usable",plain.Position!.X==q.Publisher.X&&save.Aggregate.Read().PlayerLife!.Hp==100);}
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
     var read=await wire.Manual(NewManualLevelOperation.Read,cancel.Token);var ledger=read.State!;
     Check("normal explicit physical12 profile UI contract",read.Accepted&&ledger.StorageSchemaVersion==NewConfiguredManualLevelProtocol.NormalStorageSchemaVersion&&ledger.StorageProfile==NewConfiguredManualLevelProtocol.NormalStorageProfile&&ledger.UiContractId==NewConfiguredManualLevelProtocol.NormalUiContractId&&ledger.TableSha256==NewConfiguredManualLevelProtocol.TableSha256);
     Check("actual earned70 spent0 available70 grade1 cost10",ledger.Earned==70&&ledger.Spent==0&&ledger.Available==70&&ledger.DerivedLevel==1&&ledger.CreationSeedLevel==1&&ledger.NextCost==10);
     var beforeUpgrade=save.Aggregate.Read();var sourceReceipt=beforeUpgrade.GenericRoot!.Transaction.After.Rewards.Single().ReceiptId;
     var opened=await wire.Manual(NewManualLevelOperation.Open,cancel.Token);Check("normal Open grants exact capability no write",opened.Accepted&&opened.Prompt is not null&&save.Aggregate.Read().AggregateSha256==beforeUpgrade.AggregateSha256);
     var upgrade=await wire.Manual(NewManualLevelOperation.Confirm,cancel.Token,opened.Prompt!.Capability);var afterUpgrade=save.Aggregate.Read();
     Check("normal Confirm one grade one debit receipt",upgrade.Accepted&&upgrade.Code=="committed"&&upgrade.Receipt is not null&&upgrade.Receipt.FromLevel==1&&upgrade.Receipt.ToLevel==2&&upgrade.Receipt.Cost==10&&upgrade.State!.DerivedLevel==2&&upgrade.State.Earned==70&&upgrade.State.Spent==10&&upgrade.State.Available==60&&afterUpgrade.StoreRevision==beforeUpgrade.StoreRevision+1);
     Check("grade debit preserves HP creation source reward and inventory",afterUpgrade.PlayerLife==beforeUpgrade.PlayerLife&&JsonSerializer.Serialize(afterUpgrade.Quest.Genesis)==JsonSerializer.Serialize(beforeUpgrade.Quest.Genesis)&&afterUpgrade.Inventory.SequenceEqual(beforeUpgrade.Inventory)&&afterUpgrade.GenericRoot!.Transaction.After.Rewards.Single().ReceiptId==sourceReceipt&&JsonSerializer.Serialize(afterUpgrade.GenericRoot)==JsonSerializer.Serialize(beforeUpgrade.GenericRoot));
     Check("actual viewmodel and client refuse repeated confirm",wire.RefusesRepeatConfirm()&&save.Aggregate.Read().AggregateSha256==afterUpgrade.AggregateSha256);
     var taskAfterDebit=await wire.Inspect(q.Verifier,cancel.Token);Check("task earned and available remain distinct after debit",taskAfterDebit.Snapshot is {GenericExperience:70,RootExperience:60,Level:2,Phase:"Completed"}&&taskAfterDebit.Capability is null);
     var finalRead=await wire.Manual(NewManualLevelOperation.Read,cancel.Token);Check("normal Read reports persisted grade2 available60",finalRead.Accepted&&finalRead.State!.DerivedLevel==2&&finalRead.State.Available==60&&finalRead.State.Scope.AggregateSha256==afterUpgrade.AggregateSha256);Check("actual normal client four replies and duplicate guards",wire.ClientAccepted==4&&wire.ClientDuplicates==4&&wire.ActualReceiptVisible);wire.CheckStrictIdentities(finalRead);

    }
    using var rejoined=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,cancel.Token);Check("real reconnect restores one receipt",save.Aggregate.Read().TotalExperience==70&&save.Aggregate.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==1204).Phase.ToString()=="Completed"&&rejoined.Life!.Hp==100&&save.Aggregate.Read().DerivedLevel==2&&save.Aggregate.Read().SpentExperience==10);var resumedLedger=await rejoined.Manual(NewManualLevelOperation.Read,cancel.Token);Check("reconnect normal ledger identity and debit remain",resumedLedger.Accepted&&resumedLedger.State!.StorageSchemaVersion==12&&resumedLedger.State.UiContractId==NewConfiguredManualLevelProtocol.NormalUiContractId&&resumedLedger.State.Earned==70&&resumedLedger.State.Available==60&&resumedLedger.State.DerivedLevel==2);
   }
   finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
  }
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_NORMAL_CLIENT_STATE_VIEWMODEL_AND_HOST_TCP_LEDGER");
 }
 sealed class Wire:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;readonly string binding;readonly NewConfiguredManualLevelClientState manualClient=new();readonly NewManualLevelViewModel manualView=new();NewManualLevelRequest? uiRequest;bool negotiated;public int ClientAccepted,ClientDuplicates;public bool ActualReceiptVisible;long sequence;readonly Dictionary<long,NewManualLevelReply> manualReplies=[];long poseWorld=-1;bool fullPose;public bool HasDefaultBindingField;public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;readonly Dictionary<uint,NewConfiguredEntityState> entities=[];readonly Dictionary<long,NewTalkFamilyReply> replies=[];
  Wire(TcpClient c,string b){client=c;stream=c.GetStream();binding=b;}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npc,string policy,string binding,CancellationToken ct,bool negotiate=true)
  {
   var client=new TcpClient(){NoDelay=true};await client.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(client,binding);
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npc.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=negotiate?binding:null},ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);w.negotiated=negotiate;if(negotiate)w.manualClient.AuthenticateNormalGeneric(w.Context);else w.manualClient.Authenticate(w.Context);w.manualView.ResetAuthenticatedSession(1,negotiate);return w;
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
     case NewConfiguredManualLevelProtocol.State:
     case NewConfiguredManualLevelProtocol.Reply:var manual=Read<NewManualLevelReply>(p);var delivered=manualClient.Receive(p.Opcode,manual,Context);if(delivered.Kind=="Fatal")throw new Exception("actual client fatal:"+delivered.Code);if(manual.Accepted){ClientAccepted++;if(manualClient.Receive(p.Opcode,manual,Context).Kind!="Ignored")throw new Exception("actual duplicate admitted");ClientDuplicates++;}if(delivered.Snapshot is{} shown){manualView.Show(shown,intent=>uiRequest=manualClient.Confirm(Context,intent),delivered.Receipt);if(delivered.Receipt is not null)ActualReceiptVisible=manualView.ReceiptText.Contains("1→2")&&manualView.ReceiptText.Contains("10");}manualReplies[manual.RequestId]=manual;Console.WriteLine($"MANUAL {manual.RequestId} {manual.Accepted} {manual.Code}");break;
     case NewConfiguredTalkFamily.Reply:var reply=NewConfiguredTalkFamily.DecodeReply(p.Payload);replies[reply.RequestId]=reply;Console.WriteLine($"QUEST {reply.RequestId} {reply.Status} {reply.Code}");break;
     case NewConfiguredWorldContract.Rejected:throw new Exception("host reject:"+Read<NewConfiguredWorldRejected>(p).Code);
    }
   }
  }
  public async Task Move(double x,double z,CancellationToken ct){var p=Position!;if(Math.Abs(p.X-x)<.01&&Math.Abs(p.Z-z)<.01)return;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Math.Abs(Position.X-x)<.01&&Math.Abs(Position.Z-z)<.01&&poseWorld==Position.Revision,ct);}
  NewManualClientContext Context=>new(1,Life!.Scope.ConnectionGeneration,Position!.ClientMapId,Position.MapEpoch,Position.Revision);
  public bool RefusesRepeatConfirm()=>!manualView.TryConfirm(manualView.Generation)&&!manualClient.ConfirmPending;
  public async Task<NewManualLevelReply> Manual(NewManualLevelOperation operation,CancellationToken ct,Guid capability=default)
  {
   NewManualLevelRequest? request=null;
   if(operation==NewManualLevelOperation.Read)request=manualClient.Read(Context);
   else if(operation==NewManualLevelOperation.Open)request=manualClient.Open(Context);
   else if(operation==NewManualLevelOperation.Confirm){if(!manualView.TryConfirm(manualView.Generation))throw new Exception("actual viewmodel refused confirm");request=uiRequest;uiRequest=null;if(request?.Capability!=capability)throw new Exception("actual exact prompt capability");}
   if(request is null)throw new Exception("actual client did not issue:"+operation);
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredManualLevelProtocol.Action,request,ct);await Until(()=>manualReplies.ContainsKey(request.RequestId),ct);return manualReplies[request.RequestId];
  }
  public void CheckStrictIdentities(NewManualLevelReply actual)
  {
   foreach(var wrong in new[]{actual.State! with{StorageSchemaVersion=5},actual.State! with{StorageProfile=NewConfiguredManualLevelProtocol.StorageProfile},actual.State! with{UiContractId=NewConfiguredManualLevelProtocol.UiContractId}})
   {
    var client=new NewConfiguredManualLevelClientState();client.AuthenticateNormalGeneric(Context);var issued=client.Read(Context)!;bool rejected=false;
    try{client.Receive(NewConfiguredManualLevelProtocol.State,actual with{RequestId=issued.RequestId,State=wrong},Context);}catch(InvalidDataException){rejected=client.Faulted;}
    Check("actual normal client strictly rejects altered ledger identity",rejected);
   }
  }

  public async Task Travel(uint target,CancellationToken ct){var p=Position!;fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(p.MapEpoch,p.Revision,$"NEW-guide:{p.ClientMapId}:{target}"),ct);await Until(()=>Position!.ClientMapId==target&&Position.MapEpoch>p.MapEpoch&&fullPose&&Life!.Scope.MapEpoch==Position.MapEpoch,ct);}
  async Task<NewTalkFamilyReply> Send(NewTalkFamilyRequest request,CancellationToken ct){await FrameCodec.WriteJsonAsync(stream,NewConfiguredTalkFamily.Request,request,ct);await Until(()=>replies.ContainsKey(request.RequestId),ct);return replies[request.RequestId];}
  public Task<NewTalkFamilyReply> Inspect(NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Inspect,new(1204,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewTalkFamilyReply> Execute(NewTalkFamilyReply reply,CancellationToken ct)=>Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Execute,reply.Scope!,reply.Capability!.Action,reply.Capability.Token),ct);
  public Task<NewTalkFamilyReply> Acknowledge(NewTalkFamilyReply reply,CancellationToken ct){var p=reply.Page!;return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Acknowledge,reply.Scope!,"Talk",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce),ct);}
  public void Dispose()=>client.Dispose();
 }
}
