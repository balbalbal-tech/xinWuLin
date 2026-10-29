using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Text;
using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
partial class Program
{
 static void ExpectFault(string name,Action action){try{action();}catch(QuestStoreFaultedException){Check(name,true);return;}throw new Exception("missing exact store fault:"+name);}
 static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static void RecoveryCases(string output,string saved,PinnedPolicy policy,All31Registry registry)
 {
  string legacy=Path.Combine(output,"unchanged-existing-fresh-profile");
  using(var previous=S.FreshCombatQuestStore.Create(legacy,policy,new(1,1,0,0,0,0),registry))Check("existing fresh ordinary API remains explicit null life",previous.Read().PlayerLife is null);
  using(var previous=S.FreshCombatQuestStore.Open(legacy,policy,registry))Check("existing profile open unchanged not migrated",previous.Read().PlayerLife is null&&previous.Read().StoreRevision==0);
  foreach(string attack in new[]{"missing-life","free-heal-same-revision","revive-position-rewrite"})
  {
   string copy=Path.Combine(output,"tamper-"+attack);Directory.CreateDirectory(copy);foreach(string f in Directory.GetFiles(saved))if(!f.EndsWith(".lease",StringComparison.Ordinal))File.Copy(f,Path.Combine(copy,Path.GetFileName(f)));
   string commit=Directory.GetFiles(copy,"commit-*.json").Order(StringComparer.Ordinal).Last();var r=JsonNode.Parse(File.ReadAllBytes(commit))!.AsObject();string state=Path.Combine(copy,r["aggregateFile"]!.GetValue<string>());var a=JsonNode.Parse(File.ReadAllBytes(state))!.AsObject();
   if(attack=="missing-life")a.Remove("playerLife");
   else if(attack=="free-heal-same-revision")a["playerLife"]!["healthRevision"]=3;
   else a["position"]!["x"]=1234;
   byte[] bytes=Encoding.UTF8.GetBytes(a.ToJsonString());string h=Hash(bytes);File.WriteAllBytes(Path.Combine(copy,"state-"+h+".json"),bytes);r["aggregateSha256"]=h;r["aggregateFile"]="state-"+h+".json";File.WriteAllText(commit,r.ToJsonString());
   Reject("rehashed history "+attack,()=>{using var ignored=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(copy,policy,registry);});
  }
  DeadHistoryCases(output,policy,registry);
  foreach(bool revive in new[]{false,true})foreach(var point in new[]{QuestStoreFaultPoint.BeforeCommitPublish,QuestStoreFaultPoint.AfterCommitPublish})
  {
   string dir=Path.Combine(output,(revive?"revive-":"damage-")+point);var geometry=new Geometry();
   using(var create=S.FreshCombatQuestStore.CreateOrdinaryPlayerLife(dir,policy,new(1,1,0,0,0,0),registry))
   {if(revive){var s=create.Read();var own=create.BindAuthenticatedOwner(s.CharacterId);create.DamageOrdinaryPlayer(own,s,1,1,100);}}
   var fault=new Fault(point);
   using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry,fault))
   {
    var s=store.Read();var own=store.BindAuthenticatedOwner(s.CharacterId);S.MapJournal? journal=null;C.WorldCombatCore? combat=null;
    try
    {
     if(revive){var pos=s.Position with{MapEpoch=2,Revision=s.Position.Revision+1};var map=C.CombatMapRegistry.ForMap(registry,1);journal=store.PrepareMapEntry(own,s,()=>new(s.CharacterId,1,pos,store.Read().PlayerLife!.Hp>0),geometry);combat=C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),2,s.CharacterId,journal,geometry);s=store.Read();}
     fault.Armed=true;var expected=s;
     ExpectFault("actual publication fault "+revive+point,()=>{if(revive)store.ReviveOrdinaryPlayer(own,expected,1,2,expected.PlayerLife!.DeathNonce!,expected.Position);else store.DamageOrdinaryPlayer(own,expected,1,1,100);});
     Check("fault latches unknown "+revive+point,store.IsFaulted&&fault.Hits==1);ExpectFault("faulted no retry "+revive+point,()=>store.Read());
    }
    finally{combat?.Dispose();journal?.Dispose();}
   }
   using(var opened=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(dir,policy,registry))
   {
    var s=opened.Read();bool published=point==QuestStoreFaultPoint.AfterCommitPublish;int hp=revive?(published?100:0):(published?0:100);
    Check("cold fault atomic life "+revive+point,s.PlayerLife!.Hp==hp&&s.PlayerLife.LifeSequence==(revive&&published?2:1));Check("fault preserves zero XP inventory "+revive+point,s.TotalExperience==0&&s.Inventory.Count==0);opened.VerifyHistoryBytes();
   }
  }
 }
 static void DeadHistoryCases(string output,PinnedPolicy policy,All31Registry registry)
 {
  string save=Path.Combine(output,"dead-two-map-root");var geometry=new Geometry();
  using(var store=S.FreshCombatQuestStore.CreateOrdinaryPlayerLife(save,policy,new(1,1,0,0,0,0),registry))
  {
   var owner=store.BindAuthenticatedOwner(store.Read().CharacterId);
   void Entry(uint mapId,long epoch,bool resume)
   {
    var before=store.Read();var pos=new QuestWorldPosition((int)mapId,epoch,before.Position.Revision+1,0,0,0);var map=C.CombatMapRegistry.ForMap(registry,mapId);
    using var journal=store.PrepareMapEntry(owner,before,()=>new(before.CharacterId,1,pos,store.Read().PlayerLife!.Hp>0),geometry);
    using var core=resume?C.WorldCombatCore.RestoreCommitted(map,before.CharacterId,epoch,journal,geometry):C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),epoch,before.CharacterId,journal,geometry);
   }
   Entry(1,2,false);Entry(2,3,false);var s=store.Read();store.DamageOrdinaryPlayer(owner,s,1,1,100);Entry(2,4,true);
  }
  foreach(string attack in new[]{"removed-other-map","reordered-old-transactions"})
  {
   string copy=Path.Combine(output,attack);Directory.CreateDirectory(copy);foreach(string f in Directory.GetFiles(save))if(!f.EndsWith(".lease",StringComparison.Ordinal))File.Copy(f,Path.Combine(copy,Path.GetFileName(f)));
   string commit=Directory.GetFiles(copy,"commit-*.json").Order(StringComparer.Ordinal).Last();var r=JsonNode.Parse(File.ReadAllBytes(commit))!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(copy,r["aggregateFile"]!.GetValue<string>())))!.AsObject();var transactions=a["killQuest"]!["combatTransactions"]!.AsArray();
   if(attack=="removed-other-map"){a["mapHashes"]!.AsObject().Remove("1");transactions.RemoveAt(0);}
   else {var first=transactions[0]!.DeepClone();var second=transactions[1]!.DeepClone();transactions[0]=second;transactions[1]=first;}
   byte[] bytes=Encoding.UTF8.GetBytes(a.ToJsonString());string hash=Hash(bytes);File.WriteAllBytes(Path.Combine(copy,"state-"+hash+".json"),bytes);r["aggregateFile"]="state-"+hash+".json";r["aggregateSha256"]=hash;File.WriteAllText(commit,r.ToJsonString());
   string expected=attack=="removed-other-map"?"ordinary_dead_partition_keys":"ordinary_dead_transaction_prefix";
   try{using var bad=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(copy,policy,registry);throw new Exception("accepted "+attack);}
   catch(QuestStoreConflictException e){Check("exact rehashed dead history "+attack,e.Message==expected);}
  }
 }
 sealed class Fault(QuestStoreFaultPoint target):IQuestStoreFaultInjector
 {public bool Armed;public int Hits;public void Hit(QuestStoreFaultPoint p){if(Armed&&p==target){Armed=false;Hits++;throw new IOException("controlled ordinary life fault:"+p);}}}
}
