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
  string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();string directoryPath=Path.Combine(fresh,"characters");
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(directoryPath,factory,credential))
  using(var stop=new CancellationTokenSource(TimeSpan.FromSeconds(90)))
  {
   var manager=directory.Authenticate(credential);var listing=directory.List(manager);_=directory.ConfirmCreate(manager,directory.PrepareCreate(manager,listing.Revision,Guid.NewGuid(),"控件测试",1));listing=directory.List(manager);var row=listing.Rows[0];
   using var game=directory.OpenGameplay(manager,directory.Select(manager,listing.Revision,row.SlotId));var save=game.WorldSave;
   var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
   try
   {
    using(var output=new StreamWriter(new FileStream(portFile,FileMode.CreateNew)))output.Write(((IPEndPoint)listener.LocalEndpoint).Port);
    using var socket=await listener.AcceptTcpClientAsync(stop.Token);using var stream=socket.GetStream();
    var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,stream,listing,row);
    // Test-only bootstrap transports the real lobby selection result; it is not a login shortcut.
    await FrameCodec.WriteJsonAsync(stream,63127,new{Selection=authorization.Result,Identity=MultiPartEquipmentSessionFactory.IdentitySha256},stop.Token);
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
 }
 sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment _) => true;}
}
