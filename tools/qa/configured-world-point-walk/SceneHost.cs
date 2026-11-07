using System.Text.Json;
using System.IO.Compression;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;

internal static class SceneHost
{
 public static async Task Run()
 {
  string root=Environment.GetEnvironmentVariable("SCENE_SESSION")!;
  string map=Environment.GetEnvironmentVariable("SCENE_MAP")!;
  int port=int.Parse(Environment.GetEnvironmentVariable("SCENE_PORT")!);
  Directory.CreateDirectory(root);
  byte[] nav=File.ReadAllBytes(Path.Combine(map,"navigation.json.gz"));
  using var compressed=new GZipStream(new MemoryStream(nav),CompressionMode.Decompress);
  using var source=JsonDocument.Parse(compressed);
  var n=source.RootElement.GetProperty("navigation");var spawn=n.GetProperty("spawn");
  double x=spawn[0].GetDouble(),z=spawn[1].GetDouble();
  var row=new NewConfiguredMap(25,NewConfiguredWorldContract.RuntimeMapId(25),25,"10025_quanzhou","泉州 · QA真实底图步行",false,
   NewConfiguredWorldContract.NavigationReady,n.GetProperty("source").GetProperty("sha256").GetString(),x,z,"NEW-largest-native-polygon-center-v1");
  var cfg=new NewConfiguredWorldConfiguration(1,NewConfiguredWorldContract.Profile,n.GetProperty("source").GetProperty("commit").GetString()!,new string('2',64),"NEW-client-resource-namespace-not-original-GS",false,[row]);
  byte[] cfgBytes=JsonSerializer.SerializeToUtf8Bytes(cfg,NewConfiguredWorldContract.Json);
  var catalog=NewConfiguredWorldCatalog.Compile(cfgBytes,_=>nav);
  (double X,double Z)? target=null;
  foreach(var offset in new[]{(2d,0d),(0d,2d),(-2d,0d),(0d,-2d),(1d,1d),(-1d,-1d)})
   if(catalog.FindAuthoritativePath(25,x,z,x+offset.Item1,z+offset.Item2) is{Count:>0} route&&route.Count<16)
   {target=(x+offset.Item1,z+offset.Item2);break;}
  if(target is not{} destination)throw new Exception("No nearby actual nav target for bounded scene");
  var population=new NewConfiguredPopulationConfiguration(1,NewConfiguredPopulationContract.Profile,"NEW-retained-client-data-not-original-authority",new string('3',64),NewConfiguredPopulationContract.SourceSchemaRevision,
   [new NewConfiguredPopulationCoverage(25,0,0,0,"RetainedClientRowsNotOriginalVerified",null,null,["QA empty population; original map/nav assets retained"])],[]);
  byte[] popBytes=JsonSerializer.SerializeToUtf8Bytes(population,NewConfiguredWorldContract.Json);
  var pop=NewConfiguredPopulationCatalog.Compile(popBytes);
  File.WriteAllBytes(Path.Combine(root,"configuration.json"),cfgBytes);using var packedStream=new MemoryStream();
  using(var gzip=new GZipStream(packedStream,CompressionLevel.SmallestSize,true))gzip.Write(popBytes);
  // The client consumes the production gzip-base64 envelope, not Host's also-supported plain JSON.
  // Legacy digest/size metadata is not a resource-validation gate in the published reader.
  byte[] packedBytes=packedStream.ToArray();
  File.WriteAllBytes(Path.Combine(root,"population.json"),JsonSerializer.SerializeToUtf8Bytes(new{format="NEW-configured-population-packed-v1",version=1,encoding="gzip-base64",compressedBytes=packedBytes.Length,decodedBytes=popBytes.Length,compressedSha256="",decodedSha256="",data=Convert.ToBase64String(packedBytes)}));
  File.WriteAllText(Path.Combine(root,"target.json"),JsonSerializer.Serialize(new{mapId=25,startX=x,startZ=z,targetX=destination.X,targetZ=destination.Z,
   minX=.25587499141693115,minZ=.7290459871292114,maxX=153.86099243164062,maxZ=92.9281997680664}));
  string saveRoot=Path.Combine(root,"save");Directory.CreateDirectory(saveRoot);
  File.WriteAllText(Path.Combine(saveRoot,NewConfiguredWorldSave.Marker),JsonSerializer.Serialize(new{version=1,profile=NewConfiguredWorldContract.Profile,catalogSha256=catalog.IdentitySha256})+"\n");
  File.WriteAllBytes(Path.Combine(saveRoot,NewConfiguredWorldSave.StateFile),JsonSerializer.SerializeToUtf8Bytes(new NewConfiguredWorldSavedCharacter(1,NewConfiguredWorldContract.Profile,catalog.IdentitySha256,"新侠客",new(25,1000025,10,20,x,z),new()),NewConfiguredWorldContract.Json));
  File.WriteAllText(Path.Combine(saveRoot,NewConfiguredWorldSave.TokenFile),new string('0',64)+"\n");
  using var save=new NewConfiguredWorldSave(saveRoot,catalog,25);
  var travel=new NewConfiguredWorldTravel(catalog,[],false);
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(65));
  var host=NewConfiguredWorldHost.RunAsync(port,catalog,pop,travel,save,stop.Token);
  Console.WriteLine("POINT_SCENE_READY");
  try{while(!File.Exists(Path.Combine(root,"stop.signal"))&&!host.IsCompleted)await Task.Delay(50,stop.Token);}
  finally{stop.Cancel();await host;}
 }
}
