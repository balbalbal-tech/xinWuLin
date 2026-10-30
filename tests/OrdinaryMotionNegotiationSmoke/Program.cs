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
  using var save=new NewConfiguredManualLevelWorldSave(fresh,catalog,1,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(1));
  using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(150));var ct=cancel.Token;var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
  var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,ct,npcs,false,false);string token=File.ReadAllText(Path.Combine(fresh,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
  try
  {
   var before=save.Aggregate.Read();string root=before.AggregateSha256;long revision=before.StoreRevision;
   foreach(string mode in new[]{"",NewConfiguredOrdinaryMotionTransport.Mode.ToUpperInvariant(),NewConfiguredOrdinaryMotionTransport.Mode+" "})
   {
    using var client=new TcpClient(){NoDelay=true};await client.ConnectAsync(IPAddress.Loopback,port,ct);var stream=client.GetStream();
    var request=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npcs.IdentitySha256,save.Policy.Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=startup.Identity,OrdinaryMotionMode=mode};
    await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,request,ct);var packet=await FrameCodec.ReadAsync(stream,ct)??throw new Exception("missing rejection");
    Check("only JoinResult on unsupported optional mode",packet.Opcode==NewConfiguredWorldContract.JoinResult);
    var result=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload,NewConfiguredWorldContract.Json)!;
    Check("exact mode refusal before scope creation",!result.Accepted&&result.Code=="ordinary_motion_not_supported"&&result.OrdinaryMotionMode is null&&result.Position is null);
    var eof=await FrameCodec.ReadAsync(stream,ct);Check("rejected connection closed without lifecycle or roster",eof is null);
    var after=save.Aggregate.Read();Check("rejected handshake no root/HP/XP/generic mutation",after.StoreRevision==revision&&after.AggregateSha256==root&&after.PlayerLife!.Hp==100&&after.TotalExperience==0&&after.GenericRoot is null);
   }
  }
  finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_MOTION_NEGOTIATION_NO_MUTATION");
 }
}
