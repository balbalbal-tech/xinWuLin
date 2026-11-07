using System.Text.Json;
using System.IO.Compression;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
internal static class SceneHost
{
 public static async Task Run()
 {
  string root=Environment.GetEnvironmentVariable("SCENE_SESSION")!,maps=Environment.GetEnvironmentVariable("SCENE_MAPS")!;
  int port=int.Parse(Environment.GetEnvironmentVariable("SCENE_PORT")!);
  int phase=int.Parse(Environment.GetEnvironmentVariable("SCENE_PHASE")??"1");
  var rows=new List<NewConfiguredMap>();var navs=new Dictionary<uint,byte[]>();string commit="";
  foreach(var (id,name) in new[]{(25u,"10025_quanzhou"),(8u,"10008_quanzhoufuxi")})
  {
   var nav=File.ReadAllBytes(Path.Combine(maps,name,"navigation.json.gz"));navs.Add(id,nav);
   using var gzip=new GZipStream(new MemoryStream(nav),CompressionMode.Decompress);using var doc=JsonDocument.Parse(gzip);
   var n=doc.RootElement.GetProperty("navigation");var spawn=n.GetProperty("spawn");commit=n.GetProperty("source").GetProperty("commit").GetString()!;
   rows.Add(new(id,NewConfiguredWorldContract.RuntimeMapId(id),id,name,id==25?"泉州 · QA传送":"泉州府西 · QA传送",false,
    NewConfiguredWorldContract.NavigationReady,n.GetProperty("source").GetProperty("sha256").GetString(),spawn[0].GetDouble(),spawn[1].GetDouble(),"NEW-largest-native-polygon-center-v1"));
  }
  var cfg=new NewConfiguredWorldConfiguration(1,NewConfiguredWorldContract.Profile,commit,new string('2',64),"NEW-client-resource-namespace-not-original-GS",false,rows.ToArray());
  var cfgBytes=JsonSerializer.SerializeToUtf8Bytes(cfg,NewConfiguredWorldContract.Json);var catalog=NewConfiguredWorldCatalog.Compile(cfgBytes,m=>navs[m.ClientMapId]);
  var a=catalog.Entry(25);var b=catalog.Entry(8);
  var popcfg=new NewConfiguredPopulationConfiguration(1,NewConfiguredPopulationContract.Profile,"NEW-retained-client-data-not-original-authority",new string('3',64),NewConfiguredPopulationContract.SourceSchemaRevision,
   rows.Select(m=>new NewConfiguredPopulationCoverage(m.ClientMapId,0,0,0,"RetainedClientRowsNotOriginalVerified",null,null,["QA empty population; production NEW guide network enabled"])).ToArray(),[]);
  byte[] popBytes=JsonSerializer.SerializeToUtf8Bytes(popcfg,NewConfiguredWorldContract.Json);var pop=NewConfiguredPopulationCatalog.Compile(popBytes);
  File.WriteAllBytes(Path.Combine(root,"configuration.json"),cfgBytes);using var packed=new MemoryStream();using(var gz=new GZipStream(packed,CompressionLevel.SmallestSize,true))gz.Write(popBytes);
  var bytes=packed.ToArray();File.WriteAllBytes(Path.Combine(root,"population.json"),JsonSerializer.SerializeToUtf8Bytes(new{format="NEW-configured-population-packed-v1",version=1,encoding="gzip-base64",compressedBytes=bytes.Length,decodedBytes=popBytes.Length,compressedSha256="",decodedSha256="",data=Convert.ToBase64String(bytes)}));
  File.WriteAllText(Path.Combine(root,"target.json"),JsonSerializer.Serialize(new{startX=a.X,startZ=a.Z,arrivalX=b.X,arrivalZ=b.Z}));
  var saveRoot=Path.Combine(root,"save");Directory.CreateDirectory(saveRoot);
  if(phase==1)
  {
  File.WriteAllText(Path.Combine(saveRoot,NewConfiguredWorldSave.Marker),JsonSerializer.Serialize(new{version=1,profile=NewConfiguredWorldContract.Profile,catalogSha256=catalog.IdentitySha256})+"\n");
  File.WriteAllBytes(Path.Combine(saveRoot,NewConfiguredWorldSave.StateFile),JsonSerializer.SerializeToUtf8Bytes(new NewConfiguredWorldSavedCharacter(1,NewConfiguredWorldContract.Profile,catalog.IdentitySha256,"新侠客",new(25,1000025,10,20,a.X,a.Z),new()),NewConfiguredWorldContract.Json));
  File.WriteAllText(Path.Combine(saveRoot,NewConfiguredWorldSave.TokenFile),new string('0',64)+"\n");
  }
  else if(!File.Exists(Path.Combine(saveRoot,NewConfiguredWorldSave.StateFile)))throw new Exception("cold saved state missing");
  using var save=new NewConfiguredWorldSave(saveRoot,catalog,25);var travel=new NewConfiguredWorldTravel(catalog,[]);
  File.WriteAllText(Path.Combine(root,$"host-phase-{phase}-loaded.json"),JsonSerializer.Serialize(save.Position,NewConfiguredWorldContract.Json));
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(65));var host=NewConfiguredWorldHost.RunAsync(port,catalog,pop,travel,save,stop.Token);Console.WriteLine("POINT_SCENE_READY");
  try{while(!File.Exists(Path.Combine(root,$"stop-{phase}.signal"))&&!host.IsCompleted)await Task.Delay(50,stop.Token);}
  finally{stop.Cancel();await host;}
 }
}
