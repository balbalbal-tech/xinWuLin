using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared.ConfiguredWorld;
internal static class NativeCombinedServer
{
 internal static async Task Run(string repo,string baseline,string fresh,string maps,string portFile)
 {
  if(Directory.Exists(fresh)||File.Exists(portFile))throw new IOException("fresh_native_combined_required");Directory.CreateDirectory(fresh);
  string config=Path.Combine(baseline,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(baseline,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  var factory=new NewCombinedCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json"));
  string directoryPath=Path.Combine(fresh,"characters"),credential=new('a',64); // Public disposable fixture only.
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(90));
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(directoryPath,factory,credential))
  {var owner=directory.Authenticate(credential);if(directory.List(owner).Rows.Length!=0)throw new Exception("fresh_directory_not_empty");}
  using(var directory=NewOrdinaryCharacterDirectory.Open(directoryPath,factory))
  {
   using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
   string readyFile=portFile+".ready";
   using(var output=new StreamWriter(new FileStream(readyFile,FileMode.CreateNew)))output.Write(JsonSerializer.Serialize(new{Port=((IPEndPoint)listener.LocalEndpoint).Port,Identity=CombinedSelectedFrameRoute.IdentitySha256}));
   File.Move(readyFile,portFile,false); // Publish only a complete endpoint; existence is the probe readiness signal.
   using var socket=await listener.AcceptTcpClientAsync(stop.Token);using var stream=socket.GetStream();
   using var selected=await NewCombinedLobbySelection.AcceptAsync(stream,directory,factory,stop.Token)??throw new Exception("native_combined_selection_missing");
   var save=selected.Game.WorldSave;var before=save.Aggregate.Read();if(before.MultiEquipment!.Instance is not null)throw new Exception("ui_weapon_was_pregranted");Console.WriteLine("PASS actual_tcp_creation_enters_with_no_pregranted_item");var p=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};
   using var route=await CombinedSelectedFrameRoute.AcceptSelectedAsync(stream,save,selected.Authorization,new object(),catalog,population,()=>p,()=>true,stop.Token)??throw new Exception("native_combined_join_missing");
   int frames=0;while(await route.ProcessNextAsync(stop.Token))if(++frames>16)throw new Exception("native_frame_budget");
   var final=save.Aggregate.Read();if(final.MultiEquipment!.Locations[0]!="bag:0"||final.MultiEquipment.Moves?.Length!=2||final.MultiEquipment.Instances.Length!=1||final.TotalExperience!=before.TotalExperience||XinWuLin.GenericNewQuest.Policy.Hash(final.ReviewedGuides1267)!=XinWuLin.GenericNewQuest.Policy.Hash(before.ReviewedGuides1267))throw new Exception("native_combined_conservation");
   Console.WriteLine("PASS actual_godot_claim_confirm_and_two_moves_preserve_quests_xp");
   var projected=CombinedEquipmentService.View(final);if(projected.InstanceId!=final.MultiEquipment!.Instance!.InstanceId)throw new Exception("source_projection_identity");
   Console.WriteLine("PASS real_owned_source_projection");
   foreach(var bad in new[]{final.MultiEquipment.Instance with{SourceRowSha256=new string('0',64)},final.MultiEquipment.Instance with{CharacterId="foreign"},final.MultiEquipment.Instance with{InstanceId=new string('0',64)}})
   {
    bool rejected=false;try{_=CombinedEquipmentService.View(final with{MultiEquipment=final.MultiEquipment with{Instance=bad}});}catch(InvalidDataException){rejected=true;}
    if(!rejected)throw new Exception("source_projection_corruption_accepted");Console.WriteLine("PASS corrupt_source_owner_instance_projection_rejected");
   }

  }
  using(var directory=NewOrdinaryCharacterDirectory.Open(directoryPath,factory))
  {
   var owner=directory.Authenticate(credential);var list=directory.List(owner);using var game=directory.OpenGameplay(owner,directory.Select(owner,list.Revision,list.Rows[0].SlotId));var p=game.WorldSave.Aggregate.Read().MultiEquipment!;
   if(p.Moves?.Length!=2||p.Locations[0]!="bag:0")throw new Exception("native_combined_cold_reopen");Console.WriteLine("PASS actual_godot_move_result_cold_reopen");
  }
 }
}
