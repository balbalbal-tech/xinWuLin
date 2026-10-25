using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=2)throw new ArgumentException("Usage: TaskBoundedConfigRead <source-root> <private-fixture-parent>");
string source=Path.GetFullPath(args[0]),work=Path.Combine(Path.GetFullPath(args[1]),"bounded-config-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(work);
string baselineSha=Hash(File.ReadAllBytes(typeof(StarterStoryDefinition).Assembly.Location));Check(baselineSha=="469107a65a77254250866a78ba914a4ec61bee8163b8780238bc9e1b2bf93c03","baseline_host_identity");
var oldType=typeof(StarterStoryDefinition).Assembly.GetType("Jianxia2.BusinessHost.StarterStory.GsTaskSourceCatalog",true)!;
var oldRead=oldType.GetMethod("ReadBounded",BindingFlags.Static|BindingFlags.NonPublic)!;
var read=typeof(GsTaskSourceCatalog).GetMethod("ReadBounded",BindingFlags.Static|BindingFlags.NonPublic)!;
var streamRead=typeof(GsTaskSourceCatalog).GetMethod("ReadBoundedStream",BindingFlags.Static|BindingFlags.NonPublic)!;
byte[] Read(MethodInfo m,object input)=>(byte[])m.Invoke(null,new[]{input})!;
var boundaries=new List<object>();string path=Path.Combine(work,"bounded.json");
foreach(int length in new[]{0,1,2,1_999_999,2_000_000,2_000_001})
{
 byte[] bytes=Enumerable.Repeat((byte)'x',length).ToArray();File.WriteAllBytes(path,bytes);
 if(length is <2 or >2_000_000){Reject(()=>Read(read,path),"task_configuration_budget");Reject(()=>Read(oldRead,path),"task_configuration_budget");}
 else Check(Read(read,path).SequenceEqual(bytes)&&Read(oldRead,path).SequenceEqual(bytes),"stable_byte_parity");
 boundaries.Add(new{length,accepted=length is >=2 and <=2_000_000});
}
using(var growth=new ObservedLengthStream(new byte[]{1,2,3},2)){Reject(()=>Read(streamRead,growth),"task_configuration_changed");Check(growth.LengthObservations==1,"growth_single_length_capture");}
using(var truncation=new ObservedLengthStream(new byte[]{1,2},3)){Reject(()=>Read(streamRead,truncation),"task_configuration_changed");Check(truncation.LengthObservations==1,"truncate_single_length_capture");}
using(var stable=new ObservedLengthStream(new byte[]{1,2},2)){Check(Read(streamRead,stable).SequenceEqual(new byte[]{1,2})&&stable.LengthObservations==1,"stable_single_length_capture");}
string resources=Path.Combine(source,"server-business/Online/StarterStory/Resources");
foreach(string name in new[]{"task-runtime-bindings.json","source-kill-trigger.v1.json"})File.Copy(Path.Combine(resources,name),Path.Combine(work,name));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936);var sources=new Dictionary<string,string[]>();
foreach(string name in new[]{"main","condition","prize","dialog"})sources.Add("settings/gtask/gtask_"+name+".txt",gbk.GetString(File.ReadAllBytes(Path.Combine(resources,"original/settings/gtask/gtask_"+name+".txt"))).Replace("\r\n","\n").Split('\n'));
object Old()=>oldType.GetMethod("Compile",BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,new object?[]{sources,work,StarterStoryCatalog.ManifestSha256,null})!;
GsTaskSourceCatalog Current()=>GsTaskSourceCatalog.Compile(sources,work,StarterStoryCatalog.ManifestSha256);
object? Get(object o,string key)=>o.GetType().GetProperty(key,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o);
string Snapshot(object o)=>JsonSerializer.Serialize(new{Identity=Get(o,"Identity"),Tables=Get(o,"Tables"),EffectiveTables=Get(o,"EffectiveTables"),Admissions=((IEnumerable)Get(o,"Admissions")!).Cast<object>().Select(a=>new{Row=a,Definition=Get(a,"Definition") is {} d?new{Properties=Props(d),Actions=Get(d,"Actions") is {} ac?Props(ac):null,Conditions=Get(d,"Conditions") is {} co?Props(co):null}:null})});
var parity=new List<object>();void Parity(string name){string a=Snapshot(Old()),b=Snapshot(Current());Check(a==b,"configuration_parity:"+name);parity.Add(new{name,sha256=Hash(Encoding.UTF8.GetBytes(b))});}
Parity("absent-default");var main=Current().EffectiveTables["main"].Single(x=>x.Id==262).Cells.ToArray();main[0]+=" NEW-bounded-read-check";string overlay=Path.Combine(work,"task-content-overrides.json");
File.WriteAllText(overlay,JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{main=new[]{main}}}));Parity("valid-override");
File.Delete(overlay);Directory.CreateDirectory(overlay);Reject(()=>Current(),"task_configuration_path_not_file");Directory.Delete(overlay);
File.WriteAllText(overlay,"{}");if(!OperatingSystem.IsWindows()){var mode=File.GetUnixFileMode(overlay);try{File.SetUnixFileMode(overlay,UnixFileMode.None);Reject(()=>Current(),"task_configuration_access");}finally{File.SetUnixFileMode(overlay,mode);}}
File.Delete(overlay);Parity("default-restored");
Console.WriteLine(JsonSerializer.Serialize(new{status="TASK_BOUNDED_CONFIG_READ_COMPONENT_PASS",baselineHostSha256=baselineSha,boundaries,parity,singleLengthCapture=true,deterministicGrowthAndTruncationRejected=true,growthTruncationFixture="private MemoryStream length observations; no race stress",optionalDirectoryAccessDiagnosticsPreserved=true,actualIntegratedHostBuildPending=true,serviceOrGrantOrGameplayExecuted=false,sameLengthRewriteAtomicityClaimed=false}));
static object Props(object d)=>d.GetType().GetProperties(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).Where(p=>p.GetIndexParameters().Length==0).OrderBy(p=>p.Name).ToDictionary(p=>p.Name,p=>p.GetValue(d) is Type t?t.FullName:p.GetValue(d));
static void Reject(Action call,string expected){try{call();throw new Exception("not_rejected");}catch(Exception e){if(e is TargetInvocationException&&e.InnerException is {} inner)e=inner;Check(e is InvalidDataException&&e.Message==expected,"rejection:"+expected+":"+e.Message);}}
static void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);}static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
sealed class ObservedLengthStream(byte[] bytes,long observedLength):MemoryStream(bytes){internal int LengthObservations{get;private set;}public override long Length{get{LengthObservations++;return observedLength;}}}
