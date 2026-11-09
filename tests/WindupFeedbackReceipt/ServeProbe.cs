using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
static class ServeProbe
{
 internal static async Task Run()
 {
  int checks=0;void Check(bool v,string text){if(!v)throw new Exception(text);checks++;}
  var root=Path.GetFullPath("tests/WindupFeedbackReceipt/runtime/serve-configured-3");Directory.CreateDirectory(root);
  var catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),"/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps",NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
  var population=NewConfiguredPopulationCatalog.Load(Path.GetFullPath("config/new-configured-world/population.packed.v1.json"));
  var policy=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;policy["enabled"]=true;
  string policyPath=Path.Combine(root,"enabled-field.json");File.WriteAllText(policyPath,policy.ToJsonString());
  var health=JsonNode.Parse(File.ReadAllText("config/new-configured-world/player-health.new.v2.json"))!;health["enabled"]=true;health["damageTiming"]=NewFieldPlayerHealthConfiguration.InterruptTiming;
  var healthConfig=NewFieldPlayerHealthConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(health));
  using var save=new NewConfiguredManualLevelWorldSave(Path.Combine(root,"save"),catalog,9,Path.GetFullPath("config/new-configured-world/quest1201-new-policy.v1.json"),Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"),population.IdentitySha256,new string('a',64),NewMapScopedFieldStartup.LoadFile(policyPath),healthConfig);
  save.ConfigurePlayerHealth(healthConfig);
  var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
  var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(25));var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,stop.Token);
  try
  {
   foreach(string? capability in new string?[]{"unknown",null,NewFieldWindupFeedback.Mode,null})
   {
    using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,port,stop.Token);var stream=client.GetStream();
    var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",catalog.IdentitySha256,File.ReadAllText(Path.Combine(root,"save",NewConfiguredManualLevelWorldSave.TokenFile)).Trim(),QuestPolicySha256:save.Policy.Sha256,CombatMode:NewConfiguredAll31CombatProtocol.Mode,CombatRegistrySha256:NewConfiguredAll31CombatProtocol.RegistrySha256,GuideMode:NewConfiguredGuide1203Protocol.Mode,GuidePolicyId:NewConfiguredGuide1203Protocol.PolicyId,ManualLevelMode:NewConfiguredManualLevelProtocol.Mode){FieldAiMode=NewConfiguredMapScopedFieldPresentation.Mode,FieldAiPolicyIdentity=save.MapScopedFieldConfiguration!.Identity,PlayerHealthMode=NewConfiguredMapOwnedPlayerHealthProtocol.Mode,PlayerHealthTransferEnabled=true,WindupFeedbackMode=capability};
    await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,join,stop.Token);
    var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("join disconnected");Check(packet.Opcode==NewConfiguredWorldContract.JoinResult,"actual Serve returns join first");
    var result=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload,NewConfiguredWorldContract.Json)!;
    if(capability=="unknown")Check(!result.Accepted&&result.Code=="windup_feedback_not_supported"&&result.WindupFeedbackMode is null,"unknown capability explicitly rejected");
    else{Check(result.Accepted,"actual authorized field join accepted: "+result.Code);Check(result.WindupFeedbackMode==capability,"exact negotiated echo or absent legacy field");
     for(;;){var rosterPacket=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("roster disconnected");Check(rosterPacket.Opcode==NewConfiguredWorldContract.Roster,"real stop-and-wait roster");var roster=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(rosterPacket.Payload,NewConfiguredWorldContract.Json)!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(roster.MapEpoch,roster.Page),stop.Token);if(roster.Page==roster.Pages-1)break;}
     var pos=result.Position!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,1,pos.ClientMapId,pos.MapEpoch,pos.Revision,0,1,1),stop.Token);
     for(int packets=0;;packets++){if(packets>200)throw new Exception("result packet budget");var reply=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("attack disconnected");if(reply.Opcode!=NewConfiguredAll31CombatProtocol.Result)continue;using var body=JsonDocument.Parse(reply.Payload);Check(!body.RootElement.TryGetProperty("windupFeedback",out _),"actual rejected attack wire omits extension");var rejected=JsonSerializer.Deserialize<NewConfiguredAll31AttackResult>(reply.Payload,NewConfiguredWorldContract.Json)!;Check(rejected.Code.StartsWith("Rejected:"),"real invalid target safely rejected");break;}
}
   }
  }
  finally{stop.Cancel();await host;}
  Console.WriteLine($"PASS {checks} real Loopback TCP Serve negotiation checks; no TLS and no client Main");
 }
}
