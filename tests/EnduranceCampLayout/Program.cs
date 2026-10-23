using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
int checks=0;
void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
var expected=new MobileOrdinaryDefinition[]{
        new(8,28733,1183,4058,"无赖",63.5f,0,11.5f,0,0,0),
        new(8,28734,1183,4058,"无赖",59.5f,0,7.5f,0,0,0),
        new(8,28735,1183,4058,"无赖",69.0f,0,13.0f,0,0,0),
        new(8,28736,1183,4058,"无赖",65.0f,0,17.0f,0,0,0),
        new(8,28742,1183,4058,"无赖",59.5f,0,15.5f,0,0,0),
        new(8,28743,1183,4058,"无赖",70.5f,0,18.5f,0,0,0),
        new(8,28744,1183,4058,"无赖",55.5f,0,11.5f,0,0,0),
        new(8,28745,1183,4058,"无赖",54.0f,0,6.0f,0,0,0),
        new(8,28746,1183,4058,"无赖",65.5f,0,22.5f,0,0,0),
        new(8,28747,1183,4058,"无赖",60.0f,0,21.0f,0,0,0),
        new(8,28748,1183,4058,"无赖",54.0f,0,17.0f,0,0,0),
        new(8,28782,1183,4058,"无赖",71.0f,0,24.0f,0,0,0),
        new(8,28783,1183,4058,"无赖",50.0f,0,11.0f,0,0,0),
        new(8,28784,1183,4058,"无赖",48.5f,0,5.5f,0,0,0),
        new(8,28785,1183,4058,"无赖",66.0f,0,28.0f,0,0,0),
        new(8,28787,1183,4058,"无赖",55.5f,0,24.0f,0,0,0),
        new(8,28788,1183,4058,"无赖",60.5f,0,26.5f,0,0,0),
        new(8,28789,1183,4058,"无赖",49.5f,0,20.0f,0,0,0),
        new(8,28790,1183,4058,"无赖",71.5f,0,29.5f,0,0,0),
        new(8,28791,1183,4058,"无赖",46.5f,0,15.5f,0,0,0),
        new(8,28817,1183,4058,"无赖",44.0f,0,8.5f,0,0,0),
        new(8,28818,1183,4058,"无赖",50.0f,0,25.5f,0,0,0),
        new(8,28819,1183,4058,"无赖",56.0f,0,29.5f,0,0,0),
        new(8,28820,1183,4058,"无赖",66.0f,0,33.5f,0,0,0),
        new(8,28821,1183,4058,"无赖",60.5f,0,32.5f,0,0,0),
        new(8,28824,1183,4058,"无赖",44.0f,0,20.5f,0,0,0),
        new(8,28825,1183,4058,"无赖",38.5f,0,8.0f,0,0,0),
        new(8,28826,1183,4058,"无赖",41.0f,0,14.5f,0,0,0),
    };
var actual=MobileBladeEnduranceCampContract.TargetCatalog;
Check(actual.Count==28&&MobileBladeEnduranceCampContract.CampTargets==28&&MobileBladeEnduranceCampContract.MaximumTargets==29,"unchanged counts");
Check(MobileBladeEnduranceCampContract.PolicyId=="NEW-menu25-near-portal-passive-camp-v2"&&MobileBladeEnduranceCampContract.CatalogVersion==2,"unchanged header");
for(int i=0;i<expected.Length;i++)
{
 var a=actual[i];var e=expected[i];Check(a==e,"old 11fields row"+i);
 Check(BitConverter.SingleToInt32Bits(a.X)==BitConverter.SingleToInt32Bits(e.X)&&BitConverter.SingleToInt32Bits(a.Y)==BitConverter.SingleToInt32Bits(e.Y)&&BitConverter.SingleToInt32Bits(a.Z)==BitConverter.SingleToInt32Bits(e.Z)&&BitConverter.SingleToInt32Bits(a.HeadingDegrees)==BitConverter.SingleToInt32Bits(e.HeadingDegrees),"bitwise coordinates row"+i);
 Check(MobileBladeEnduranceCampContract.IsCampTarget(e.SpawnId)&&MobileBladeEnduranceCampContract.IsTarget(e.SpawnId),"same admitted identity"+i);
}
Check(!MobileBladeEnduranceCampContract.IsCampTarget(28732)&&MobileBladeEnduranceCampContract.IsTarget(28732),"root separate");
Check(!MobileBladeEnduranceCampContract.IsTarget(28737),"unknown still rejected");
using var stream=typeof(MobileBladeEnduranceCampContract).Assembly.GetManifestResourceStream(MobileBladeEnduranceCampContract.LayoutResourceName)??throw new InvalidOperationException("real embedded missing");
using var reader=new StreamReader(stream);string original=reader.ReadToEnd();
byte[] Bytes(string s)=>Encoding.UTF8.GetBytes(s);
void Reject(string text,string label){bool failed=false;try{MobileBladeEnduranceCampContract.ValidateLayoutConfiguration(Bytes(text));}catch(InvalidDataException){failed=true;}Check(failed,label);}
void Change(Action<JsonNode> edit,string label){var root=JsonNode.Parse(original)!;edit(root);Reject(root.ToJsonString(),label);}
Change(n=>n["schema"]="wrong","schema");Change(n=>n["policyId"]="wrong","policy");Change(n=>n["catalogVersion"]=3,"version");
Change(n=>n["unknown"]=1,"unknown header");Change(n=>n.AsObject().Remove("catalogVersion"),"missing header");
Change(n=>n["targets"]!.AsArray().RemoveAt(0),"count");
Change(n=>n["targets"]![1]!["spawnId"]=28733,"duplicate identity");
Change(n=>n["targets"]![0]!["spawnId"]=28737,"unknown identity");
Change(n=>{var rows=n["targets"]!.AsArray();var first=rows[0]!.DeepClone();rows[0]=rows[1]!.DeepClone();rows[1]=first;},"sequence");
foreach(string field in new[]{"mapId","prototypeId","modelId","leftWeapon","rightWeapon"})Change(n=>n["targets"]![0]![field]=999,"identity "+field);
Change(n=>n["targets"]![0]!["name"]="not-source","name");Change(n=>n["targets"]![0]!["unknown"]=1,"unknown row");Change(n=>n["targets"]![0]!.AsObject().Remove("y"),"missing zero field");
Change(n=>n["targets"]![0]!["y"]=1,"nonzero y");Change(n=>n["targets"]![0]!["headingDegrees"]=90,"unsupported heading");
Change(n=>n["targets"]![0]!["x"]=4097,"positive ceiling");Change(n=>n["targets"]![0]!["z"]=-4097,"negative ceiling");
Change(n=>{n["targets"]![1]!["x"]=n["targets"]![0]!["x"]!.DeepClone();n["targets"]![1]!["z"]=n["targets"]![0]!["z"]!.DeepClone();},"overlap");
Reject(original.Replace("\"x\": 63.5","\"x\": 1e400",StringComparison.Ordinal),"infinite float");
Reject(original.Replace("\"schema\":","\"schema\": \"NEW-endurance-camp-layout-v2\",\"schema\":",StringComparison.Ordinal),"duplicate property");
Reject(original.Replace("\"x\": 63.5","\"x\": [[[[[0]]]]]",StringComparison.Ordinal),"depth budget");
Reject("{}","missing");Reject("[]","root array");Reject("", "empty");Reject(new string(' ',MobileBladeEnduranceCampContract.MaximumLayoutBytes+1),"bytes budget");
// Explicit NEW editable placement, never new identity/model/health authority.
var moved=JsonNode.Parse(original)!;moved["targets"]![0]!["x"]=63.75;
var parsed=MobileBladeEnduranceCampContract.ValidateLayoutConfiguration(Bytes(moved.ToJsonString()));
Check(parsed[0].X==63.75f&&parsed[0].SpawnId==expected[0].SpawnId,"layout value read from config without recompiling per-ID branch");
Check(actual[0]==expected[0],"validation cannot mutate deployed singleton");
Console.WriteLine("PASS "+checks+" camp layout parser/golden checks; no Host/listener/game");
