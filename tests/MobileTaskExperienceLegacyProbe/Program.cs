using System.Security.Cryptography;
using Jianxia2.BusinessHost;
if(args.Length==2&&args[0]=="catalog"){Console.WriteLine(Jianxia2.BusinessHost.StarterStory.StarterStoryMobileV2Catalog.Load(args[1]).Identity);return;}
if(args.Length==2&&args[0]=="create-v1"){using var store=new BusinessStore(args[1]);Console.WriteLine("CREATED_FROZEN_260_V1_WORLD");return;}
if(args.Length!=6)throw new ArgumentException("root maps isolated-save growth experience starter");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
var files=Directory.GetFiles(save).Where(p=>!p.EndsWith(".lock")).ToDictionary(p=>p,p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));
if(!files.Keys.Any(p=>Path.GetFileName(p)=="business-world.json"))throw new Exception("existing copied test save required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
 OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,
 MobileNavigationPath:Path.Combine(root,"client/assets/maps/10008_quanzhoufuxi/navigation.json.gz"),
 EnableBoundedPortalLifetimeTransfer:true,EnableMultiCornerPath:true,EnableManualLevelUp:true,EnableStarter261:true,TaskFlowVersion:2));
bool rejected=false;
try{var host=new BusinessServer(options);host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
catch(Exception e)when(e is System.Text.Json.JsonException or InvalidDataException){rejected=true;Console.WriteLine("EXPECTED_OLD_HOST_REJECTION "+e.GetType().Name+" "+e.Message.Split('\n')[0]);}
if(!rejected)throw new Exception("old Host silently accepted v2 save");
foreach(var (p,sha) in files)if(sha!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))))throw new Exception("old Host wrote a rejected v2 save");
Console.WriteLine("FINALPASS frozen261 task-v2 Host rejects v2 without changing any original save bytes");
