using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.Shared;
if(args.Length!=1)throw new ArgumentException("layout JSON required");
var layout=JsonNode.Parse(File.ReadAllText(args[0]))!.AsArray();
var bundles=new List<(JsonObject Map,JsonObject Nav,JsonObject Ground,JsonObject Render)>();
int checks=0;var inputs=new List<object>();
foreach(var row in layout)
{
    var values=new List<JsonObject>();
    foreach(string key in new[]{"map","navigation","ground","rendering"})
    {
        string path=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(args[0]))!,row![key]!["path"]!.GetValue<string>()));byte[] bytes=File.ReadAllBytes(path);
        string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(hash!=row[key]!["sha256"]!.GetValue<string>())throw new InvalidDataException("fixture_pin");
        using var doc=key=="map"?JsonDocument.Parse(bytes):NewMapBundleIdentityContract.ParseSidecar(bytes);
        values.Add(JsonNode.Parse(doc.RootElement.GetRawText())!.AsObject());inputs.Add(new{key,bytes=bytes.Length,sha256=hash});
    }
    var bundle=(values[0],values[1],values[2],values[3]);bundles.Add(bundle);Validate(bundle);checks++;
}
void Validate((JsonObject Map,JsonObject Nav,JsonObject Ground,JsonObject Render) b)
{
    using var m=JsonDocument.Parse(b.Map.ToJsonString());using var n=JsonDocument.Parse(b.Nav.ToJsonString());
    using var g=JsonDocument.Parse(b.Ground.ToJsonString());using var r=JsonDocument.Parse(b.Render.ToJsonString());
    NewMapBundleIdentityContract.Validate(m.RootElement,n.RootElement,g.RootElement,r.RootElement);
}
void Reject((JsonObject Map,JsonObject Nav,JsonObject Ground,JsonObject Render) b)
{
    try{Validate(b);}catch(InvalidDataException){checks++;return;}throw new Exception("inconsistent bundle accepted");
}
var first=bundles[0];var second=bundles[1];
Reject((first.Map,second.Nav,first.Ground,first.Render));
Reject((first.Map,first.Nav,second.Ground,first.Render));
Reject((first.Map,first.Nav,first.Ground,second.Render));
var edited=(Map:first.Map.DeepClone().AsObject(),Nav:first.Nav.DeepClone().AsObject(),Ground:first.Ground.DeepClone().AsObject(),Render:first.Render.DeepClone().AsObject());
string scene="Assets/AssetUse/Scene/"+edited.Map["name"]!.GetValue<string>()+".unity";
edited.Map["sources"]![scene]=new string('a',64);Reject(edited);
edited.Ground["sourceSceneSha256"]=new string('a',64);edited.Render["sourceSceneSha256"]=new string('a',64);Validate(edited);checks++; // Consistency only, NOT original-byte authenticity.
edited.Ground.Remove("sourceSceneSha256");Reject(edited);
edited=(first.Map.DeepClone().AsObject(),first.Nav.DeepClone().AsObject(),first.Ground.DeepClone().AsObject(),first.Render.DeepClone().AsObject());
edited.Nav["navigation"]!["source"]!["commit"]=new string('b',40);Reject(edited);
edited=(first.Map.DeepClone().AsObject(),first.Nav.DeepClone().AsObject(),first.Ground.DeepClone().AsObject(),first.Render.DeepClone().AsObject());
edited.Map["id"]="10025";Reject(edited);
try{using var bad=NewMapBundleIdentityContract.ParseSidecar(new byte[]{1,2,3});throw new Exception("bad gzip accepted");}catch(InvalidDataException){checks++;}
edited=(first.Map.DeepClone().AsObject(),first.Nav.DeepClone().AsObject(),first.Ground.DeepClone().AsObject(),first.Render.DeepClone().AsObject());
edited.Nav["navigation"]!["source"]!.AsObject().Remove("scene");Reject(edited);
using(var mapDoc=JsonDocument.Parse(first.Map.ToJsonString()))
using(var navDoc=JsonDocument.Parse(first.Nav.ToJsonString()))
using(var groundDoc=JsonDocument.Parse(first.Ground.ToJsonString()))
using(var renderDoc=JsonDocument.Parse(first.Render.ToJsonString()))
{
    try{NewMapBundleIdentityContract.Validate(mapDoc.RootElement,navDoc.RootElement,groundDoc.RootElement,renderDoc.RootElement,"wrong-scene",10025);throw new Exception("wrong explicit carrier accepted");}catch(InvalidDataException){checks++;}
    using var duplicate=JsonDocument.Parse(first.Ground.ToJsonString().Insert(1,"\"schemaVersion\":1,"));
    try{NewMapBundleIdentityContract.Validate(mapDoc.RootElement,navDoc.RootElement,duplicate.RootElement,renderDoc.RootElement);throw new Exception("duplicate identity accepted");}catch(InvalidDataException){checks++;}
}
try{_ = MobileMapDefinition.Resolve(9);throw new Exception("offline carrier admitted");}catch(ArgumentOutOfRangeException){checks++;}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,bundles=bundles.Count,inputs,OriginalGsPairingRecovered=NewMapBundleIdentityContract.OriginalGsPairingRecovered,coherentEditProvesAuthenticity=false,runtimeActivation=false,gameplayTestsRun=false}));
