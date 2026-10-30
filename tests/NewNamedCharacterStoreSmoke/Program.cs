using System.Text.Json;
using System.Text.Json.Nodes;
using System.Collections.Immutable;
using S=XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class Program
{
 static int checks;
 static void Check(string label,bool yes){if(!yes)throw new Exception(label);Console.WriteLine($"PASS {++checks} {label}");}
 static void Reject(string label,Action action){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException){Check(label,true);return;}throw new Exception("unexpected accepted "+label);}
 static void Main(string[] args)
 {
  string config=args[0],baseDir=args[1];Check("fresh suite directory",!Directory.Exists(baseDir));
  var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(args[2]);using var doc=JsonDocument.Parse(bytes);var deployment=G.Deployment.Load(bytes,G.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);
  var pos=new QuestWorldPosition(1,1,0,policy.Publisher.Position.X,policy.Publisher.Position.Y,policy.Publisher.Position.Z);
  S.FreshCombatQuestStore Create(string dir,S.OrdinaryGenericFreshCreationPolicy creation)=>S.FreshCombatQuestStore.CreateOrdinaryGeneric(dir,policy,pos,registry,deployment,creation);
  S.FreshCombatQuestStore Open(string dir,S.OrdinaryGenericFreshCreationPolicy creation)=>S.FreshCombatQuestStore.OpenOrdinaryGeneric(dir,policy,registry,deployment,creation);
  string[] invalid=[""," "," 张三","张三 ","张  三","张\t三","张\n三","张\u00a0三","张\u200b三","张\u202e三","a\u0301","😀","abc/def","\ud800","\udc00",new string('张',17)];
  for(int i=0;i<invalid.Length;i++)
  {
   var path=Path.Combine(baseDir,"invalid"+i);var name=invalid[i];Reject("invalid name "+i,()=>{using var st=Create(path,S.OrdinaryGenericFreshCreationPolicy.CreateNamed(name));});Check("invalid creates no directory "+i,!Directory.Exists(path));
  }
  Reject("null name",()=>S.OrdinaryGenericFreshCreationPolicy.CreateNamed(null!));
  foreach(int career in new[]{0,3,-1,32}){var path=Path.Combine(baseDir,"badcareer"+career);Reject("career not 1/2 "+career,()=>{using var st=Create(path,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("侠客",career));});Check("invalid career no directory",!Directory.Exists(path));}
  int index=0;
  foreach(var pair in new[]{("张三",1),("Élan 2",2),("\U00020000侠",1),(new string('侠',16),2)})
  {
   string dir=Path.Combine(baseDir,"valid"+(index++));var creation=S.OrdinaryGenericFreshCreationPolicy.CreateNamed(pair.Item1,pair.Item2);string id,hash;
   using(var store=Create(dir,creation))
   {
    var r=store.Read();id=r.CharacterId;hash=r.AggregateSha256;
    Check("name actual aggregate and genesis",r.Name==pair.Item1&&r.Quest.Genesis.Name==pair.Item1);
    Check("fresh initial conditions",r.DerivedLevel==1&&r.TotalExperience==0&&r.PlayerLife!.Hp==100&&r.PlayerLife.LifeSequence==1&&r.Inventory.Count==0&&r.GenericRoot is null&&r.Quest.Genesis.CareerEnum==pair.Item2);
    var npc=policy.Publisher;var req=new Request{SchemaVersion=1,QuestId=1201,Action=QuestAction.Accept,OperationId=Guid.NewGuid().ToString("N"),ExpectedRevision=0,MapId=1,Epoch=1,Generation=1,EntityId=npc.EntityId,SpawnId=npc.SpawnId,PrototypeId=npc.PrototypeId,SourceRecordSha256=npc.SourceRecordSha256,ConditionIndex=-1,DialogueGroupId=0};
    var result=QuestModel.Apply(policy,r.Quest,req,new(1,1,1,npc.Position,npc,r.Inventory));Check("actual source1201 career gate",pair.Item2==1?result.Failure==Failure.None:result.Failure==Failure.CareerRequirement);
    Check("pure eligibility does not mutate root",store.Read().AggregateSha256==hash);
    Reject("same physical root second open rejected",()=>{using var other=Open(dir,creation);});
   }
   var marker=JsonNode.Parse(File.ReadAllText(Path.Combine(dir,"combat-quest.profile.json")))!;Check("named marker explicit v1",marker["ordinaryCreatedName"]!.GetValue<string>()==pair.Item1&&marker["ordinaryNamePolicyId"]!.GetValue<string>()==QuestModel.FreshNamedCharacterPolicyId);
   using(var store=Open(dir,creation)){Check("cold exact identity and genesis",store.Read().CharacterId==id&&store.Read().AggregateSha256==hash&&store.Read().Name==pair.Item1);}
   Reject("different named open rejected",()=>{using var st=Open(dir,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("另一个",pair.Item2));});
   Reject("old unnamed policy cannot relabel named root",()=>{using var st=Open(dir,S.OrdinaryGenericFreshCreationPolicy.Create(pair.Item2));});
   Reject("different career cannot relabel named root",()=>{using var st=Open(dir,S.OrdinaryGenericFreshCreationPolicy.CreateNamed(pair.Item1,pair.Item2==1?2:1));});
  }
  string source=Path.Combine(baseDir,"valid0"),bad=Path.Combine(baseDir,"marker-mismatch");Directory.CreateDirectory(bad);
  foreach(var file in Directory.EnumerateFiles(source))if(Path.GetFileName(file)=="combat-quest.profile.json"||Path.GetFileName(file).StartsWith("state-")||Path.GetFileName(file).StartsWith("commit-"))File.Copy(file,Path.Combine(bad,Path.GetFileName(file)));
  var badMarker=JsonNode.Parse(File.ReadAllText(Path.Combine(bad,"combat-quest.profile.json")))!;badMarker["ordinaryCreatedName"]="别名";File.WriteAllText(Path.Combine(bad,"combat-quest.profile.json"),badMarker.ToJsonString());
  Reject("valid marker name cannot relabel committed genesis",()=>{using var st=Open(bad,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("别名"));});
  var defaultDir=Path.Combine(baseDir,"default");using(var st=Create(defaultDir,S.OrdinaryGenericFreshCreationPolicy.Create()))Check("old default remains newxia",st.Read().Name=="新侠客");
  var dm=JsonNode.Parse(File.ReadAllText(Path.Combine(defaultDir,"combat-quest.profile.json")))!.AsObject();Check("default marker unchanged no named fields",!dm.ContainsKey("ordinaryCreatedName")&&!dm.ContainsKey("ordinaryNamePolicyId"));using(var st=Open(defaultDir,S.OrdinaryGenericFreshCreationPolicy.Create()))Check("default cold open unchanged",st.Read().Name=="新侠客");
  string sameDir=Path.Combine(baseDir,"named-default-name");using(var st=Create(sameDir,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("新侠客")))Check("same default text still named contract",st.Read().Name=="新侠客");
  Reject("same name named cannot use unnamed open",()=>{using var st=Open(sameDir,S.OrdinaryGenericFreshCreationPolicy.Create());});
  Reject("same name unnamed cannot use named open",()=>{using var st=Open(defaultDir,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("新侠客"));});
  foreach(string field in new[]{"ordinaryCreatedName","ordinaryNamePolicyId"})
  {
   string partial=Path.Combine(baseDir,"missing-"+field);Directory.CreateDirectory(partial);
   foreach(var file in Directory.EnumerateFiles(source))if(Path.GetFileName(file)=="combat-quest.profile.json"||Path.GetFileName(file).StartsWith("state-")||Path.GetFileName(file).StartsWith("commit-"))File.Copy(file,Path.Combine(partial,Path.GetFileName(file)));
   var node=JsonNode.Parse(File.ReadAllText(Path.Combine(partial,"combat-quest.profile.json")))!.AsObject();node.Remove(field);File.WriteAllText(Path.Combine(partial,"combat-quest.profile.json"),node.ToJsonString());
   Reject("partial marker rejected "+field,()=>{using var st=Open(partial,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("张三"));});
  }
  Console.WriteLine($"PASS TOTAL {checks} NAMED_CHARACTER_ACTUAL_STORE (source deployment pure; no Host/UI)");
 }
}
