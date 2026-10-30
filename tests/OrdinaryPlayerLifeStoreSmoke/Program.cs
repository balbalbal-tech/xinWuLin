using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
partial class Program
{
 static int checks;static void Check(string n,bool ok){if(!ok)throw new Exception(n);Console.WriteLine("PASS "+(++checks)+" "+n);}
 static void Reject(string n,Action action){try{action();}catch(InvalidOperationException){Check(n,true);return;}catch(InvalidDataException){Check(n,true);return;}throw new Exception("accepted:"+n);}
 static void Main(string[] args)
 {
  var config=Path.Combine(args[0],"config/new-configured-world");var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));string save=Path.Combine(args[1],"ordinary");var geometry=new Geometry();string deadHash,nonce;long deadRev;
  using(var store=S.FreshCombatQuestStore.CreateOrdinaryPlayerLife(save,policy,new(1,1,0,0,0,0),registry))
  {
   var s=store.Read();Check("fresh HP100 life1 revision1",s.PlayerLife==S.OrdinaryPlayerLife.Fresh);var lease=store.BindAuthenticatedOwner(s.CharacterId);
   var hit=store.DamageOrdinaryPlayer(lease,s,1,1,25);Check("nonfatal same root",hit.PlayerLife==new S.OrdinaryPlayerLife(1,2,75,100,null)&&hit.StoreRevision==1&&hit.Position==s.Position);
   Reject("root replay",()=>store.DamageOrdinaryPlayer(lease,s,1,1,25));Reject("health replay",()=>store.DamageOrdinaryPlayer(lease,hit,1,1,25));Reject("zero damage",()=>store.DamageOrdinaryPlayer(lease,hit,1,2,0));
   var freshLease=store.BindAuthenticatedOwner(s.CharacterId);Reject("retired owner",()=>store.DamageOrdinaryPlayer(lease,hit,1,2,25));
   var moved=store.UpdateWorld(freshLease,hit,hit.Position with{Revision=1,X=1});Check("movement preserves HP",moved.PlayerLife==hit.PlayerLife);
   var dead=store.DamageOrdinaryPlayer(freshLease,moved,1,2,100);Check("fatal clamps zero nonce",dead.PlayerLife!.Hp==0&&dead.PlayerLife.HealthRevision==3&&dead.PlayerLife.DeathNonce!.Length==64);nonce=dead.PlayerLife.DeathNonce!;deadHash=dead.AggregateSha256;deadRev=dead.StoreRevision;
   Reject("damage dead",()=>store.DamageOrdinaryPlayer(freshLease,dead,1,3,1));Reject("move dead",()=>store.UpdateWorld(freshLease,dead,dead.Position with{Revision=2}));Reject("revive without new entry",()=>store.ReviveOrdinaryPlayer(freshLease,dead,1,3,nonce,dead.Position));
  }
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(save,policy,registry))
  {
   var dead=store.Read();Check("reopen dead no heal",dead.AggregateSha256==deadHash&&dead.StoreRevision==deadRev&&dead.PlayerLife!.Hp==0&&dead.PlayerLife.DeathNonce==nonce);
   var owner=store.BindAuthenticatedOwner(dead.CharacterId);var map=C.CombatMapRegistry.ForMap(registry,1);var sourceTarget=map.Monsters.Values.First();var pos=dead.Position with{MapEpoch=2,Revision=dead.Position.Revision+1,X=sourceTarget.X,Y=sourceTarget.Y,Z=sourceTarget.Z};
   using var journal=store.PrepareMapEntry(owner,dead,()=>new(dead.CharacterId,1,pos,store.Read().PlayerLife!.Hp>0),geometry);
   using var combat=C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),2,dead.CharacterId,journal,geometry);
   var entry=store.Read();Check("dead map entry persists still dead",entry.Position==pos&&entry.PlayerLife==dead.PlayerLife&&entry.StoreRevision==dead.StoreRevision+1);
   var fighter=combat.BindAuthenticatedOwner(dead.CharacterId);Check("host-stale alive flag fixture",combat.UpdateOwner(fighter,1,2,pos.Revision,pos.X,pos.Z,true));var target=combat.Snapshot().Targets.Single(x=>x.Identity.EntityId==sourceTarget.EntityId);var attack=combat.AttackAtRuntimePose(fighter,new(1,1,2,pos.Revision,target.Identity.EntityId,target.Generation,target.Revision),entry.OrdinaryPoses!.PoseRevision);Check("Store refuses dead attack despite stale core alive",attack.Code=="Rejected:commit"&&store.Read().AggregateSha256==entry.AggregateSha256);
   Reject("wrong nonce",()=>store.ReviveOrdinaryPlayer(owner,entry,1,3,new string('0',64),pos));Reject("position setter denied",()=>store.ReviveOrdinaryPlayer(owner,entry,1,3,nonce,pos with{X=999}));
   var revived=store.ReviveOrdinaryPlayer(owner,entry,1,3,nonce,pos);Check("revive exact new entry atomic life",revived.Position==pos&&revived.PlayerLife==new S.OrdinaryPlayerLife(2,4,100,100,null)&&revived.StoreRevision==entry.StoreRevision+1);
   Reject("revive replay",()=>store.ReviveOrdinaryPlayer(owner,revived,1,3,nonce,pos));Check("unrelated partitions preserved",revived.TotalExperience==0&&revived.Inventory.Count==0&&revived.Maps.Count==1);
  }
  using(var store=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(save,policy,registry)){Check("reopen revived exact",store.Read().PlayerLife==new S.OrdinaryPlayerLife(2,4,100,100,null));store.VerifyHistoryBytes();Check("history bytes",true);}
  Reject("old profile cannot open new save",()=>{using var ignored=S.FreshCombatQuestStore.Open(save,policy,registry);});
  RecoveryCases(args[1],save,policy,registry);
  Console.WriteLine("ORDINARY_LIFE_CHECKS="+checks);
 }
 sealed class Geometry:C.IServerHitGeometry{public bool Admits(C.HitSegment q)=>true;}
}
