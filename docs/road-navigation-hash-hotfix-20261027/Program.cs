using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Experimental.SourceRoad;
int checks=0;
void Pass(string name){checks++;Console.WriteLine("PASS "+name);}
void Reject(string name,Action action){try{action();}catch(Exception e) when(e is InvalidDataException or JsonException or FormatException or InvalidOperationException or KeyNotFoundException){Pass(name+" ["+e.Message.Split('\n')[0]+"]");return;}throw new Exception("ACCEPTED INVALID: "+name);}
foreach(uint id in new uint[]{168,170}){
 var pin=NewConfiguredRoadProfileRegistry.Require(id);
 var row=new NewConfiguredMap(id,NewConfiguredWorldContract.RuntimeMapId(id),pin.SceneId,pin.ResourceName,"regression",false,"SourceReferenceConversionFailed",null,null,null,null,new(NewConfiguredWorldNavigationPolicy.RoadKind,NewConfiguredWorldNavigationPolicy.RoadRule,pin.ArtifactSha256,NewConfiguredWorldNavigationPolicy.RoadEntryPolicy,pin.EntryX,pin.EntryY,pin.EntryZ));
 string file=id==168?"source-road-nav-evaluation-20261026/overlay/map168/NEW-navigation168.json":"map170-road-navigation-20261026/NEW-navigation170.json";
 string lf=File.ReadAllText(file).Replace("\r\n","\n");
 NewConfiguredWorldRoadNavigationAdapter Load(string json,NewConfiguredMap? selected=null,string? profile=null,string? revision=null)=>NewConfiguredWorldRoadNavigationAdapter.Compile(selected??row,profile??NewConfiguredWorldContract.Profile,revision??pin.Source.Revision,Encoding.UTF8.GetBytes(json));
 foreach(var (name,json) in new[]{("LF",lf),("CRLF",lf.Replace("\n","\r\n")),("whitespace"," \t\r\n"+JsonNode.Parse(lf)!.ToJsonString()+"\n \t")}){var nav=Load(json);if(nav.ClientMapId!=id||!nav.Contains(pin.EntryX,pin.EntryZ))throw new Exception("bad loaded navigation");Pass($"{id} {name} load + entry surface");}
 string Mutate(Action<JsonNode> change){var node=JsonNode.Parse(lf)!;change(node);return node.ToJsonString();}
 Reject($"{id} wrong map",()=>Load(Mutate(n=>n["clientMapId"]=id==168?170:168)));
 Reject($"{id} wrong profile",()=>Load(lf,profile:"wrong"));
 Reject($"{id} wrong revision",()=>Load(lf,revision:new string('0',40)));
 Reject($"{id} wrong source revision",()=>Load(Mutate(n=>n["source"]!["revision"]="wrong")));
 Reject($"{id} wrong configured entry",()=>Load(lf,row with {ExperimentalNavigation=row.ExperimentalNavigation! with {EntryX=pin.EntryX+1}}));
 // A different genuine vertex on the same surface gets through geometry validation but fails the configured entry pin.
 Reject($"{id} wrong artifact entry pin",()=>Load(Mutate(n=>{var v=n["geometry"]!["verticesUnityXYZ"]!;n["entryCandidate"]!["xyz"]=new JsonArray(v[0]!.DeepClone(),v[1]!.DeepClone(),v[2]!.DeepClone());})));
 Reject($"{id} invalid NaN coordinate",()=>Load(Mutate(n=>n["entryCandidate"]!["xyz"]![0]="NaN")));
 Reject($"{id} overflowing numeric entry",()=>Load(Mutate(n=>n["entryCandidate"]!["xyz"]![0]="OVERFLOW").Replace("\"OVERFLOW\"","1e400")));
 Reject($"{id} duplicate JSON property",()=>Load(lf.Insert(lf.IndexOf('{')+1,"\"schemaVersion\":1,")));
 Reject($"{id} invalid nonfinite geometry",()=>Load(Mutate(n=>n["geometry"]!["verticesUnityXYZ"]![0]="NaN")));
 Reject($"{id} geometry checksum retained",()=>Load(Mutate(n=>n["geometry"]!["verticesUnityXYZ"]![0]=12345)));
 Reject($"{id} matrix checksum retained",()=>Load(Mutate(n=>n["source"]!["worldMatrix3x4"]![0]=12345)));
 Reject($"{id} schema retained",()=>Load(Mutate(n=>n["schemaVersion"]=2)));
 Reject($"{id} empty budget",()=>Load(""));
 Reject($"{id} oversized budget",()=>Load(new string(' ',2*1024*1024+1)));
 Reject($"{id} direct loader oversized budget",()=>NewRegisteredRoadNavigation.LoadRegisteredCandidate((int)id,new byte[2*1024*1024+1]));
}
Console.WriteLine($"PASS total={checks}");
