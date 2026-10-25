using System.Text.Json;
using Jianxia2.Client.QA;
using Jianxia2.Shared;
string root = args.Length > 0 ? Path.GetFullPath(args[0]) : Directory.GetCurrentDirectory();
Dictionary<string,string>? layout=args.Length>1?JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllBytes(args[1])):null;
string Resolve(string path)=>layout is not null?layout[path]:Path.Combine(root,"client",path[6..]);
byte[] config=File.ReadAllBytes(Path.Combine(root,"client/assets/config/new-map-test-carrier-v1.json"));
int checks=0;
void Reject(Action action){try{action();}catch(Exception e) when(e is InvalidDataException or FileNotFoundException){checks++;return;}throw new Exception("Expected rejection");}
Reject(()=>NewMapTestCarrierContract.Authorize(config,[]));
Reject(()=>NewMapTestCarrierContract.Authorize(config,[NewMapTestCarrierContract.Argument,NewMapTestCarrierContract.Argument]));
Reject(()=>NewMapTestCarrierContract.Authorize(config,["--map=105"]));
var changed=(byte[])config.Clone();changed[0]^=1;Reject(()=>NewMapTestCarrierContract.Authorize(changed,[NewMapTestCarrierContract.Argument]));
var enabled=System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(config).Replace("\"enabledByDefault\": false","\"enabledByDefault\": true"));
Reject(()=>NewMapTestCarrierContract.Authorize(enabled,[NewMapTestCarrierContract.Argument]));
var c=NewMapTestCarrierContract.Authorize(config,[NewMapTestCarrierContract.Argument]);checks++;
byte[] Read(string path,int size){var p=Resolve(path);if(new FileInfo(p).Length!=size)throw new InvalidDataException("fixture_size");return File.ReadAllBytes(p);}
var result=NewMapTestCarrierContract.Verify(c,Read);checks++;
Reject(()=>NewMapTestCarrierContract.Verify(c,(_,_)=>throw new FileNotFoundException()));
Reject(()=>NewMapTestCarrierContract.Verify(c,(p,n)=>Read(p,n)[..^1]));
Reject(()=>NewMapTestCarrierContract.Verify(c,(p,n)=>{var b=Read(p,n);b[0]^=1;return b;}));
using var navDoc=NewMapBundleIdentityContract.ParseSidecar(File.ReadAllBytes(Resolve("res://assets/maps/10105_huashan/navigation.json.gz")));
var mesh=NavigationMesh.FromJson(navDoc.RootElement.GetProperty("navigation"));
var start=new Vec3(result.X,0,result.Z);bool nonzero=false;
foreach(var d in new[]{new Vec3(.05f,0,0),new Vec3(-.05f,0,0),new Vec3(0,0,.05f),new Vec3(0,0,-.05f)})
 if(mesh.ContainsSegment(start,new(start.X+d.X,0,start.Z+d.Z)))nonzero=true;
if(!nonzero||mesh.Contains(99999,99999))throw new Exception("CPU path checks");checks+=2;
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,result,verifiedFiles=c.Files.Length,nonzeroNativeSegment=nonzero,engineExecuted=false,gpuExecuted=false,wholeScenePhysicsVerified=false}));
