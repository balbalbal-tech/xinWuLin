using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
static class PresentationTcpProbe
{
 internal static async Task Run()
 {
  int checks=0;void Check(bool v,string text){if(!v)throw new Exception(text);checks++;}
  var root=Path.GetFullPath("tests/WindupPresentationIntegration/runtime/presentation-tcp-1");Directory.CreateDirectory(root);
  var catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),"/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps",NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
  var population=NewConfiguredPopulationCatalog.Load(Path.GetFullPath("config/new-configured-world/population.packed.v1.json"));
  var policy=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;policy["enabled"]=true;
  string policyPath=Path.Combine(root,"enabled-field.json");File.WriteAllText(policyPath,policy.ToJsonString());
  var health=JsonNode.Parse(File.ReadAllText("config/new-configured-world/player-health.new.v2.json"))!;health["enabled"]=true;health["damageTiming"]=NewFieldPlayerHealthConfiguration.InterruptTiming;
  foreach(bool negotiated in new[]{true,false})
  {
  var healthConfig=NewFieldPlayerHealthConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(health));
  using var save=new NewConfiguredManualLevelWorldSave(Path.Combine(root,negotiated?"enabled-save":"legacy-save"),catalog,9,Path.GetFullPath("config/new-configured-world/quest1201-new-policy.v1.json"),Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"),population.IdentitySha256,new string('a',64),NewMapScopedFieldStartup.LoadFile(policyPath),healthConfig);
  save.ConfigurePlayerHealth(healthConfig);
  var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
  var member=save.MapScopedFieldConfiguration!.RequireMap(9);var entry=catalog.Entry(9);
  var target=member.Actors.Values.Where(a=>a.Rule.Attack is not null).Select(a=>(Actor:a,Route:catalog.FindAuthoritativePath(9,entry.X,entry.Z,a.Identity.X,a.Identity.Z))).Where(a=>a.Route is not null).OrderBy(a=>Math.Sqrt(Math.Pow(a.Actor.Identity.X-entry.X,2)+Math.Pow(a.Actor.Identity.Z-entry.Z,2))).First();
  double distance=0,x=entry.X,z=entry.Z;foreach(var point in target.Route!){Check(catalog.ContainsSegment(9,x,z,point.X,point.Z),"route segment is authoritative native navigation");distance+=Math.Sqrt(Math.Pow(point.X-x,2)+Math.Pow(point.Z-z,2));x=point.X;z=point.Z;}Check(distance<30,"short real route, no teleports");
  Console.WriteLine(JsonSerializer.Serialize(new{kind="authoritative_route",negotiated,entity=target.Actor.Identity.EntityId,distance,from=new[]{entry.X,entry.Z},to=new[]{x,z}}));
  var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(30));var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,stop.Token);
  try
  {
   using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,port,stop.Token);var stream=client.GetStream();
   var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",catalog.IdentitySha256,File.ReadAllText(Path.Combine(root,negotiated?"enabled-save":"legacy-save",NewConfiguredManualLevelWorldSave.TokenFile)).Trim(),QuestPolicySha256:save.Policy.Sha256,CombatMode:NewConfiguredAll31CombatProtocol.Mode,CombatRegistrySha256:NewConfiguredAll31CombatProtocol.RegistrySha256,GuideMode:NewConfiguredGuide1203Protocol.Mode,GuidePolicyId:NewConfiguredGuide1203Protocol.PolicyId,ManualLevelMode:NewConfiguredManualLevelProtocol.Mode){FieldAiMode=NewConfiguredMapScopedFieldPresentation.Mode,FieldAiPolicyIdentity=save.MapScopedFieldConfiguration!.Identity,PlayerHealthMode=NewConfiguredMapOwnedPlayerHealthProtocol.Mode,PlayerHealthTransferEnabled=true,WindupPresentationMode=negotiated?NewFieldWindupPresentation.Mode:null,WindupFeedbackMode=negotiated?NewFieldWindupFeedback.Mode:null};
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,join,stop.Token);
   var jp=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("join EOF");var joined=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(jp.Payload,NewConfiguredWorldContract.Json)!;
   Check(joined.Accepted&&joined.WindupFeedbackMode==join.WindupFeedbackMode&&joined.WindupPresentationMode==join.WindupPresentationMode,"actual exact join negotiation");
   var position=joined.Position!;var roster=new List<NewConfiguredEntityState>();
   for(;;){var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("roster EOF");Check(packet.Opcode==NewConfiguredWorldContract.Roster,"actual roster opcode");var page=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload,NewConfiguredWorldContract.Json)!;roster.AddRange(page.Entities);await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page),stop.Token);if(page.Page==page.Pages-1)break;}
   var policyBytes=File.ReadAllBytes(policyPath);var clientBundle=Jianxia2.Client.Business.FieldAi.NewMapScopedFieldPolicyBundle.Parse(policyBytes,save.Registry);var clientMember=clientBundle.RequireMap(9);
   var registry=Jianxia2.Client.Business.NewAll31ClientMapRegistry.ForMapScopedFieldV4(save.Registry,NewConfiguredMapScopedFieldPresentation.Mode,clientMember);
   var state=new Jianxia2.Client.Business.NewAll31CombatClientState();var scope=new Jianxia2.Client.Business.NewAll31ClientScope(1,9,1000009,position.MapEpoch,position.Revision,joined.All31CombatInstanceId!);
   state.Bind(scope,registry,roster.Where(r=>registry.Candidates.ContainsKey(r.Entity.EntityId)).Select(r=>new Jianxia2.Client.Business.NewAll31InitialLife(r.Entity.EntityId,r.Generation,r.Alive)));
   var fieldScope=new NewFieldMapScopedScope(joined.FieldAiConnectionGeneration!.Value,9,1000009,position.MapEpoch,joined.All31CombatInstanceId!,clientMember.Identity);
   var assembler=new Jianxia2.Client.Business.FieldAi.NewFieldMapScopedSnapshotAssembler();assembler.Bind(1,fieldScope,clientMember,negotiated,negotiated?1:0);
   NewPlayerHealthState? player=null;NewFieldMapScopedBatch? batch=null;NewConfiguredAll31AttackResult? receipt=null;NewFieldWindupHitFeedback? notice=null;
   var clock=System.Diagnostics.Stopwatch.StartNew();double Now()=>clock.Elapsed.TotalMilliseconds;
   async Task Pump()
   {
    var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("session EOF");
    if(packet.Opcode==NewConfiguredWorldContract.State)position=JsonSerializer.Deserialize<NewConfiguredWorldState>(packet.Payload,NewConfiguredWorldContract.Json)!.Position;
    else if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage)
    {var page=JsonSerializer.Deserialize<NewConfiguredAll31HealthPage>(packet.Payload,NewConfiguredWorldContract.Json)!;if(state.AcceptHealth(scope,page)){assembler.ObserveHealth(1,fieldScope,state.Published.Values.Select(h=>new NewFieldMapScopedLife(h.EntityId,h.Generation,h.TargetRevision,h.Hp>0)).ToArray());notice=state.TakeWindupFeedback(player?.LifeSequence??0);}}
    else if(packet.Opcode==NewConfiguredPlayerHealthProtocol.StateReply){var message=JsonSerializer.Deserialize<NewPlayerHealthMessage>(packet.Payload,NewConfiguredWorldContract.Json)!;NewConfiguredMapOwnedPlayerHealthProtocol.Validate(message);player=message.State;}
    else if(packet.Opcode==NewConfiguredMapScopedFieldPresentation.FrameOpcode){using var json=JsonDocument.Parse(packet.Payload);Check(json.RootElement.TryGetProperty("windups",out _)==negotiated,"actual wire capability omission/presence");batch=assembler.Accept(1,fieldScope,position.Revision,packet.Payload,Now());}
    else if(packet.Opcode==NewConfiguredAll31CombatProtocol.Result)
    {receipt=JsonSerializer.Deserialize<NewConfiguredAll31AttackResult>(packet.Payload,NewConfiguredWorldContract.Json)!;using var json=JsonDocument.Parse(packet.Payload);Check(negotiated||!json.RootElement.TryGetProperty("windupFeedback",out _),"legacy positive wire omits extension");Check(state.AcceptResult(scope,receipt,negotiated,player?.LifeSequence??0),"actual TCP result accepted by production client state");}
    else if(packet.Opcode==NewConfiguredWorldContract.Rejected)throw new Exception("unexpected actual rejection: "+System.Text.Encoding.UTF8.GetString(packet.Payload));
   }
   while(!state.Ready||player is null)await Pump();Check(player.Hp>0,"confirmed living player before commands");
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,x,z),stop.Token);
   long oldRevision=position.Revision;while(position.Revision<=oldRevision||Math.Abs(position.X-x)>.001||Math.Abs(position.Z-z)>.001)await Pump();Check(position.Revision>oldRevision,"real movement arrived with new world revision");
   async Task<NewFieldMapScopedBatch> Poll()
   {batch=null;var request=assembler.BeginPoll(1,fieldScope,position.Revision,Now())??throw new Exception("poll not admitted");await FrameCodec.WriteJsonAsync(stream,NewConfiguredMapScopedFieldPresentation.PollOpcode,request,stop.Token);while(batch is null)await Pump();return batch;}
   uint id=target.Actor.Identity.EntityId;
   async Task Attack(string? expected)
   {
    receipt=null;notice=null;var before=state.Published[id];Check(assembler.TryPose(1,fieldScope,id,before.Generation,before.TargetRevision,Now(),out long pose),"fresh actual full-frame pose admitted");
    var request=state.TryAttack(scope,id,position.Revision,true,player!.LifeSequence)??throw new Exception("client attack not admitted");await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,request with{RuntimePoseRevision=pose},stop.Token);
    while(receipt is null||!state.Ready)await Pump();Check(receipt.Code=="Committed"&&state.Published[id].Hp==before.Hp-25,"actual positive Core hit and complete HP closure");
    Check((notice?.Outcome)==(negotiated?expected:null),"expected exact notice only after full actual HP");Check(receipt.WindupFeedback==notice,"actual result extension matches consumed notice");
    Console.WriteLine(JsonSerializer.Serialize(new{kind="positive_tcp_receipt",negotiated,expected,hp=state.Published[id].Hp,feedback=receipt.WindupFeedback,worldRevision=position.Revision}));
   }
   await Poll();await Attack(null);
   // First cast is shorter than the player cooldown. Observe it without attacking;
   // act only on the next actual cue, then on the protected following cue.
   int seen=0;long lastCue=0;
   while(seen<3)
   {
    await Task.Delay(35,stop.Token);var frame=await Poll();var cue=frame.Cues.LastOrDefault(c=>c.EntityId==id&&c.Sequence>lastCue);if(cue is null)continue;lastCue=cue.Sequence;seen++;
    if(negotiated){var fact=frame.Windups!.Single(w=>w.EntityId==id);Check(fact.StartCueSequence==cue.Sequence&&fact.PlayerLife==player!.LifeSequence&&fact.TargetRevision==state.Published[id].TargetRevision,"actual start identity bound to successful cue");}
    if(seen==2){await Attack("Interrupted");var cancelled=await Poll();Check(!negotiated||cancelled.Windups!.All(w=>w.EntityId!=id),"actual interrupted intent absent from successful complete frame");}
    else if(seen==3){long intent=negotiated?frame.Windups!.Single(w=>w.EntityId==id).IntentId:0;await Attack("Protected");var kept=await Poll();Check(!negotiated||kept.Windups!.Any(w=>w.EntityId==id&&w.IntentId==intent&&w.StartCueSequence==cue.Sequence&&w.TargetRevision==state.Published[id].TargetRevision),"actual protected same intent persists at updated HP revision");}
   }
   Check(state.Published[id].Hp==25&&state.TakeWindupFeedback(player!.LifeSequence) is null,"no duplicate display and three actual damage commits");
  }
  finally{stop.Cancel();await host;}
  }
  Console.WriteLine($"PASS_WINDUP_TCP {checks} real Core/session/wire/client full-frame and health closure checks; not TLS, Main or Actor combined");
 }
}
