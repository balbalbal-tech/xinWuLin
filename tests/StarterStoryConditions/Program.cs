using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=2)throw new ArgumentException("repository-root report");
string root=Path.GetFullPath(args[0]),temp=Path.Combine(Path.GetTempPath(),"conditions-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);int count=0;
void Check(bool ok,string label){count++;if(!ok)throw new Exception(label);}
void Reject(Action act,string label){count++;try{act();}catch(InvalidDataException){return;}throw new Exception("accepted "+label);}
var source=JsonNode.Parse(File.ReadAllText(Path.Combine(root,"server-business/Online/StarterStory/Resources/first-slice-source-contract.json")))!;
var catalog=StarterStoryCatalog.Load(Path.Combine(root,"server-business/Online/StarterStory/Resources"));
JsonElement Rows(JsonNode data)=>JsonSerializer.SerializeToElement(data["conditions"]);
JsonNode Row(JsonNode data,string id)=>data["conditions"]!.AsArray().Single(r=>r!["cells"]![0]!.GetValue<string>()==id)!;
StarterStoryCatalog Synthetic(JsonNode data){
 var definitions=catalog.Definitions.ToDictionary(x=>x.Key,x=>x.Value);
 foreach(var row in data["tasks"]!.AsArray()){
  var c=row!["cells"]!;int id=int.Parse(c[1]!.GetValue<string>());
  definitions[id]=definitions[id] with{Conditions=StarterStoryConditionRules.Compile(c[5]!.GetValue<string>(),c[6]!.GetValue<string>(),Rows(data))};
 }
 return (StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{definitions,null,null,null});
}
try{
 Check(catalog.Definitions.Values.All(d=>d.Conditions is not null),"compiled all original tasks");
 Check(catalog.Definitions[261].Conditions!.Accept.Select(c=>c.SourceId).SequenceEqual(new[]{296,303,822}),"source order");
 Check(catalog.Definitions[261].Conditions!.Finish.Count==0,"empty finish conjunction true");
 Check(catalog.Definitions[262].Conditions!.Accept.Single().Kind==StarterStoryConditionKind.PreviousTaskComplete,"original ExTask");
 Check(catalog.Definitions[263].Conditions!.Finish.Single().Key==2,"original equipment slot");
 using(var f=new StoryFixture(root,Path.Combine(temp,"original"))){
  f.At("yesou");Check(f.Accept(262,"yesou").Code=="starter_prerequisite","predecessor gate");
  Check(f.Accept(261,"yesou").Accepted&&f.Finish(261,"yesou").Accepted,"original 261");
  Check(f.Accept(262,"yesou").Accepted,"completed prior admitted");f.At("weapons");Check(f.Finish(262,"weapons").Accepted&&f.Accept(263,"weapons").Accepted,"original 262-263");
  var bytes=f.Bytes();int writes=f.Writes;Check(f.Finish(263,"weapons").Code=="starter_equipment_required"&&writes==f.Writes&&bytes.SequenceEqual(f.Bytes()),"equipment fails atomically");
  Check(f.Equip().Accepted&&f.Finish(263,"weapons").Accepted,"equipped source satisfies config");
 }
 using(var f=new StoryFixture(root,Path.Combine(temp,"original"))){Check(f.Player.Experience==30&&f.Actor.Economy!.Cash==50,"cold existing save");Check(!f.Finish(263,"weapons").Accepted,"duplicate reject");}
 var level=source.DeepClone();Row(level,"296")["cells"]![2]="2";
 using(var f=new StoryFixture(root,Path.Combine(temp,"level"),fixtureCatalog:Synthetic(level))){
  f.At("yesou");var bytes=f.Bytes();int writes=f.Writes;
  Check(f.Accept(261,"yesou").Code=="starter_prerequisite"&&f.Writes==writes&&bytes.SequenceEqual(f.Bytes()),"configured minimum2 rejects actual level1 without mutations");
 }
 var noObjective=source.DeepClone();noObjective["tasks"]![2]!["cells"]![6]="";
 using(var f=new StoryFixture(root,Path.Combine(temp,"view"),fixtureCatalog:Synthetic(noObjective))){
  f.Through262();f.At("weapons");Check(f.Accept(263,"weapons").Accepted,"view fixture accepted");
  var view=f.Service.View(f.Caller,"weapons")!.Tasks.Single(t=>t.TaskId==263);
  Check(view.ObjectiveMet&&view.CanFinish,"view and mutation use identical configured finish predicate");
 }
 var remap=source.DeepClone();Row(remap,"296")["cells"]![0]="1296";remap["tasks"]![0]!["cells"]![5]="1296&303&822";
 using(var f=new StoryFixture(root,Path.Combine(temp,"remap"),fixtureCatalog:Synthetic(remap))){f.At("yesou");Check(f.Accept(261,"yesou").Accepted,"rule ids from config not switch");}
 var variable=source.DeepClone();Row(variable,"303")["cells"]![3]="1";
 using(var f=new StoryFixture(root,Path.Combine(temp,"variable"),fixtureCatalog:Synthetic(variable))){f.At("yesou");Check(f.Accept(261,"yesou").Code=="starter_prerequisite","configured task variable equality");}
 using(var f=new StoryFixture(root,Path.Combine(temp,"failure"))){f.At("yesou");var bytes=f.Bytes();f.BeforeWrite=_=>throw new IOException("injected");Check(f.Accept(261,"yesou").Code=="starter_save_failed"&&bytes.SequenceEqual(f.Bytes()),"condition success does not bypass commit");f.BeforeWrite=null;Check(f.Accept(261,"yesou").Accepted,"retry once");Check(!f.Accept(261,"yesou").Accepted,"replay no second increment");}
 void Bad(Action<JsonNode> edit,string label){var data=source.DeepClone();edit(data);Reject(()=>StarterStoryConditionRules.Compile("296&303&822","",Rows(data)),label);}
 Bad(d=>Row(d,"296")["cells"]![1]="Script","unknown condition kind");
 foreach(string value in new[]{"0","-1","101","2147483648","1.5"," 1","+1"})Bad(d=>Row(d,"296")["cells"]![2]=value,"invalid level "+value);
 Bad(d=>Row(d,"296")["cells"]![3]="1","unsupported rebirth");
 Bad(d=>Row(d,"303")["cells"]![2]="9999","unknown variable");
 Bad(d=>Row(d,"303")["cells"]![4]="6","unsupported comparator");
 Bad(d=>Row(d,"822")["cells"]![2]="2","unsupported route mode");
 Bad(d=>Row(d,"7000")["cells"]![5]="10016","unknown equipment");
 Bad(d=>d["conditions"]!.AsArray().Add(Row(d,"296").DeepClone()),"duplicate row");
 Bad(d=>d["conditions"]!.AsArray().Add((JsonNode?)null),"null row");
 Bad(d=>d["conditions"]!.AsArray().Add(JsonValue.Create(42)),"number row");
 Bad(d=>Row(d,"296")["cells"]![2]=1,"numeric cell");
 Bad(d=>Row(d,"296")["cells"]![2]=null,"null cell");
 foreach(string refs in new[]{"","296&296","99999","296|303","296&","7000"})Reject(()=>StarterStoryConditionRules.Compile(refs,"",Rows(source)),"invalid accept refs "+refs);
 Reject(()=>StarterStoryConditionRules.Compile("296","296",Rows(source)),"finish phase restriction");
 Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);File.WriteAllText(args[1],JsonSerializer.Serialize(new{passed=true,assertions=count}));Console.WriteLine("PASS "+count);
}finally{Directory.Delete(temp,true);}
