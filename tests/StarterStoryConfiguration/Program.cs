using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.StarterStory;
if (args.Length != 2) throw new ArgumentException("usage: repository-root report-json");
string root=Path.GetFullPath(args[0]), report=Path.GetFullPath(args[1]);
string temporary=Path.Combine(Path.GetTempPath(),"starter-config-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temporary);
int assertions=0;
void Check(bool value,string label){assertions++;if(!value)throw new InvalidOperationException(label);}
void Reject(Action action,string label){assertions++;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException){return;}throw new InvalidOperationException("accepted:"+label);}
var source=JsonNode.Parse(File.ReadAllText(Path.Combine(root,"server-business/Online/StarterStory/Resources/first-slice-source-contract.json")))!;
JsonElement Rows(JsonNode data)=>JsonSerializer.SerializeToElement(data["actionsAndRewards"]);
JsonNode Row(JsonNode data,string id)=>data["actionsAndRewards"]!.AsArray().Single(x=>(string?)x!["cells"]![0]==id)!;
StarterStoryCatalog Synthetic(StarterStoryCatalog baseline,JsonNode data){
 var definitions=baseline.Definitions.ToDictionary(x=>x.Key,x=>x.Value);
 foreach(var task in data["tasks"]!.AsArray()){
  var c=task!["cells"]!;int id=int.Parse(c[1]!.GetValue<string>());
  definitions[id]=definitions[id] with {Actions=StarterStoryActionRules.Compile(c[7]!.GetValue<string>(),c[8]!.GetValue<string>(),Rows(data))};
 }
 // Fixture-only construction: production source pins and load API are unchanged.
 var constructor=typeof(StarterStoryCatalog).GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single();
 return (StarterStoryCatalog)constructor.Invoke(new object?[]{definitions,null,null,null});
}
try{
 var catalog=StarterStoryCatalog.Load(Path.Combine(root,"server-business/Online",StarterStoryCatalog.ResourceRelativePath));
 Check(catalog.Definitions.Values.All(x=>x.Actions is not null),"all first-slice rules compiled");
 Check(catalog.Definitions[261].Actions!.Finish.Select(x=>x.SourceId).SequenceEqual(new[]{243,964}),"261 source order");
 Check(catalog.Definitions[263].Actions!.Accept.Select(x=>x.SourceId).SequenceEqual(new[]{241,657}),"263 accept source order");
 Check(catalog.Definitions[263].Actions!.FinishCash==50 && catalog.Definitions[262].Actions!.FinishItemCount==1,"derived reward summaries");
 using(var f=new StoryFixture(root,Path.Combine(temporary,"original"))){
  f.Through262();f.At("weapons");Check(f.Accept(263,"weapons").Accepted&&f.Equip().Accepted&&f.Finish(263,"weapons").Accepted,"original chain");
  Check(f.Player.Experience==30&&f.Actor.Economy!.Cash==50,"original totals");
  var before=f.Bytes();int writes=f.Writes;Check(!f.Finish(263,"weapons").Accepted&&f.Writes==writes&&before.SequenceEqual(f.Bytes()),"no duplicate rewards");
 }
 using(var f=new StoryFixture(root,Path.Combine(temporary,"original")))Check(f.Player.Experience==30&&f.Actor.Economy!.Cash==50&&f.Player.Inventory.Items.Count==1,"cold legacy reload");
 var configured=source.DeepClone();Row(configured,"243")["cells"]![2]="20";Row(configured,"245")["cells"]![2]="91";
 var fixtureCatalog=Synthetic(catalog,configured);
 using(var f=new StoryFixture(root,Path.Combine(temporary,"changed"),fixtureCatalog:fixtureCatalog)){
  f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"configured accept");var finished=f.Finish(261,"yesou");
  Check(finished.Accepted&&f.Player.Experience==20,"shared service uses configured supported EXP20 (not Mobile wrapper)");
  Check(finished.Effects.TakeLast(2).Select(x=>x.Kind).SequenceEqual(new[]{"experience","statistic"}),"source order kept");
  Check(f.Accept(262,"yesou").Accepted,"next accept");f.At("weapons");
  Check(f.Finish(262,"weapons").Accepted&&f.Accept(263,"weapons").Accepted&&f.Equip().Accepted&&f.Finish(263,"weapons").Accepted,"configured chain");
  Check(f.Player.Experience==60&&f.Actor.Economy!.Cash==91,"configured totals");
 }
 using(var f=new StoryFixture(root,Path.Combine(temporary,"changed")))Check(f.Player.Experience==60&&f.Actor.Economy!.Cash==91,"cold validation no duplicated reward constants");
 using(var f=new StoryFixture(root,Path.Combine(temporary,"atomic"),fixtureCatalog:fixtureCatalog)){
  f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"atomic accept");var before=f.Bytes();int writes=f.Writes;
  f.BeforeWrite=_=>throw new IOException("injected failure");var failed=f.Finish(261,"yesou");
  Check(!failed.Accepted&&failed.Code=="starter_save_failed"&&f.Writes==writes&&before.SequenceEqual(f.Bytes()),"failed commit no reward publication");
  f.BeforeWrite=null;Check(f.Finish(261,"yesou").Accepted&&f.Player.Experience==20,"retry once");
 }
 using(var f=new StoryFixture(root,Path.Combine(temporary,"overflow"),fixtureCatalog:fixtureCatalog)){
  f.Through262();f.At("weapons");Check(f.Accept(263,"weapons").Accepted&&f.Equip().Accepted,"overflow ready");
  f.Actor.Economy!.Cash=long.MaxValue-90;f.Persist();var before=f.Bytes();int writes=f.Writes;
  Check(f.Finish(263,"weapons").Code=="starter_cash_overflow"&&f.Writes==writes&&before.SequenceEqual(f.Bytes()),"overflow uses91 not50");
 }
 var failAfterMoney=configured.DeepClone();failAfterMoney["tasks"]![0]!["cells"]![8]="245&243&964";
 using(var f=new StoryFixture(root,Path.Combine(temporary,"mid-action"),award:(_,_)=>throw new InvalidOperationException("injected award failure"),fixtureCatalog:Synthetic(catalog,failAfterMoney))){
  f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"mid action accept");var before=f.Bytes();int writes=f.Writes;
  Check(f.Finish(261,"yesou").Code=="starter_admission_failed"&&f.Writes==writes&&f.Actor.Economy!.Cash==0&&before.SequenceEqual(f.Bytes()),"later failure rolls back earlier cash");
 }
 var remapped=source.DeepClone();Row(remapped,"243")["cells"]![0]="1243";
 foreach(var task in remapped["tasks"]!.AsArray())task!["cells"]![8]=task["cells"]![8]!.GetValue<string>().Replace("243","1243",StringComparison.Ordinal);
 using(var f=new StoryFixture(root,Path.Combine(temporary,"remapped"),fixtureCatalog:Synthetic(catalog,remapped))){
  f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"remapped accept");var finished=f.Finish(261,"yesou");
  Check(finished.Accepted&&f.Player.Experience==10&&finished.Effects.Single(x=>x.Kind=="experience").SourceId==1243,"config action ID not switch");
 }
 var unsupported=source.DeepClone();Row(unsupported,"243")["cells"]![2]="37";
 using(var f=new StoryFixture(root,Path.Combine(temporary,"unsupported"),fixtureCatalog:Synthetic(catalog,unsupported))){
  f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"unsupported accept");var before=f.Bytes();int writes=f.Writes;
  Check(f.Finish(261,"yesou").Code=="starter_admission_failed"&&f.Writes==writes&&before.SequenceEqual(f.Bytes()),"EXP37 outside existing adapter stays closed");
 }
 var reordered=source.DeepClone();reordered["tasks"]![0]!["cells"]![8]="964&243";
 using(var f=new StoryFixture(root,Path.Combine(temporary,"order"),fixtureCatalog:Synthetic(catalog,reordered))){
  f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"order accept");Check(f.Finish(261,"yesou").Effects.TakeLast(2).Select(x=>x.Kind).SequenceEqual(new[]{"statistic","experience"}),"configuration sets execution order");
 }
 void Bad(Action<JsonNode> change,string label){var bad=source.DeepClone();change(bad);Reject(()=>StarterStoryActionRules.Compile("241","243&964",Rows(bad)),label);}
 Bad(x=>Row(x,"243")["cells"]![1]="UnknownEffect","unknown kind");
 Bad(x=>Row(x,"243")["cells"]![2]="-1","negative amount");
 Bad(x=>Row(x,"243")["cells"]![2]="2147483648","overflow amount");
 Bad(x=>Row(x,"243")["cells"]![3]="extra","extra parameter");
 Bad(x=>Row(x,"241")["cells"]![2]="9999","unknown variable");
 Bad(x=>Row(x,"241")["cells"]![3]="2","counter mutation");
 Bad(x=>Row(x,"657")["cells"]![4]="","unrecovered Tv mode");
 Bad(x=>Row(x,"964")["cells"]![2]="other","unbound statistic");
 Bad(x=>Row(x,"244")["cells"]![2]="0,0,99999,1,1,-1,-1,-1,-1,-1,-1","unknown item");
 Bad(x=>x["actionsAndRewards"]!.AsArray().Add(Row(x,"243").DeepClone()),"duplicate definition");
 Reject(()=>StarterStoryActionRules.Compile("241","99999",Rows(source)),"missing reference");
 Reject(()=>StarterStoryActionRules.Compile("241","243&243",Rows(source)),"duplicate reference");
 Reject(()=>StarterStoryActionRules.Compile("243","243",Rows(source)),"accept reward");
 Reject(()=>StarterStoryActionRules.Compile("241","241",Rows(source)),"finish counter");
 Reject(()=>StarterStoryActionRules.Compile("241","",Rows(source)),"empty refs");
 string tampered=Path.Combine(temporary,"tampered");Directory.CreateDirectory(tampered);
 File.Copy(Path.Combine(root,"server-business/Online/StarterStory/Resources/manifest.json"),Path.Combine(tampered,"manifest.json"));
 File.WriteAllText(Path.Combine(tampered,"first-slice-source-contract.json"),configured.ToJsonString());Reject(()=>StarterStoryCatalog.Load(tampered),"production source pin");
 Directory.CreateDirectory(Path.GetDirectoryName(report)!);File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,assertions,scope="shared first-slice actions; Mobile261 wrapper still10EXP; no added quest admission"},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine($"PASS {assertions}");
}finally{Directory.Delete(temporary,true);}
