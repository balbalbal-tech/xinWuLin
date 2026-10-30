using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
// QA server wrapper only: authentic directory begins EMPTY. Named roots are created solely by real UI requests.
if(args.Length!=6)throw new ArgumentException("stage maps save port duration fresh-or-resume");
string stage=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),save=Path.GetFullPath(args[2]);int port=int.Parse(args[3]),duration=int.Parse(args[4]);bool resume=args[5]=="resume";
if(args[5] is not("fresh" or "resume")||port<1024||port>65535||duration<10||duration>300)throw new ArgumentException("bounded inputs required");
if(!resume&&(Directory.Exists(save)||File.Exists(save)))throw new InvalidOperationException("fresh_directory_required");
if(resume&&!Directory.Exists(save))throw new InvalidOperationException("exact_copied_directory_required");
string config=Path.Combine(stage,"config/new-configured-world"),policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json");
var startup=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
if(startup.GuideBinding is null)throw new InvalidDataException("five_task_fresh_factory_required");
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
if(catalog.PlayableMaps.Count!=31)throw new InvalidDataException("actual31_catalog_required");catalog.RequirePlayable(25);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
var travel=new NewConfiguredWorldTravel(catalog,portals,true);
var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,NewConfiguredOrdinaryProximityPolicy.Pilot);
Directory.CreateDirectory(save);string root=Path.Combine(save,"directory"),credential=Path.Combine(save,"qa-management-credential.txt");
if(!resume){File.WriteAllText(credential,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant());if(!OperatingSystem.IsWindows())File.SetUnixFileMode(credential,UnixFileMode.UserRead|UnixFileMode.UserWrite);}
if(!File.Exists(credential))throw new InvalidDataException("management_credential_missing");
using var directory=resume?NewOrdinaryCharacterDirectory.Open(root,factory):NewOrdinaryCharacterDirectory.CreateFresh(root,factory,File.ReadAllText(credential));
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(duration));string stopFile=Path.Combine(save,"host.stop");
var host=NewOrdinaryCharacterLobbyHost.RunOwnedAsync(port,directory,catalog,population,travel,startup.NpcSource,stop.Token,false,true);
if(host.IsCompleted){await host;throw new InvalidOperationException("lobby_stopped_before_ready");}
File.WriteAllText(Path.Combine(save,"host-ready.json"),JsonSerializer.Serialize(new{mode="QA-actual-empty-or-exact-resume-directory-real-lobby-ui-only-create",port,map=25,tokenPath=credential,stopFile}));
Console.WriteLine("MAIN_HOST_READY actual_lobby_directory_no_credentials_logged policy=NEW-ordinary-map3-prototype1183-proximity-pilot-v1");
try{while(!host.IsCompleted&&!stop.IsCancellationRequested&&!File.Exists(stopFile))await Task.Delay(100);}finally{stop.Cancel();await host;}
Console.WriteLine("MAIN_HOST_STOPPED directory_preserved_for_read_only_audit");
