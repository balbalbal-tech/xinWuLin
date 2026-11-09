using System.Text.Json;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31Combat;
internal static class NativeBagServer
{
 internal static async Task Run(string repository,string fresh,string maps,string portFile)
 {
  if(Directory.Exists(fresh)||File.Exists(portFile))throw new InvalidDataException("native_fresh_only");Directory.CreateDirectory(fresh);
  string config=Path.Combine(repository,"config/new-configured-world");
  var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repository,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  var factory=new NewMultiPartCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
  // Public fixture-only credential for the fresh disposable test directory, never a user credential.
  string credential=new string('a',64);string directoryPath=Path.Combine(fresh,"characters");
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(directoryPath,factory,credential))
  using(var stop=new CancellationTokenSource(TimeSpan.FromSeconds(90)))
  {
   var manager=directory.Authenticate(credential);var listing=directory.List(manager);
   var foreignFactory=new NewMultiPartCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,new string('0',64),startup);
   using(var unread=new MemoryStream())
   {
    bool rejected=false;try{_=await NewMultiPartLobbySelection.AcceptAsync(unread,directory,foreignFactory,stop.Token);}catch(InvalidDataException){rejected=true;}
    if(!rejected||unread.Position!=0||directory.List(manager).Revision!=0)throw new InvalidDataException("native_factory_preflight");
    Console.WriteLine("PASS gateway_rejects_foreign_factory_before_read_or_creation");
   }
   async Task DeniedPrelude(bool beforeAuthentication)
   {
    var probeListener=new TcpListener(IPAddress.Loopback,0);probeListener.Start();
    try
    {
     var accepting=probeListener.AcceptTcpClientAsync(stop.Token);using var requester=new TcpClient();await requester.ConnectAsync(IPAddress.Loopback,((IPEndPoint)probeListener.LocalEndpoint).Port,stop.Token);using var accepted=await accepting;
     var admission=NewMultiPartLobbySelection.AcceptAsync(accepted.GetStream(),directory,factory,stop.Token);
     bool duplicateDenied=false;try{_=await NewMultiPartLobbySelection.AcceptAsync(accepted.GetStream(),directory,factory,stop.Token);}catch(InvalidOperationException){duplicateDenied=true;}
     if(!duplicateDenied)throw new InvalidDataException("native_duplicate_lobby_reader");
     var request=beforeAuthentication?new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.List,SessionId:Guid.NewGuid().ToString("N"),DirectoryId:listing.DirectoryId):new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,1,NewCharacterLobbyOperation.Authenticate,Credential:new string('b',64));
     await FrameCodec.WriteJsonAsync(requester.GetStream(),NewOrdinaryCharacterLobbyProtocol.Request,request,stop.Token);var reply=await FrameCodec.ReadAsync(requester.GetStream(),stop.Token);
     if(reply?.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result||NewOrdinaryCharacterLobbyProtocol.DecodeResult(reply.Payload).Accepted||await admission is not null)throw new InvalidDataException("native_auth_negative");
     var after=directory.List(manager);if(after.DirectoryId!=listing.DirectoryId||after.Revision!=listing.Revision||!after.Rows.SequenceEqual(listing.Rows))throw new InvalidDataException("native_auth_mutated_directory");
     Console.WriteLine(beforeAuthentication?"PASS actual_gate_rejects_preauth_list":"PASS actual_gate_rejects_wrong_credential");
    }
    finally{probeListener.Stop();}
   }
   await DeniedPrelude(true);await DeniedPrelude(false);Console.WriteLine("PASS actual_gate_rejects_second_reader");
   var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
   try
   {
    using(var output=new StreamWriter(new FileStream(portFile,FileMode.CreateNew)))output.Write(JsonSerializer.Serialize(new{Port=((IPEndPoint)listener.LocalEndpoint).Port,Identity=MultiPartEquipmentSessionFactory.IdentitySha256}));
    using var socket=await listener.AcceptTcpClientAsync(stop.Token);using var stream=socket.GetStream();
    using var selected=await NewMultiPartLobbySelection.AcceptAsync(stream,directory,factory,stop.Token)??throw new InvalidDataException("native_lobby_not_selected");
    var save=selected.Game.WorldSave;var authorization=selected.Authorization;var row=authorization.Result.Character;
    Console.WriteLine("PASS actual_empty_directory_created_character_over_tcp");
    Console.WriteLine("PASS actual_directory_auth_and_select_over_tcp");
    var gate=new object();TrustedCombatContext live=new(row.CharacterId,0,save.Aggregate.Read().Position,true);MapJournal? journal=null;WorldCombatCore? core=null;
    MapJournal Enter()
    {
     var b=save.Aggregate.Read();var pos=b.Position with{Revision=b.Position.Revision+1,MapEpoch=b.Position.MapEpoch+1};live=new(row.CharacterId,save.ConnectionGeneration,pos,true);var geometry=new Geometry();
     journal=save.Aggregate.PrepareMapEntry(save.OwnerLease!,b,()=>live,geometry);var map=CombatMapRegistry.ForMap(save.Registry,(uint)pos.MapId);core=WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,row.CharacterId,journal,geometry);
     _=save.Aggregate.ClaimMultiPartTrainingWeapon(save.OwnerLease!,save.Aggregate.Read(),Guid.NewGuid().ToString("N"));return journal;
    }
    try
    {
     using var route=await MultiPartSelectedFrameRoute.AcceptSelectedAsync(stream,save,authorization,gate,Enter,()=>live,()=>true,stop.Token)??throw new InvalidDataException("native_join_rejected");
     int frames=0;while(await route.ProcessNextAsync(stop.Token)){if(++frames>16)throw new InvalidDataException("native_frame_budget");}
     var p=save.Aggregate.Read().MultiEquipment!;if(p.Locations[0]!="bag:0"||p.Instances.Length!=1||p.Moves?.Length!=2)throw new InvalidDataException("native_final_ownership");
     Console.WriteLine("PASS actual_native_clicks_committed_two_moves_one_instance");
    }
    finally{core?.Dispose();journal?.Dispose();}
   }
   finally{listener.Stop();}
  }
  using(var directory=NewOrdinaryCharacterDirectory.Open(directoryPath,factory))
  {var manager=directory.Authenticate(credential);var listing=directory.List(manager);using var game=directory.OpenGameplay(manager,directory.Select(manager,listing.Revision,listing.Rows[0].SlotId));var p=game.WorldSave.Aggregate.Read().MultiEquipment!;if(p.Locations[0]!="bag:0"||p.Moves?.Length!=2)throw new InvalidDataException("native_cold_reopen");Console.WriteLine("PASS actual_native_result_cold_reopen");}
  await NativeLobbyCreationChecks.Run(factory,fresh);
 }
 sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment _) => true;}
}
