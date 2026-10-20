using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length<4)throw new ArgumentException("root maps actual-save fresh-output optional-historical-saves");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
byte[] original=File.ReadAllBytes(Path.Combine(source,"business-world.json")),marker=File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"));
JsonObject Owner(JsonNode n)=>n["MobileTumoCasts"]!.AsObject().Select(x=>x.Value!.AsObject()).First(x=>x["Casts"]!.AsArray().Any(c=>c!["SourceSkillId"]?.GetValue<int>()==2336));
JsonObject Cast(JsonNode n,int gs=2336)=>Owner(n)["Casts"]!.AsArray().First(c=>c!["SourceSkillId"]!.GetValue<int>()==gs&&c["Status"]!.GetValue<string>()=="resolved")!.AsObject();
JsonObject Physical(JsonNode n)=>Cast(n)["QiongtuSnapshot"]!["Stick"]!.AsObject();
JsonObject Trace(JsonNode n)=>Cast(n)["RootImpact"]!["Trace"]!.AsObject();
void Increment(JsonObject n,string property)=>n[property]=n[property]!.GetValue<long>()+1;
JsonObject Witness(JsonNode n)=>Cast(n)["QiongtuSnapshot"]!["Attributes"]!.AsObject();
var cases=new(string Name,string Prefix,Action<JsonNode>? Mutate)[]{
 ("unchanged","",null),
 ("policy","qiongtu_",n=>Owner(n)["QiongtuPolicyId"]="forged"),
 ("hash","qiongtu_",n=>Owner(n)["QiongtuPolicySha256"]=new string('0',64)),
 ("first-sequence","qiongtu_",n=>Increment(Owner(n),"QiongtuPolicyFirstSequence")),
 ("removed-marker","qiongtu_",n=>{Owner(n).Remove("QiongtuPolicyId");Owner(n).Remove("QiongtuPolicySha256");Owner(n).Remove("QiongtuPolicyFirstSequence");}),
 ("GS-child-not-root","",n=>Cast(n)["SourceSkillId"]=2340),
 ("Unity-alias","",n=>Cast(n)["DisplaySkillId"]=11806),
 ("mana-cost","",n=>Cast(n)["ManaCost"]=3),
 ("mana-refund","",n=>Increment(Cast(n),"MpAfter")),
 ("wrong-weapon","",n=>Cast(n)["Requirement"]!["WeaponType"]=1006),
 ("snapshot-removed","",n=>Cast(n).Remove("QiongtuSnapshot")),
 ("attribute-null","",n=>Witness(n)["Strength"]=null),
 ("attribute-omitted","",n=>Witness(n).Remove("RootBone")),
 ("attribute-changed","",n=>Increment(Witness(n),"Observe")),
 ("attribute-policy","",n=>Witness(n)["PolicyHash"]="bad"),
 ("foreign-generation","",n=>Increment(Witness(n),"Generation")),
 ("foreign-world","",n=>Witness(n)["WorldPolicy"]="forged"),
 ("future-actor-revision","",n=>Witness(n)["ActorRevision"]=999999),
 ("future-player-revision","",n=>Witness(n)["PlayerRevision"]=999999),
 ("future-owner-revision","",n=>Witness(n)["WeaponOwnerRevision"]=999999),
 ("source-instance-staff","",n=>Physical(n)["SourceInstanceId"]=3),
 ("source-detail-spear","",n=>Physical(n)["Detail"]=6),
 ("packed-source","",n=>Increment(Physical(n),"PhysicalPacked")),
 ("seed-source","",n=>Increment(Physical(n),"ItemSeed")),
 ("external-endpoint","",n=>Increment(Trace(n)["PhysicalAttack"]!.AsObject(),"ExternalSeedAfter")),
 ("probability-endpoint","",n=>Increment(Trace(n),"SeedAfter")),
 ("external-draw-count","",n=>Increment(Trace(n)["PhysicalAttack"]!.AsObject(),"ExternalDrawCount")),
 ("damage","",n=>Increment(Trace(n),"Damage")),
 ("invented-child-impact","",n=>Cast(n)["FollowupImpact"]=Cast(n)["RootImpact"]!.DeepClone()),
 ("zero-cooldown","",n=>Cast(n)["Cooldown"]!["DurationMs"]=0),
 ("unknown-new-field","",n=>Owner(n)["ForgedField"]=1)
};
var results=new List<object>();int passedCount=0;
BusinessServer Open(string folder)
{
 string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
 var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
 return new(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));
}
foreach(var c in cases)
{
 string folder=Path.Combine(output,c.Name);Directory.CreateDirectory(folder);
 foreach(string f in Directory.GetFiles(source,"*.json"))File.Copy(f,Path.Combine(folder,Path.GetFileName(f)));
 string file=Path.Combine(folder,"business-world.json");
 if(c.Mutate is not null){var n=JsonNode.Parse(original)!;c.Mutate(n);File.WriteAllText(file,n.ToJsonString(new(){WriteIndented=true}));}
 byte[] before=File.ReadAllBytes(file),markerBefore=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));bool accepted=false;string code="";
 try{var h=Open(folder);accepted=true;h.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(Exception e)when(e is InvalidDataException or JsonException or NotSupportedException){code=e.Message;}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(file))&&markerBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")));
 bool passed=unchanged&&(c.Mutate is null?accepted:!accepted&&code.StartsWith(c.Prefix,StringComparison.Ordinal));
 results.Add(new{test=c.Name,passed,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});
 Console.WriteLine($"{(passed?"PASS":"FAIL")} real Host cold {c.Name} accepted={accepted} code={code} unchanged={unchanged}");if(!passed)throw new Exception(c.Name);passedCount++;
}
for(int i=4;i<args.Length;i++)
{
 string old=Path.GetFullPath(args[i]);byte[] a=File.ReadAllBytes(Path.Combine(old,"business-world.json")),b=File.ReadAllBytes(Path.Combine(old,"mobile-bootstrap-save.json"));
 string copy=Path.Combine(output,"historical-"+(i-4));Directory.CreateDirectory(copy);
 foreach(string file in Directory.GetFiles(old,"*.json"))File.Copy(file,Path.Combine(copy,Path.GetFileName(file)));
 var host=Open(copy);string decoded=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);var expected=JsonSerializer.Serialize(JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json),BusinessStore.Json);
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();bool same=decoded==expected&&a.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"mobile-bootstrap-save.json")))&&a.SequenceEqual(File.ReadAllBytes(Path.Combine(old,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(old,"mobile-bootstrap-save.json")));
 if(!same)throw new Exception("historical save changed");Console.WriteLine("PASS historical cold semantic and byte exact "+i);passedCount++;results.Add(new{test="historical"+i,passed=true,unchanged=true});
}
if(!original.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"business-world.json")))||!marker.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"))))throw new Exception("source changed");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks=passedCount,originalUnchanged=true,transport="real Host constructors over private copied actual TCP save, no source GS executable",results},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("FINALPASS QIONGTU_COLD "+passedCount);
