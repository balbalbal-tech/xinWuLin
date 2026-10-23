using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.World;
using Jianxia2.Shared;

var expected = new Dictionary<uint,int> { [1001]=4,[2171]=4,[2249]=3,[1010]=9,[2177]=9,[1006]=7,[1008]=5,[1009]=6,[1011]=10,[1002]=8,[1005]=1,[1007]=2,[1013]=12,[1015]=15,[1012]=11,[1014]=13,[1004]=14 };
foreach (var pair in expected) if (SourceEquippedLocomotion.ThirdClass(pair.Key)!=pair.Value) throw new Exception("original class changed");
if (SourceEquippedLocomotion.ThirdClass(0)!=0 || SourceEquippedLocomotion.ThirdClass(uint.MaxValue)!=-1) throw new Exception("empty/unknown class changed");
foreach (var alias in ConfiguredWeaponDefinitions.Entries)
    if (SourceEquippedLocomotion.ThirdClass(alias.Type)!=(expected.TryGetValue(alias.VisualAlias,out var value)?value:-1)) throw new Exception("registered direct alias class differs");
using var stream=typeof(SourceEquippedLocomotion).Assembly.GetManifestResourceStream("Jianxia2.Client.EquipmentLocomotion.v1.json")??throw new Exception("resource missing");
using var reader=new StreamReader(stream);string original=reader.ReadToEnd();
var method=typeof(SourceEquippedLocomotion).GetMethod("ParseClasses",BindingFlags.NonPublic|BindingFlags.Static)!;
IReadOnlyDictionary<uint,int> Parse(string text)=>(IReadOnlyDictionary<uint,int>)method.Invoke(null,new object[]{Encoding.UTF8.GetBytes(text)})!;
void Reject(string text)
{
    try{Parse(text);}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){return;}
    throw new Exception("invalid configuration accepted");
}
void Mutate(Action<JsonObject> edit){var root=JsonNode.Parse(original)!.AsObject();edit(root);Reject(root.ToJsonString());}
Parse(original);
Mutate(r=>r["schemaVersion"]=2);
Mutate(r=>r["extra"]=1);
Mutate(r=>r.Remove("source"));
Mutate(r=>r["items"]![0]!["thirdClass"]=0);
Mutate(r=>r["items"]![0]!["thirdClass"]=16);
Mutate(r=>r["items"]![0]!["thirdClass"]=1.5);
Mutate(r=>r["items"]![0]!["unityItem"]=0);
Mutate(r=>r["items"]![0]!["unityItem"]=-1);
Mutate(r=>r["items"]![0]!["unityItem"]=r["items"]![1]!["unityItem"]!.DeepClone());
Mutate(r=>r["items"]=new JsonArray());
foreach(var alias in ConfiguredWeaponDefinitions.Entries)Mutate(r=>r["items"]![0]!["unityItem"]=alias.Type);
Reject(original.Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"schemaVersion\": 1"));
var addition=JsonNode.Parse(original)!.AsObject();addition["items"]!.AsArray().Add(new JsonObject{["unityItem"]=20000,["thirdClass"]=6});
if(Parse(addition.ToJsonString())[20000]!=6)throw new Exception("configuration-only row not read");
Console.WriteLine("17 source classes, registered aliases, unknown/unarmed and strict configuration cases passed");
