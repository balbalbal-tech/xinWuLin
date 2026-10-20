using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileAggregatedQiExtensionContract;
if(args.Length!=4)throw new ArgumentException("checkout maps actual-private-TCP-save fresh-output");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh output required");
byte[] original=File.ReadAllBytes(Path.Combine(source,"business-world.json")),marker=File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"));
var old=JsonNode.Parse(original)!;bool endurance=old["MobileTumoWorld"]!["Version"]!.GetValue<int>()==50;
string id=old["MobileAggregatedQiExtensions"]!.AsObject().Single().Key;
JsonObject Qi(JsonNode n)=>n["MobileAggregatedQiExtensions"]![id]!.AsObject();
JsonObject Ledger(JsonNode n)=>n["MobileTumoCasts"]![id]!.AsObject();
JsonObject Cast(JsonNode n,string def)=>Ledger(n)["Casts"]!.AsArray().First(c=>c!["DefinitionId"]!.GetValue<string>()==def&&c["RootImpact"] is not null)!.AsObject();
JsonObject Ji(JsonNode n)=>Cast(n,C.JingangDefinitionId);JsonObject Mei(JsonNode n)=>Cast(n,C.MeihuaDefinitionId);
_=Ji(old)["JingangCleanup"]!["ElapsedFromAcceptanceMs"]!.GetValue<long>();_=Mei(old)["AggregatedQiExtension"]!["PrimaryGainSourceSkill"]!.GetValue<int>();
var cases=new List<(string Name,Action<JsonNode>? Mutate)>{("unchanged",null),
("policy-id",n=>Qi(n)["PolicyId"]="original-owner"),("policy-hash",n=>Qi(n)["PolicySha256"]=new string('0',64)),
("opening-reset",n=>Qi(n)["OpeningCurrent"]=7),("first-sequence",n=>Qi(n)["Upgrade"]!["FirstSequence"]=999999),
("upgrade-operation",n=>Qi(n)["Upgrade"]!["Operation"]=new string('0',64)),("receipt-delta",n=>Qi(n)["Receipts"]![0]!["AppliedDelta"]=77),
("no-extension-owner",n=>n.AsObject().Remove("MobileAggregatedQiExtensions")),
("wrong-meihua-gain-source",n=>Mei(n)["AggregatedQiExtension"]!["PrimaryGainSourceSkill"]=2481),
("cost-forged-gain",n=>Ji(n)["AggregatedQiExtension"]!["PrimaryGainSourceSkill"]=2377),
("source-phase-cast-not-cleanup",n=>Ji(n)["JingangCleanup"]!["SourcePhase"]=2),
("early-cleanup865",n=>Ji(n)["JingangCleanup"]!["ElapsedFromAcceptanceMs"]=865),
("cleanup-ordinal2",n=>Ji(n)["JingangCleanup"]!["Ordinal"]=2),
("missing-cleanup",n=>Ji(n).Remove("JingangCleanup")),("missing-jingang-snapshot",n=>Ji(n).Remove("JingangSnapshot")),
("jingang-foreign-meihua",n=>Ji(n)["MeihuaSnapshot"]=Mei(n)["MeihuaSnapshot"]!.DeepClone()),
("meihua-foreign-jingang",n=>Mei(n)["JingangSnapshot"]=Ji(n)["JingangSnapshot"]!.DeepClone()),
("meihua-foreign-cleanup",n=>Mei(n)["JingangCleanup"]=Ji(n)["JingangCleanup"]!.DeepClone()),
("jingang-value-policy",n=>Ledger(n)["JingangValuePolicyId"]="original-birth"),
("jingang-value-hash",n=>Ledger(n)["JingangValuePolicySha256"]=new string('0',64)),
("jingang-marker-first",n=>Ledger(n)["JingangValuePolicyFirstSequence"]=999999),
("jingang-bone-value",n=>Ji(n)["JingangSnapshot"]!["Attributes"]!["RootBone"]=11),
("jingang-bone-null",n=>Ji(n)["JingangSnapshot"]!["Attributes"]!["RootBone"]=null),
("jingang-witness-world",n=>Ji(n)["JingangSnapshot"]!["Attributes"]!["WorldHash"]=new string('0',64)),
("jingang-future-player",n=>Ji(n)["JingangSnapshot"]!["Attributes"]!["PlayerRevision"]=long.MaxValue)};
foreach(string field in new[]{"AcceptedPlayerRevisionBefore","MovementSession","PrimaryGainSourceSkill"}){string f=field;cases.Add(("required-stamp-"+f,n=>Mei(n)["AggregatedQiExtension"]!.AsObject().Remove(f)));}
foreach(string field in new[]{"SourcePhase","Ordinal","ElapsedFromAcceptanceMs"}){string f=field;cases.Add(("required-cleanup-"+f,n=>Ji(n)["JingangCleanup"]!.AsObject().Remove(f)));}
if(Qi(old)["Upgrade"]!["Legacy"] is not null)
{
 foreach(string field in new[]{"Current","Revision","ReceiptCount","CanonicalSha256","Activation"}){string f=field;cases.Add(("required-anchor-"+f,n=>Qi(n)["Upgrade"]!["Legacy"]!.AsObject().Remove(f)));}
 cases.Add(("anchor-reinitialize",n=>Qi(n)["Upgrade"]!["Legacy"]=null));cases.Add(("anchor-balance",n=>Qi(n)["Upgrade"]!["Legacy"]!["Current"]=7));cases.Add(("legacy-owner-removed",n=>n.AsObject().Remove("MobileAggregatedQi")));
}
if(Ledger(old)["Casts"]!.AsArray().Any(c=>c!["DefinitionId"]!.GetValue<string>()==MobileQiongtuRootContract.DefinitionId))
{
 JsonObject Qt(JsonNode n)=>Cast(n,MobileQiongtuRootContract.DefinitionId);
 cases.Add(("qiongtu-foreign-qi-extension",n=>Qt(n)["AggregatedQiExtension"]=Mei(n)["AggregatedQiExtension"]!.DeepClone()));
 cases.Add(("qiongtu-foreign-jingang-snapshot",n=>Qt(n)["JingangSnapshot"]=Ji(n)["JingangSnapshot"]!.DeepClone()));
 cases.Add(("qiongtu-foreign-cleanup-stamp",n=>Qt(n)["JingangCleanup"]=Ji(n)["JingangCleanup"]!.DeepClone()));
 cases.Add(("jingang-foreign-qiongtu-snapshot",n=>Ji(n)["QiongtuSnapshot"]=Qt(n)["QiongtuSnapshot"]!.DeepClone()));
}
Directory.CreateDirectory(output);var results=new List<object>();
foreach(var test in cases)
{
 string folder=Path.Combine(output,test.Name);Directory.CreateDirectory(folder);foreach(string f in Directory.GetFiles(source,"*.json"))File.Copy(f,Path.Combine(folder,Path.GetFileName(f)));
 string file=Path.Combine(folder,"business-world.json");if(test.Mutate is not null){var n=JsonNode.Parse(original)!;test.Mutate(n);File.WriteAllText(file,n.ToJsonString(new(){WriteIndented=true}));}
 byte[] before=File.ReadAllBytes(file),beforeMarker=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));bool accepted=false;string code="";
 string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
 string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",endurance?"--mobile-blade-root-endurance":"--mobile-blade-root-combat","true"];
 try{var h=new BusinessServer(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:MobileBootstrapLaunch.Parse(cli)!));accepted=true;h.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(Exception e)when(e is InvalidDataException or JsonException or NotSupportedException){code=e.Message;}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(file))&&beforeMarker.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")));
 bool pass=unchanged&&(test.Mutate is null?accepted:!accepted&&code.Length>0);results.Add(new{test=test.Name,pass,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});Console.WriteLine($"{(pass?"PASS":"FAIL")} QI24_COLD {test.Name} accepted={accepted} unchanged={unchanged} code={code}");if(!pass)throw new Exception("cold test failed "+test.Name);
}
if(!original.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"business-world.json")))||!marker.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"))))throw new Exception("original fixture changed");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,count=cases.Count,originalUnchanged=true,scope="actual Host constructors on private copies of actual TCP receipts; tamper never sent as positive gameplay",results},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("QI24_ACTUAL_COLD_PASS "+cases.Count);
