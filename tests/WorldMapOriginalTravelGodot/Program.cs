extern alias realhost;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Host=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldHost;
using Catalog=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldCatalog;
using Population=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredPopulationCatalog;
using Travel=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldTravel;
using Save=realhost::Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredWorldSave;
if(args.Length is not (4 or 5)||(args.Length==5&&args[4] is not ("--xiangyang-wudang" or "--yangzhou-xinghua" or "--yangzhou-beggars" or "--bianjing-east-yanmen" or "--yanmen-huining" or "--bianjing-south" or "--bianjing-south-xinghua" or "--yurong-wulin" or "--chengdu-emei" or "--quanzhou-north" or "--chengdu-city" or "--yurong-emei" or "--chengdu-emei-circuit" or "--dali-cuiyan" or "--bianjing-east-city" or "--bianjing-tianbo")))throw new ArgumentException("expected root assets fresh-stage report [--xiangyang-wudang|--yangzhou-xinghua|--yangzhou-beggars|--bianjing-east-yanmen|--yanmen-huining|--bianjing-south|--bianjing-south-xinghua|--yurong-wulin|--chengdu-emei|--quanzhou-north|--chengdu-city|--yurong-emei|--chengdu-emei-circuit|--dali-cuiyan|--bianjing-east-city|--bianjing-tianbo]");
(uint startMap,uint endMap)=args.Length==4?(8u,25u):args[4]=="--xiangyang-wudang"?(22u,36u):args[4]=="--yangzhou-xinghua"?(29u,41u):args[4]=="--yangzhou-beggars"?(29u,34u):args[4]=="--bianjing-east-yanmen"?(14u,86u):args[4]=="--yanmen-huining"?(86u,93u):args[4]=="--bianjing-south"?(12u,39u):args[4]=="--bianjing-south-xinghua"?(39u,41u):args[4]=="--yurong-wulin"?(67u,134u):args[4]=="--chengdu-emei"?(3u,4u):args[4]=="--quanzhou-north"?(9u,25u):args[4]=="--chengdu-city"?(3u,2u):args[4]=="--yurong-emei"?(67u,4u):args[4]=="--chengdu-emei-circuit"?(3u,2u):args[4]=="--dali-cuiyan"?(71u,37u):args[4]=="--bianjing-east-city"?(14u,12u):(14u,35u);

bool circuit=args.Length==5&&args[4]=="--chengdu-emei-circuit";
uint[] itinerary=circuit?[3,2,3,4,3]:[startMap,endMap,startMap];var selectedMaps=itinerary.Distinct().Order().ToArray();
var root=args[0];var assets=args[1];var stage=args[2];if(Directory.Exists(stage))throw new Exception("fresh fixture stage required");int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
string module=typeof(Host).Assembly.Location;using var pe=new PEReader(File.OpenRead(module));var md=pe.GetMetadataReader();using var symbols=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(module,"pdb")));var reader=symbols.GetMetadataReader();
Check(typeof(Host).Assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"loaded actual Host PE");var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"actual Host PE/PDB pair");
Check(typeof(Catalog).Assembly==typeof(Host).Assembly&&typeof(Save).Assembly==typeof(Host).Assembly&&typeof(Travel).Assembly==typeof(Host).Assembly&&typeof(Population).Assembly==typeof(Host).Assembly,"actual source closure types, no old Host substitution");
var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/WorldMapOriginalTravelTcp/obj/source-pins.json")));var paths=pins.RootElement.EnumerateArray().Select(x=>x.GetProperty("path").GetString()!).ToArray();Check(paths.Length==116,"known source closure membership");
foreach(var path in paths){var hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,path)))).ToLowerInvariant();Check(docs.Count(d=>d.Path.EndsWith("/"+path)&&d.Hash==hash)==1,"current compiled Host source "+path);}
Directory.CreateDirectory(stage);
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;var scope=config with{Maps=config.Maps.Where(m=>selectedMaps.Contains(m.ClientMapId)).ToArray()};
Check(config.Maps.Single(m=>m.ClientMapId==518).Availability!=NewConfiguredWorldContract.NavigationReady,"configured map518 remains unavailable");
var catalog=Catalog.Compile(JsonSerializer.SerializeToUtf8Bytes(scope,NewConfiguredWorldContract.Json),m=>File.ReadAllBytes(Path.Combine(assets,"client/assets/maps",m.ResourceName,"navigation.json.gz")),semanticIdentity:true);var population=Population.Load(Path.Combine(assets,"config/new-configured-world/population.packed.v1.json"),semanticIdentity:true);
string packedSha=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(assets,"config/new-configured-world/population.packed.v1.json")))).ToLowerInvariant();Check(packedSha=="527cb607a46e8edd8d1884ee71a72e5a69bd123f56378190941f4078c20a2d54","QA retained population source identity");
var original=population.AllEntities.Where(e=>e.IsPortal&&selectedMaps.Contains(e.ClientMapId)&&selectedMaps.Contains(e.DestinationMapId??0)).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1)).ToArray();var travel=new Travel(catalog,original,false);Check(original.Length==(circuit?4:2)&&travel.Portals.All(s=>s.Available),"real retained pair, no guide substitution");
if(startMap==22)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:22:272","NEW-source-portal:36:307"}),"exact retained Xiangyang/Wudang rows");
if(startMap==29&&endMap==41)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:29:293","NEW-source-portal:41:368"}),"exact retained Yangzhou/Xinghua rows");
if(startMap==29&&endMap==34)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:29:294","NEW-source-portal:34:304"}),"exact retained Yangzhou/Beggars rows");
if(startMap==14&&endMap==86)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:14:247","NEW-source-portal:86:406"}),"exact retained BianjingEast/Yanmen rows");
if(startMap==86)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:86:407","NEW-source-portal:93:417"}),"exact retained Yanmen/Huining rows");
if(startMap==12)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:12:244","NEW-source-portal:39:314"}),"exact retained Bianjing/South rows");
if(startMap==39)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:39:316","NEW-source-portal:41:366"}),"exact retained BianjingSouth/Xinghua rows");
if(startMap==67&&endMap==134)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:134:494","NEW-source-portal:67:356"}),"exact retained Yurong/Wulin rows");
if(startMap==3&&endMap==4)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:3:203","NEW-source-portal:4:224"}),"exact retained ChengduSouth/Emei rows");
if(startMap==9)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:25:282","NEW-source-portal:9:238"}),"exact retained QuanzhouNorth/Quanzhou rows");
if(startMap==3&&endMap==2&&!circuit)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:2:198","NEW-source-portal:3:201"}),"exact retained ChengduSouth/Chengdu rows");
if(startMap==67&&endMap==4)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:4:212","NEW-source-portal:67:357"}),"exact retained Yurong/Emei rows");
if(circuit)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:2:198","NEW-source-portal:3:201","NEW-source-portal:3:203","NEW-source-portal:4:224"}),"exact retained four-leg Chengdu/Emei circuit");
if(startMap==71)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:37:311","NEW-source-portal:71:374"}),"exact retained Dali/Cuiyan rows");
if(startMap==14&&endMap==12)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:12:242","NEW-source-portal:14:248"}),"exact retained BianjingEast/Bianjing rows");
if(startMap==14&&endMap==35)Check(original.Select(p=>p.Key).Order().SequenceEqual(new[]{"NEW-source-portal:14:250","NEW-source-portal:35:305"}),"exact retained BianjingEast/Tianbo rows");
using(var save=new Save(Path.Combine(stage,"save"),catalog,startMap))using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(45))){
 var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();Task host=Host.RunAsync(port,catalog,population,travel,save,timeout.Token);
 try{
  string ready=Path.Combine(stage,"endpoint.json");File.WriteAllText(ready+".tmp",JsonSerializer.Serialize(new{port,startMap,endMap,itinerary,identity=catalog.IdentitySha256,token=save.AccessToken}));File.Move(ready+".tmp",ready);
  while(!File.Exists(Path.Combine(stage,"stop")))await Task.Delay(50,timeout.Token);
 }finally{timeout.Cancel();await host;}
}
using(var cold=new Save(Path.Combine(stage,"save"),catalog,startMap)){
 var p=cold.Position;var expected=original.Single(p=>p.SourceClientMapId==itinerary[^2]&&p.TargetClientMapId==startMap);
 Check(p.ClientMapId==startMap&&p.X==expected.TargetX&&p.Z==expected.TargetZ&&p.MapEpoch==2+itinerary.Length-1&&p.Revision==2+2*(itinerary.Length-1),"Godot same-connection travel persisted and cold reopened");
 File.WriteAllText(args[3],JsonSerializer.Serialize(new{checks,startMap,endMap,itinerary,populationPackedSha256=packedSha,navigationSourceHashes=scope.Maps.ToDictionary(m=>m.ClientMapId,m=>m.NavigationSha256),originalPortals=original,coldPosition=p,currentHostSources=116,actualHost=true,map518Opened=false,credentialsLogged=false},new JsonSerializerOptions{WriteIndented=true}));
}
Console.WriteLine($"PASS {checks} Host source and cold save checks");
