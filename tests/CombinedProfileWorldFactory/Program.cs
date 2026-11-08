using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
if(args.Length==6&&args[0]=="--native-rebind-lifetime-server"){await NativeRebindTaskServer.Run(args[1],args[2],args[3],args[4],args[5],4);return;}
if(args.Length==6&&args[0]=="--native-rebind-task-server"){await NativeRebindTaskServer.Run(args[1],args[2],args[3],args[4],args[5]);return;}
if(args.Length==5&&args[0]=="--rebind-level-earned"){ProfileBoundaryChecks.Run(args[1],args[2],args[3],args[4],true);return;}
if(args.Length==5&&args[0]=="--rebind-boundary"){ProfileBoundaryChecks.Run(args[1],args[2],args[3],args[4]);return;}
if(args.Length==6&&args[0]=="--native-combined-server"){await NativeCombinedServer.Run(args[1],args[2],args[3],args[4],args[5]);return;}
if(args.Length!=4)throw new ArgumentException("repo baseline fresh-root maps");
string repo=Path.GetFullPath(args[0]),config=Path.Combine(args[1],"config/new-configured-world"),root=Path.GetFullPath(args[2]);if(Directory.Exists(root))throw new IOException("fresh_only");Directory.CreateDirectory(root);
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}void Bad(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException or JsonException){Check(true,n);return;}throw new Exception("unexpected_accept_"+n);}
var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(args[1],"config/configured-world/maps.NEW168-170.v1.json"),args[3],NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
string policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json"),review=Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json");
var factory=new NewCombinedCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,review);
var old15=new NewMultiPartCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
var old14=new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
Check(factory.Identity!=old15.Identity&&factory.Identity!=old14.Identity&&CombinedProfileSessionIdentity.IdentitySha256!=MultiPartEquipmentSessionFactory.IdentitySha256,"distinct_profile_factory_and_root_session_identities");
foreach(int career in new[]{1,2,3})
{
 var creation=factory.CreatePolicy("组合角色"+career,career);string path=Path.Combine(root,"career"+career);var made=factory.Create(path,creation);
 Check(factory.Inspect(path,creation)==made,"real_factory_cold_inspect_career"+career);
 using(var game=factory.Open(path,creation))
 {
  var save=game.WorldSave;var s=save.Aggregate.Read();Check(save.Aggregate.IsCombinedGuideEquipmentProfile&&save.Aggregate.StorageSchemaVersion==16&&s.Quest.Genesis.CareerEnum==career&&s.TotalExperience==0&&s.DerivedLevel==1,"real_combined_world_genesis_career"+career);
  Check(s.Equipment is null&&s.MultiEquipment is{Revision:0}&&s.ReviewedGuides1267 is{Revision:0}&&s.GenericRoot is null,"independent_empty_namespaces_career"+career);
  Check(!save.Authorize(new string('f',64))&&save.OwnerLease is null,"wrong_root_credential_no_authority_career"+career);
 }
 var marker=File.ReadAllBytes(Path.Combine(path,NewConfiguredManualLevelWorldSave.Marker));Check(Encoding.UTF8.GetString(marker).Contains(CombinedProfileSessionIdentity.IdentitySha256),"world_marker_pins_combined_session_career"+career);
 Bad(()=>factory.Create(path,creation),"existing_root_not_overwritten_career"+career);
 Bad(()=>old15.Inspect(path,old15.CreatePolicy("组合角色"+career,1)),"old15_factory_rejects_combined_marker_career"+career);
 Check(File.ReadAllBytes(Path.Combine(path,NewConfiguredManualLevelWorldSave.Marker)).SequenceEqual(marker),"cross_profile_attempt_leaves_marker_unchanged_career"+career);
}
Bad(()=>factory.CreatePolicy("不支持",4),"combined_rejects_unknown_career");Bad(()=>old15.CreatePolicy("旧范围",3),"schema15_still_rejects_career3");
foreach(var old in new INewCharacterRootFactory[]{old14,old15})
{
 int career=ReferenceEquals(old,old14)?3:1;var c=old.CreatePolicy("旧工厂",career);string path=Path.Combine(root,"old"+career);var d=old.Create(path,c);Check(old.Inspect(path,c)==d,"old_factory_cold_open_unchanged_career"+career);
 var bytes=File.ReadAllBytes(Path.Combine(path,NewConfiguredManualLevelWorldSave.Marker));Bad(()=>factory.Inspect(path,factory.CreatePolicy("旧工厂",career)),"combined_rejects_old_marker_career"+career);Check(File.ReadAllBytes(Path.Combine(path,NewConfiguredManualLevelWorldSave.Marker)).SequenceEqual(bytes),"old_marker_unchanged_career"+career);
}
string account=Path.Combine(root,"directory"),credential=new('a',64);
using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(account,factory,credential))
{
 var manager=directory.Authenticate(credential);var l=directory.List(manager);var result=directory.ConfirmCreate(manager,directory.PrepareCreate(manager,l.Revision,Guid.NewGuid(),"组合目录",3));l=directory.List(manager);using var game=directory.OpenGameplay(manager,directory.Select(manager,l.Revision,l.Rows.Single().SlotId));
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();using var client=new TcpClient();await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port);using var server=await accept;using var stream=server.GetStream();
 var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,stream,l,l.Rows.Single());var save=game.WorldSave;var before=save.Aggregate.Read();
 Check(!save.AuthorizeDirectorySelection(authorization,client.GetStream(),authorization.Result.SelectionId,"")&&save.OwnerLease is null,"wrong_stream_does_not_authorize_combined_root");
 Check(save.AuthorizeDirectorySelection(authorization,stream,authorization.Result.SelectionId,"")&&save.OwnerLease is not null&&save.ConnectionGeneration==before.ConnectionGeneration+1,"actual_directory_selection_authorizes_combined_root");
 Check(!save.AuthorizeDirectorySelection(authorization,stream,authorization.Result.SelectionId,""),"combined_selection_one_shot");
 Check(save.Aggregate.Read().AggregateSha256==before.AggregateSha256,"authorization_does_not_commit_fake_map_entry");
 Bad(()=>save.Aggregate.ClaimMultiPartTrainingWeapon(save.OwnerLease!,before,Guid.NewGuid().ToString("N")),"schema16_factory_does_not_enable_schema15_weapon_actions");
}
using(var cold=NewOrdinaryCharacterDirectory.Open(account,factory)){var m=cold.Authenticate(credential);Check(cold.List(m).Rows.Single().Career==3,"combined_directory_cold_open_preserves_real_character");}
Bad(()=>{using var wrong=NewOrdinaryCharacterDirectory.Open(account,old15);},"old15_directory_factory_pin_rejects_combined");
// A configuration mismatch must fail before any new root can be created.
string badReview=Path.Combine(root,"bad-review.json");File.WriteAllText(badReview,"{}");Bad(()=>_=new NewCombinedCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,badReview),"wrong_reviewed_source_rejected");
Directory.CreateDirectory(Path.Combine(root,"gateway"));
Directory.CreateDirectory(Path.Combine(root,"old15-gateway"));
await GatewayChecks.Run(factory,old15,Path.Combine(root,"gateway"),catalog,population);
await WireChecks.Run(factory,Path.Combine(root,"gateway/create-idempotent"),catalog,population);
await NativeLobbyCreationChecks.Run(old15,Path.Combine(root,"old15-gateway"));
Console.WriteLine($"COMBINED_WORLD_FACTORY {checks} PASS; actual factories, WorldSave, Store and Directory; no gameplay route enabled");
