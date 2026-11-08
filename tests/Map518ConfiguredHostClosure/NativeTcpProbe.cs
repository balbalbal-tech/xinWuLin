using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
internal static class NativeTcpProbe
{
 public static async Task Run(string root,string stage,uint mapId=1,bool mountHandoff=false)
 {
  int checks=0,rosterPages=0;void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
  string baseRoot="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108";
  using var receipt=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(stage,"client-identity.json")));var r=receipt.RootElement;
  Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"client/Business/New_ConfiguredWorldClientInputs.cs")))).ToLowerInvariant()==r.GetProperty("clientInputSourceSha256").GetString(),"current actual client input source receipt");
  var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;
  var c=original with{Maps=original.Maps.Where(m=>m.ClientMapId==mapId||m.ClientMapId==518).ToArray()};byte[] cfg=mountHandoff?File.ReadAllBytes(Path.Combine(stage,"maps.json")):JsonSerializer.SerializeToUtf8Bytes(c,NewConfiguredWorldContract.Json);
  Check(Convert.ToHexString(SHA256.HashData(cfg)).ToLowerInvariant()==r.GetProperty("configurationSha256").GetString(),"independent client/server configuration bytes");
  byte[] nav=File.ReadAllBytes(Path.Combine(baseRoot,"client/assets/maps/"+original.Maps.Single(m=>m.ClientMapId==mapId).ResourceName+"/navigation.json.gz"));
  Check(NewConfiguredJsonInput.NavigationIdentity(nav,true)==r.GetProperty("navigationIdentity").GetString(),"independent loaded navigation identity");
  var contract=NewConfiguredMapSourceContracts.Load(Path.Combine(root,"tests/Map518SourceContract/selection.json"));
  var selected=NewConfiguredWorldCatalog.CompileWithSourceContracts(cfg,_=>nav,contract);var legacy=NewConfiguredWorldCatalog.Compile(cfg,_=>nav);
  Check(selected.IdentitySha256==r.GetProperty("catalogIdentity").GetString()&&legacy.IdentitySha256==r.GetProperty("legacyIdentity").GetString(),"actual separate client startup identities");
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(baseRoot,"config/new-configured-world/population.packed.v1.json"));
  Check(population.IdentitySha256==r.GetProperty("populationIdentity").GetString(),"population negotiation identity");
  foreach(var (catalog,name) in new[]{(selected,"selected"),(legacy,"legacy")})
  {
   string saveRoot=Path.Combine(stage,name);using var save=new NewConfiguredWorldSave(saveRoot,catalog,mapId);
   var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>(),includeNewWorldGuides:false);
   using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
   // Reserve an OS-assigned local port briefly; Host binds its own actual loopback listener.
   var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
   Task host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,timeout.Token);
   try
   {
    byte[] before=File.ReadAllBytes(Path.Combine(saveRoot,NewConfiguredWorldSave.StateFile));var initial=save.Position;
    foreach(var bad in new[]{(Identity:catalog==selected?legacy.IdentitySha256:selected.IdentitySha256,Token:save.AccessToken),(Identity:catalog.IdentitySha256,Token:new string('x',64))})
    {
     using var socket=new TcpClient();await socket.ConnectAsync(IPAddress.Loopback,port,timeout.Token);var stream=socket.GetStream();
     await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",bad.Identity,bad.Token),timeout.Token);
     var packet=await FrameCodec.ReadAsync(stream,timeout.Token);Check(packet?.Opcode==NewConfiguredWorldContract.JoinResult,"actual Host rejection frame");
     var reply=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet!.Payload,NewConfiguredWorldContract.Json)!;
     Check(!reply.Accepted&&reply.Code=="profile_or_access_rejected"&&reply.Position is null,"actual Host rejects mismatched identity/credential");
     Check(save.Position==initial&&before.SequenceEqual(File.ReadAllBytes(Path.Combine(saveRoot,NewConfiguredWorldSave.StateFile))),"rejected handshake does not enter or mutate save");
    }
    using var valid=new TcpClient();await valid.ConnectAsync(IPAddress.Loopback,port,timeout.Token);var connection=valid.GetStream();
    string clientIdentity=r.GetProperty(name=="selected"?"catalogIdentity":"legacyIdentity").GetString()!;
    await FrameCodec.WriteJsonAsync(connection,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",clientIdentity,save.AccessToken),timeout.Token);
    var first=await FrameCodec.ReadAsync(connection,timeout.Token);Check(first?.Opcode==NewConfiguredWorldContract.JoinResult,"actual Host accepted frame");
    var joined=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(first!.Payload,NewConfiguredWorldContract.Json)!;
    Check(NewConfiguredWorldIdentityGate.MatchesResult(joined,clientIdentity),"client identity gate accepts actual authenticated Host result");
    Check(joined.Position!.ClientMapId==mapId&&joined.Position.MapEpoch==initial.MapEpoch+1&&joined.Position.Revision==initial.Revision+1,"actual authoritative native entry epoch");
    bool state=false;uint[]? advertisedMaps=null;
    for(int i=0;i<NewConfiguredWorldEntryProtocol.MaximumRosterPages+4&&!state;i++)
    {
     var packet=await FrameCodec.ReadAsync(connection,timeout.Token)??throw new Exception("unexpected EOF");
     if(packet.Opcode==NewConfiguredWorldContract.Roster)
     {
      var page=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload,NewConfiguredWorldContract.Json)!;rosterPages++;
      Check(page.MapEpoch==joined.Position.MapEpoch,"actual roster epoch");
      if(page.Page==0){advertisedMaps=page.PlayableMapIds.ToArray();Check(advertisedMaps.SequenceEqual(new uint[]{mapId})&&page.PopulationSha256==population.IdentitySha256,"roster excludes518 and negotiates population");}
      await FrameCodec.WriteJsonAsync(connection,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page),timeout.Token);
     }
     else if(packet.Opcode==NewConfiguredWorldContract.State){var current=JsonSerializer.Deserialize<NewConfiguredWorldState>(packet.Payload,NewConfiguredWorldContract.Json)!;Check(current.Position==joined.Position,"real post-roster state");state=true;}
     else throw new Exception("unexpected native frame "+packet.Opcode);
    }
    Check(state,"completed real roster acknowledgement and state");
    if(mountHandoff&&name=="selected")
    {
     string output=Path.Combine(stage,"host-mount-handoff.json");if(File.Exists(output))throw new Exception("fresh_handoff_required");
     File.WriteAllBytes(output,JsonSerializer.SerializeToUtf8Bytes(new{result=joined,playableMapIds=advertisedMaps??throw new Exception("roster_advertisement_missing"),navigationIdentity=r.GetProperty("navigationIdentity").GetString(),populationIdentity=population.IdentitySha256,source="actual-source-host-authenticated-tcp-after-roster-ack",entitiesMounted=false},NewConfiguredWorldContract.Json));
    }
    bool blocked=false;try{catalog.RequirePlayable(518);}catch(InvalidDataException){blocked=true;}Check(blocked,"518 remains unavailable");
   }
   finally{timeout.Cancel();await host;}
  }
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_ACTUAL_HOST_AUTHENTICATED_NATIVE_TCP",checks,rosterPages,profiles=new[]{"selected-source-contract","legacy-native"},authenticatedMapId=mapId,map1Authenticated=mapId==1,map518Opened=false,clientEngineMounted=false,credentialsLogged=false}));
 }
}
