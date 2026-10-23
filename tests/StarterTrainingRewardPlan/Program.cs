using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.BusinessHost.StarterTraining;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Reply=Jianxia2.BusinessHost.StarterStory.StarterStoryReply;
if(args.Length>0&&args[0]=="--cold-store-child"){ColdStoreBoundary.RunChild(args);return;}
if(args.Length!=1)throw new ArgumentException("repository-root required");
string root=Path.GetFullPath(args[0]);int checks=0;
void Check(bool v,string label){checks++;if(!v)throw new InvalidOperationException(label);}
#if !BASELINE_ONLY
void Reject(Action action,string label){bool failed=false;try{action();}catch(InvalidDataException){failed=true;}Check(failed,label);}
string trainingRoot=Path.Combine(root,"server-business/Online/StarterTraining/Resources");
var catalog=StarterTrainingCatalog.Load(trainingRoot);var plan=catalog.RewardPlan;
Check(plan.Experience==80&&plan.Cash==500,"original hardcoded golden amounts");
Check(plan.Actions.Select(a=>a.SourceId).SequenceEqual(new[]{248,252}),"original effect order");
using var contract=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(trainingRoot,"source-contract.json")));
var rows=contract.RootElement.GetProperty("actions");
foreach(string refs in new[]{"248&248","999999","248","252&248","248&706","248&966","248&252&241",""})
 Reject(()=>StarterTrainingRewardPlan.Compile(refs,rows),"reject unsupported finish:"+refs);
foreach(string invalid in new[]{"0","-1","2147483648","bad"})
{
 var altered=JsonNode.Parse(rows.GetRawText())!.AsArray();altered.Single(n=>n!["cells"]![0]!.GetValue<string>()=="252")!["cells"]![2]=invalid;
 using var d=JsonDocument.Parse(altered.ToJsonString());Reject(()=>StarterTrainingRewardPlan.Compile("248&252",d.RootElement),"reject amount:"+invalid);
}
var extra=JsonNode.Parse(rows.GetRawText())!.AsArray();extra.Single(n=>n!["cells"]![0]!.GetValue<string>()=="248")!["cells"]![3]="unexpected";
using(var d=JsonDocument.Parse(extra.ToJsonString()))Reject(()=>StarterTrainingRewardPlan.Compile("248&252",d.RootElement),"reject extra parameter");
var duplicate=JsonNode.Parse(rows.GetRawText())!.AsArray();duplicate.Add(duplicate.Single(n=>n!["cells"]![0]!.GetValue<string>()=="248")!.DeepClone());
using(var d=JsonDocument.Parse(duplicate.ToJsonString()))Reject(()=>StarterTrainingRewardPlan.Compile("248&252",d.RootElement),"reject duplicate definition");
#endif
string temp=Path.Combine(Path.GetTempPath(),"training-reward-plan-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try
{
 var clock=new Clock();
 string noCompletionSave=Path.Combine(temp,"before-completion");Directory.CreateDirectory(noCompletionSave);
 using(var f=new Fixture(root,temp,clock))
 {
  void Good(Reply r,string label)=>Check(r.Accepted&&r.Saved,label+":"+r.Code);
  void Step(int id,string from,string to){f.At(from);Good(f.Accept(id,from),"accept"+id);f.At(to);Good(f.Finish(id,to),"finish"+id);}
  Step(261,"yesou","yesou");Step(262,"yesou","weapons");
  f.At("weapons");Good(f.Accept(263,"weapons"),"accept263");var weapon=f.Player.Inventory.Items.Values.Single();Good(f.Service.Equip(f.Caller,weapon.InstanceId,weapon.Generation,2,f.Player.Revision),"equip");Good(f.Finish(263,"weapons"),"finish263");
  foreach(var s in new[]{(264,"weapons","mens-clothing"),(266,"mens-clothing","accessories"),(268,"accessories","medicine"),(269,"medicine","general-store"),(270,"general-store","yesou"),(271,"yesou","city-guard"),(272,"city-guard","martial-teacher")})Step(s.Item1,s.Item2,s.Item3);
  Good(f.Accept(273,"martial-teacher"),"accept273");
  File.Copy(Path.Combine(temp,"business-world.json"),Path.Combine(noCompletionSave,"business-world.json"));
  var before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
  Check(!f.Finish(273,"martial-teacher").Accepted,"unfinished targets rejected");Check(before==JsonSerializer.Serialize(f.Store.State,BusinessStore.Json),"premature finish unchanged");
  foreach(int id in new[]{1,2,3})for(int hit=0;hit<3;hit++){var target=f.Player.StarterTraining!.Targets.Single(t=>t.TargetId==id);f.Move(target.Position);clock.Advance();Good(f.Service.AttackTraining(f.Caller,id,target.Generation,f.Player.Revision),"training attack");}
  f.At("martial-teacher");long xp=f.Player.Experience,cash=f.Actor.Economy!.Cash!.Value;
  var reply=f.Finish(273,"martial-teacher");Good(reply,"finish273");
  Check(f.Player.Experience==xp+80&&f.Actor.Economy.Cash==cash+500,"real original reward golden");
  Check(reply.Effects.TakeLast(2).Select(e=>e.SourceId).SequenceEqual(new[]{248,252}),"real source order golden");
  Check(reply.Effects.TakeLast(2).Select(e=>e.Kind).SequenceEqual(new[]{"experience","cash"}),"real effect kinds");
  before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);Check(!f.Finish(273,"martial-teacher").Accepted,"duplicate finish rejected");Check(before==JsonSerializer.Serialize(f.Store.State,BusinessStore.Json),"duplicate unchanged");
  BusinessStore.Validate(f.Store.State);Check(f.Player.StarterTraining!.Completion is not null,"receipt saved");
 }
 using(var f=new Fixture(root,temp,clock))
 {
  var training=f.Player.StarterTraining!;var original=training.Completion!;Check(original is not null,"normal Store reopen receipt");
  Check(original!.ExperienceAfter-original.ExperienceBefore==80&&original.CashAfter-original.CashBefore==500,"reopened exact rewards");BusinessStore.Validate(f.Store.State);
  foreach(bool mutateCash in new[]{true,false})
  {
   training.Completion=mutateCash?original with {CashAfter=original.CashAfter+1}:original with {ExperienceAfter=original.ExperienceAfter+1};
   bool rejected=false;try{BusinessStore.Validate(f.Store.State);}catch(InvalidDataException){rejected=true;}finally{training.Completion=original;}
   Check(rejected,"forged reward receipt rejected");BusinessStore.Validate(f.Store.State);
  }
 }
#if !BASELINE_ONLY
 ColdStoreBoundary.Verify(temp,noCompletionSave,Check);
#endif
 Console.WriteLine("PASS "+checks+" pure parser/Service/Store checks; no listener or game");
}
finally{Directory.Delete(temp,true);}
sealed class Clock:TimeProvider
{
 private long ticks;public override long TimestampFrequency=>1000;
 public override long GetTimestamp()=>ticks;
 public override DateTimeOffset GetUtcNow()=>new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero).AddMilliseconds(ticks);
 public void Advance()=>ticks+=2000;
}
sealed class Fixture:IDisposable
{
 internal BusinessStore Store{get;}internal StarterStoryService Service{get;}internal AdventureNavigation Navigation{get;}
 internal StoredAdventurePlayer Player=>Store.State.AdventurePlayers[1];internal LearningActor Actor=>Store.State.Gameplay.Actors[1];internal StarterStoryCaller Caller=new(1,1,"trainingplan",100);
 internal Fixture(string root,string directory,Clock clock)
 {
  Store=new(directory,WantedLifecycleWorlds.All);
  if(Store.State.Characters.Count==0){var c=PasswordCredentials.Create(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));Store.State.Accounts.Add("trainingplan",new(){Username="trainingplan",Salt=c.Salt,PasswordHash=c.Hash});var nonce=AdventureInitialPolicy.Digest("training-reward-plan");Store.CreateAdventurePlayer("trainingplan",AdventureInitialPolicy.CreationKey("trainingplan",nonce),nonce,AdventureInitialPolicy.RequestDigest("任务测试",1011,"male"),"任务测试",1011,"male",clock.GetUtcNow(),(_,_)=>()=>{});}
  string online=Path.Combine(root,"server-business/Online");Navigation=AdventureNavigation.Load(Path.Combine(online,AdventureNavigation.ResourceRelativePath));
  var cat=StarterStoryCatalog.LoadOrdinaryMobileProfile(Path.Combine(online,StarterStoryCatalog.ResourceRelativePath)).WithCityTour(Path.Combine(online,"CityTour/Resources")).WithStarterTraining(Path.Combine(online,"StarterTraining/Resources")).WithStarterTown(Path.Combine(online,"StarterTown/Resources"));
  Service=new(Store.State,cat,Navigation,c=>c==Caller?null:"owner",(next,publish)=>Store.CommitStarterStory(next,publish),()=>true,time:clock);
 }
 internal Reply Accept(int id,string npc)=>Service.Accept(Caller,npc,id,Player.Revision);
 internal Reply Finish(int id,string npc)=>Service.Finish(Caller,npc,id,Player.Revision);
 // Isolated test positioning, not a movement or network test. Normal save validator remains active.
 internal void At(string key){var npc=StarterTownContacts.ForGender("male").Single(n=>n.Key==key);if(!AdventureNavigation.TryQuantize(npc.Position.X,npc.Position.Z,out var p))throw new InvalidOperationException("position");Move(p);}
 internal void Move(AdventurePosition p){Player.Position=p;Player.Revision++;Actor.Map=p.Map;Actor.X=p.ScriptX;Actor.Y=p.ScriptY;Actor.Revision++;Store.Save();}
 public void Dispose()=>Store.Dispose();
}
