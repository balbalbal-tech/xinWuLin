using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
string root=Path.GetFullPath(args.Single());
string resources=Path.Combine(root,"server-business/Online/StarterStory/Resources");
string baselineSha=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(StarterStoryDefinition).Assembly.Location))).ToLowerInvariant();
Check(baselineSha=="d11daf2ef018010f5c92d2fe38be01cad22b0952b4288607ae433b35ff06a76b","baseline_host_identity");
var catalog=StarterStoryCatalog.LoadOrdinaryMobileProfile(resources);
var oldType=typeof(StarterStoryDefinition).Assembly.GetType("Jianxia2.BusinessHost.StarterStory.StarterStoryCatalog",true)!;
var oldCatalog=oldType.GetMethod("LoadOrdinaryMobileProfile",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{resources})!;
var oldDefinitions=(IReadOnlyDictionary<int,StarterStoryDefinition>)oldType.GetProperty("Definitions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(oldCatalog)!;
Check(catalog.Definitions.Keys.Order().SequenceEqual(new[]{261,262,263}),"three_task_admission");
// Include internal properties, including reserves, actions and conditions, not only public record fields.
object Snapshot(StarterStoryDefinition d)=>new
{
 Properties=typeof(StarterStoryDefinition).GetProperties(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).OrderBy(p=>p.Name).ToDictionary(p=>p.Name,p=>p.GetValue(d) is Type t?t.FullName:p.GetValue(d)),
 Actions=d.Actions is {} a?new{a.Accept,a.Finish,a.FinishCash,a.FinishItemCount}:null,
 Conditions=d.Conditions is {} c?new{c.Accept,c.Finish,c.AcceptExpression,c.FinishExpression}:null
};
Check(JsonSerializer.Serialize(catalog.Definitions.Values.Select(Snapshot))==JsonSerializer.Serialize(oldDefinitions.Values.Select(Snapshot)),"all_static_definition_properties_parity");
using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(resources,"first-slice-source-contract.json")));
var records=new List<object>();
foreach(var row in doc.RootElement.GetProperty("tasks").EnumerateArray())
{
 var cells=row.GetProperty("cells");int id=int.Parse(cells[1].GetString()!);var current=catalog.Definitions[id];var old=oldDefinitions[id];
 foreach(var phase in new[]{(Column:9,Current:current.AcceptReserve,Old:old.AcceptReserve),(Column:10,Current:current.FinishReserve,Old:old.FinishReserve)})
 {
  string cell=cells[phase.Column].GetString()!;var parts=cell.Split(';');
  Check(cell=="3;50"&&phase.Current.FreeCells==int.Parse(parts[0])&&phase.Current.FreeWeight==int.Parse(parts[1])&&phase.Current==phase.Old,"original_phase_cell_and_old_value_parity");
  records.Add(new{taskId=id,physicalLine=row.GetProperty("line").GetInt32(),zeroBasedColumn=phase.Column,rawCell=cell,reserve=phase.Current});
 }
}
Check(records.Count==6,"six_phase_reserves");
Console.WriteLine(JsonSerializer.Serialize(new{status="STARTER_RESERVE_BINDING_COMPONENT_PASS",baselineHostSha256=baselineSha,componentOnly=true,actualUpdatedHostBuildPending=true,allStaticDefinitionPropertiesEqual=true,staticAdmission=new[]{261,262,263},phaseReserves=records,acceptFinishOrServiceExecuted=false,grantsExecuted=false,gameplayExecuted=false,luaOrOriginalGsExecuted=false}));
static void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);}
