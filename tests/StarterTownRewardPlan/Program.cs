using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.StarterTown;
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
#endif
string townRoot=Path.Combine(root,"server-business/Online/StarterTown/Resources");
var catalog=StarterTownCatalog.Load(townRoot);
// Independent fixed golden from pre-migration ApplyTownRewards and receipt validator.
(int Id,int Exp,int Cash,int[] Order)[] golden=[(Id:274,Exp:80,Cash:0,Order:new[]{248,657}),(275,160,50,new[]{249,245}),(276,160,50,new[]{249,245}),(277,160,0,new[]{249}),(278,160,50,new[]{249,245})];
#if !BASELINE_ONLY
foreach(var g in golden){var p=catalog.RewardPlans[g.Id];Check(p.Experience==g.Exp&&p.Cash==g.Cash,"golden amounts "+g.Id);Check(p.Actions.Select(a=>a.SourceId).SequenceEqual(g.Order),"golden order "+g.Id);}
using var contract=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(townRoot,"source-contract.json")));
var rows=contract.RootElement.GetProperty("actions");
Reject(()=>StarterTownRewardPlan.Compile("248&248",rows),"duplicate reference");
Reject(()=>StarterTownRewardPlan.Compile("999999",rows),"unknown reference");
Reject(()=>StarterTownRewardPlan.Compile("657",rows),"missing experience");
Reject(()=>StarterTownRewardPlan.Compile("248&967",rows),"unsupported statistic is not ignored");
Reject(()=>StarterTownRewardPlan.Compile("245&248",rows),"wrong phase order");
var changed=JsonNode.Parse(rows.GetRawText())!.AsArray();
changed.Single(n=>n!["cells"]![0]!.GetValue<string>()=="248")!["cells"]![3]="unexpected";
using(var d=JsonDocument.Parse(changed.ToJsonString()))Reject(()=>StarterTownRewardPlan.Compile("248",d.RootElement),"unknown parameter");
#endif
string temp=Path.Combine(Path.GetTempPath(),"town-reward-plan-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try
{
 var clock=new Clock();
 string noTown=Path.Combine(temp,"no-town-copy");
 using(var f=new Fixture(root,temp,clock))
 {
  Directory.CreateDirectory(noTown);File.Copy(Path.Combine(temp,"business-world.json"),Path.Combine(noTown,"business-world.json"));
  void Good(Reply r,string label)=>Check(r.Accepted&&r.Saved,label+":"+r.Code);
  void Step(int id,string from,string to){f.At(from);Good(f.Accept(id,from),"accept"+id);f.At(to);Good(f.Finish(id,to),"finish"+id);}
  Step(261,"yesou","yesou");Step(262,"yesou","weapons");
  f.At("weapons");Good(f.Accept(263,"weapons"),"accept263");var weapon=f.Player.Inventory.Items.Values.Single();Good(f.Service.Equip(f.Caller,weapon.InstanceId,weapon.Generation,2,f.Player.Revision),"equip");Good(f.Finish(263,"weapons"),"finish263");
  foreach(var s in new[]{(264,"weapons","mens-clothing"),(266,"mens-clothing","accessories"),(268,"accessories","medicine"),(269,"medicine","general-store"),(270,"general-store","yesou"),(271,"yesou","city-guard"),(272,"city-guard","martial-teacher")})Step(s.Item1,s.Item2,s.Item3);
  Good(f.Accept(273,"martial-teacher"),"accept273");
  foreach(int id in new[]{1,2,3})for(int hit=0;hit<3;hit++){var target=f.Player.StarterTraining!.Targets.Single(t=>t.TargetId==id);f.Move(target.Position);clock.Advance();Good(f.Service.AttackTraining(f.Caller,id,target.Generation,f.Player.Revision),"training attack");}
  f.At("martial-teacher");Good(f.Finish(273,"martial-teacher"),"finish273");
  var steps=new[]{(274,"martial-teacher","martial-teacher"),(275,"martial-teacher","restaurant"),(276,"restaurant","escort"),(277,"escort","yesou"),(278,"yesou","storage")};
  foreach(var s in steps)
  {
   f.At(s.Item2);Good(f.Accept(s.Item1,s.Item2),"accept"+s.Item1);
   if(s.Item1==274)Good(f.Service.TeacherOther(f.Caller,s.Item2,f.Player.Revision),"teacher visit");
   if(s.Item1==277)Good(f.Service.ChangeSoloTeam(f.Caller,true,f.Player.Revision+":"+Guid.NewGuid().ToString("N"),f.Player.Revision),"team create");
   f.At(s.Item3);
   if(s.Item1 is 275 or 276 or 278)
   {
    // Explicit negative economy probe on this newly generated fixture only.
    // Quest history and source reward plans remain real and unchanged.
    long actualCash=f.Actor.Economy!.Cash!.Value;
    f.Actor.Economy.Cash=long.MaxValue-49;f.Store.Save();
    var stateBefore=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);byte[] diskBefore=File.ReadAllBytes(Path.Combine(temp,"business-world.json"));
    var overflow=f.Finish(s.Item1,s.Item3);
    // Saved describes the existing persistent state, not whether rejection wrote.
    Check(!overflow.Accepted&&overflow.Saved&&overflow.Code=="starter_cash_overflow","town cash overflow rejected "+s.Item1+":"+overflow.Code+":"+overflow.Accepted+":"+overflow.Saved);
    Check(stateBefore==JsonSerializer.Serialize(f.Store.State,BusinessStore.Json),"overflow state unchanged "+s.Item1);
    Check(diskBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(temp,"business-world.json"))),"overflow disk unchanged "+s.Item1);
    f.Actor.Economy.Cash=actualCash;f.Store.Save();
   }
   long xp=f.Player.Experience,cash=f.Actor.Economy!.Cash!.Value;var result=f.Finish(s.Item1,s.Item3);Good(result,"finish"+s.Item1);
   var g=golden.Single(g=>g.Id==s.Item1);Check(f.Player.Experience==xp+g.Exp&&f.Actor.Economy.Cash==cash+g.Cash,"real awarded values");Check(result.Effects.TakeLast(g.Order.Length).Select(e=>e.SourceId).SequenceEqual(g.Order),"real effect order");
   var before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);Check(!f.Finish(s.Item1,s.Item3).Accepted,"duplicate finish rejected");Check(before==JsonSerializer.Serialize(f.Store.State,BusinessStore.Json),"duplicate unchanged");
  }
  BusinessStore.Validate(f.Store.State);Check(f.Player.StarterTown!.Completions.Count==5,"five receipts");
 }
 using(var f=new Fixture(root,temp,clock)){Check(f.Player.StarterTown!.Completions.Count==5,"normal Store reopen");Check(f.Player.Experience==1110&&f.Actor.Economy!.Cash==850,"reopened golden balances");BusinessStore.Validate(f.Store.State);
  var receipts=f.Player.StarterTown.Completions;var original=receipts[275];
  receipts[275]=original with {CashAfter=original.CashAfter+1};
  bool rejected=false;try{BusinessStore.Validate(f.Store.State);}catch(InvalidDataException){rejected=true;}finally{receipts[275]=original;}
  Check(rejected,"forged receipt rejected by normal validator");BusinessStore.Validate(f.Store.State);
 }
#if !BASELINE_ONLY
 ColdStoreBoundary.Verify(temp,noTown,Check);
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
 internal StoredAdventurePlayer Player=>Store.State.AdventurePlayers[1];internal LearningActor Actor=>Store.State.Gameplay.Actors[1];internal StarterStoryCaller Caller=new(1,1,"townplan",100);
 internal Fixture(string root,string directory,Clock clock)
 {
  Store=new(directory,WantedLifecycleWorlds.All);
  if(Store.State.Characters.Count==0){var c=PasswordCredentials.Create(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));Store.State.Accounts.Add("townplan",new(){Username="townplan",Salt=c.Salt,PasswordHash=c.Hash});var nonce=AdventureInitialPolicy.Digest("town-reward-plan");Store.CreateAdventurePlayer("townplan",AdventureInitialPolicy.CreationKey("townplan",nonce),nonce,AdventureInitialPolicy.RequestDigest("任务测试",1011,"male"),"任务测试",1011,"male",clock.GetUtcNow(),(_,_)=>()=>{});}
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
