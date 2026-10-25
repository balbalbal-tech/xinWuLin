using System.Collections;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=3)throw new ArgumentException("Usage: ActualHostCheck <source-root> <baseline-host-directory> <actual-host-sha256>");
string root=Path.GetFullPath(args[0]);string resources=Path.Combine(root,"server-business/Online/StarterStory/Resources");
string actualSha=Hash(File.ReadAllBytes(typeof(StarterStoryCatalog).Assembly.Location));Check(actualSha==args[2],"actual_host_identity");
string baselineDirectory=Path.GetFullPath(args[1]);string oldPath=Path.Combine(baselineDirectory,"Jianxia2.BusinessHost.dll");string baselineSha=Hash(File.ReadAllBytes(oldPath));
Check(baselineSha=="d11daf2ef018010f5c92d2fe38be01cad22b0952b4288607ae433b35ff06a76b","baseline_host_identity");
var context=new AssemblyLoadContext("pre-reserve-host",isCollectible:true);
context.Resolving+=(c,n)=>{string p=Path.Combine(baselineDirectory,n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;};
var oldType=context.LoadFromAssemblyPath(oldPath).GetType("Jianxia2.BusinessHost.StarterStory.StarterStoryCatalog",true)!;
var oldCatalog=oldType.GetMethod("LoadOrdinaryMobileProfile",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{resources})!;
var oldDefinitions=Get(oldCatalog,"Definitions")!;var oldValues=((IEnumerable)Get(oldDefinitions,"Values")!).Cast<object>().OrderBy(d=>(int)Get(d,"Id")!).ToArray();
var catalog=StarterStoryCatalog.LoadOrdinaryMobileProfile(resources);
Check(catalog.Definitions.Keys.Order().SequenceEqual(new[]{261,262,263}),"admission");
object Snapshot(object d)=>new{Properties=Properties(d),Actions=Get(d,"Actions") is {} a?Properties(a):null,Conditions=Get(d,"Conditions") is {} c?Properties(c):null};
Check(JsonSerializer.Serialize(catalog.Definitions.Values.OrderBy(d=>d.Id).Select(d=>Snapshot(d)))==JsonSerializer.Serialize(oldValues.Select(Snapshot)),"all_static_definition_action_condition_reserve_parity");
byte[] contract=File.ReadAllBytes(Path.Combine(resources,"first-slice-source-contract.json"));Check(Hash(contract)=="a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec","contract_identity");
byte[] original=File.ReadAllBytes(Path.Combine(resources,"original/settings/gtask/gtask_main.txt"));Check(original.Length==98596&&Hash(original)=="7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926","original_main_identity");
string blob=Convert.ToHexString(SHA1.HashData(System.Text.Encoding.ASCII.GetBytes($"blob {original.Length}\0").Concat(original).ToArray())).ToLowerInvariant();Check(blob=="e587a098932873da7a7b6b247dd06cf50a1c952c","original_blob");
var rawLines=System.Text.Encoding.Latin1.GetString(original).Split('\n');string[] rowHashes=["05df052580e06ac9248d405640cd77ade69a3f88470620c95f58874e4b2e487b","3d771414b18aeea3db56810799732241b01faf983b035711b71ba5cd06d05a60","50462b34db967c043c197667da8238bcbfd345328b7d45cf000bb27c60328480"];
using var doc=JsonDocument.Parse(contract);var records=new List<object>();
foreach(var row in doc.RootElement.GetProperty("tasks").EnumerateArray())
{
 var cells=row.GetProperty("cells");int id=int.Parse(cells[1].GetString()!);int line=row.GetProperty("line").GetInt32();Check(line==id-45,"physical_line");
 Check(Hash(System.Text.Encoding.Latin1.GetBytes(rawLines[line-1].TrimEnd('\r')))==rowHashes[id-261],"raw_row_sha");
 var current=catalog.Definitions[id];var old=oldValues.Single(d=>(int)Get(d,"Id")! == id);
 foreach(var phase in new[]{(Column:9,Reserve:current.AcceptReserve,Old:Get(old,"AcceptReserve")!),(Column:10,Reserve:current.FinishReserve,Old:Get(old,"FinishReserve")!)})
 {
  string cell=cells[phase.Column].GetString()!;var parts=cell.Split(';');Check(cell=="3;50"&&phase.Reserve.FreeCells==int.Parse(parts[0])&&phase.Reserve.FreeWeight==int.Parse(parts[1]),"source_cell_parity");
  Check(phase.Reserve.FreeCells==(int)Get(phase.Old,"FreeCells")!&&phase.Reserve.FreeWeight==(int)Get(phase.Old,"FreeWeight")!,"old_value_parity");
  records.Add(new{taskId=id,physicalLine=line,zeroBasedColumn=phase.Column,rawCell=cell,reserve=phase.Reserve,rawRowSha256=rowHashes[id-261]});
 }
}
Check(records.Count==6,"six_phase_reserves");
Console.WriteLine(JsonSerializer.Serialize(new{status="STARTER_RESERVE_ACTUAL_HOST_PASS",actualHostSha256=actualSha,baselineHostSha256=baselineSha,shadowCatalogCompiled=false,actualUpdatedHostBuildPending=false,allStaticDefinitionPropertiesEqual=true,staticAdmission=new[]{261,262,263},phaseReserves=records,acceptFinishOrServiceExecuted=false,grantsExecuted=false,gameplayExecuted=false,luaOrOriginalGsExecuted=false}));
static object? Get(object value,string name)=>value.GetType().GetProperty(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(value);
static object Properties(object d)=>d.GetType().GetProperties(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).Where(p=>p.GetIndexParameters().Length==0).OrderBy(p=>p.Name).ToDictionary(p=>p.Name,p=>p.GetValue(d) is Type t?t.FullName:p.GetValue(d));
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
static void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);}
