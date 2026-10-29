using S=XinWuLin.All31ManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
class Program
{
 static int count;static void Check(string name,bool valid){if(!valid)throw new Exception(name);Console.WriteLine("PASS "+(++count)+" "+name);}
 static void Reject(string name,string reason,Action action){try{action();}catch(QuestStoreConflictException e){Check(name,e.Message==reason);return;}throw new Exception("accepted:"+name);}
 static void Main(string[] args)
 {
  string config=Path.Combine(args[0],"config/new-configured-world"),save=Path.Combine(args[1],"capability");var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var clock=new Clock();var geometry=new Geometry();
  using(var store=S.FreshCombatQuestStore.CreateOrdinaryPlayerLife(save,policy,new(1,1,0,policy.Publisher.Position.X,policy.Publisher.Position.Y,policy.Publisher.Position.Z),registry,clock))
  {
   var first=store.Read();var lease=store.BindAuthenticatedOwner(first.CharacterId);var position=first.Position with{MapEpoch=2,Revision=1};var map=C.CombatMapRegistry.ForMap(registry,1);
   using var journal=store.PrepareMapEntry(lease,first,()=>new(first.CharacterId,1,position,store.Read().PlayerLife!.Hp>0),geometry);
   using var core=C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),2,first.CharacterId,journal,geometry,clock);var fighter=core.BindAuthenticatedOwner(first.CharacterId);
   void Move(Position p){position=position with{Revision=position.Revision+1,X=p.X,Y=p.Y,Z=p.Z};store.UpdateWorld(lease,store.Read(),position);if(!core.UpdateOwner(fighter,1,2,position.Revision,p.X,p.Z,true))throw new Exception("actual owner pose");}
   foreach(var action in new[]{QuestAction.Accept,QuestAction.Talk,QuestAction.Submit})
   {
    var n=action==QuestAction.Accept?policy.Publisher:policy.Verifier;Move(n.Position);var s=store.Read();var request=new Request{SchemaVersion=1,QuestId=1201,Action=action,OperationId=Guid.NewGuid().ToString("N"),ExpectedRevision=s.Quest.Revision,MapId=1,Epoch=2,Generation=1,EntityId=n.EntityId,SpawnId=n.SpawnId,PrototypeId=n.PrototypeId,SourceRecordSha256=n.SourceRecordSha256,ConditionIndex=action==QuestAction.Talk?0:-1,DialogueGroupId=action==QuestAction.Talk?1201200u:0};var context=new TrustedWorldContext(1,2,1,s.Position.Point,n,s.Inventory);var proposal=QuestModel.Apply(policy,s.Quest,request,context);if(!proposal.Success)throw new Exception("source quest proposal:"+proposal.Failure);store.CommitQuest(s,proposal);
   }
   Check("real source1201 reward70 no grant",store.Read().TotalExperience==70&&store.Read().AvailableExperience==70);
   var source=map.Monsters.Values.First(x=>x.Respawn);Move(new(source.X,source.Y,source.Z));
   for(int i=0;i<4;i++){clock.Advance(750);var target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==source.EntityId);var hit=core.Attack(fighter,new(i+1,1,2,position.Revision,source.EntityId,target.Generation,target.Revision));if(hit.Code!="Committed")throw new Exception("real ordinary kill:"+hit.Code);}
   Check("real monster death ready for dead tick",core.Snapshot().Targets.Single(x=>x.Identity.EntityId==source.EntityId).Hp==0);
   var alive=store.Read();var cap=store.PrepareLevelUpgrade(lease,alive,new(position,1,true));Check("eligible live capability exists",cap is not null);
   var dead=store.DamageOrdinaryPlayer(lease,alive,1,1,100);Check("fatal damage preserves real70 and checkpoint",dead.TotalExperience==70&&dead.AvailableExperience==70&&dead.Maps[1].AfterCheckpoint==alive.Maps[1].AfterCheckpoint);
   Reject("damage immediately retires old level cap","level_capability_foreign_retired",()=>store.ConfirmLevelUpgrade(lease,dead,cap!,new(position,1,true)));
   Reject("stale caller alive cannot mint dead level cap","ordinary_player_dead_level_capability",()=>store.PrepareLevelUpgrade(lease,dead,new(position,1,true)));
   Check("dead cap rejection preserves full root",store.Read().AggregateSha256==dead.AggregateSha256);
   Check("same journal readable after player damage",journal.ReadCurrent().AfterCheckpoint==C.NewCombatPolicy.Hash(core.Snapshot()));
   clock.Advance(31000);var tick=core.Tick(2);var afterTick=store.Read();Check("dead player still permits actual monster respawn",tick.Code=="Committed"&&tick.Count==1&&afterTick.PlayerLife==dead.PlayerLife&&afterTick.StoreRevision==dead.StoreRevision+1);
   position=position with{MapEpoch=3,Revision=position.Revision+1};using var nextJournal=store.PrepareMapEntry(lease,afterTick,()=>new(first.CharacterId,1,position,store.Read().PlayerLife!.Hp>0),geometry);using var resumed=C.WorldCombatCore.RestoreCommitted(map,first.CharacterId,3,nextJournal,geometry,clock);
   var entry=store.Read();var revived=store.ReviveOrdinaryPlayer(lease,entry,1,2,entry.PlayerLife!.DeathNonce!,position);Check("revived life with unchanged quest balance",revived.PlayerLife==new S.OrdinaryPlayerLife(2,3,100,100,null)&&revived.AvailableExperience==70);
   var newCap=store.PrepareLevelUpgrade(lease,revived,new(position,1,true));var upgraded=store.ConfirmLevelUpgrade(lease,revived,newCap,new(position,1,true));Check("revived new capability spends real10 only",upgraded.DerivedLevel==2&&upgraded.SpentExperience==10&&upgraded.AvailableExperience==60&&upgraded.PlayerLife==revived.PlayerLife);
   Check("same resumed journal readable after revive and level",nextJournal.ReadCurrent().AfterCheckpoint==C.NewCombatPolicy.Hash(resumed.Snapshot()));
  }
  using(var reopened=S.FreshCombatQuestStore.OpenOrdinaryPlayerLife(save,policy,registry)){Check("cold reopen life and real reward spending",reopened.Read().PlayerLife==new S.OrdinaryPlayerLife(2,3,100,100,null)&&reopened.Read().TotalExperience==70&&reopened.Read().SpentExperience==10);reopened.VerifyHistoryBytes();}
  Console.WriteLine("ORDINARY_LIFE_CAPABILITY_CHECKS="+count);
 }
 sealed class Geometry:C.IServerHitGeometry{public bool Admits(C.HitSegment p)=>p.MapId==1&&double.IsFinite(p.OwnerX)&&double.IsFinite(p.OwnerZ)&&Math.Pow(p.OwnerX-p.TargetX,2)+Math.Pow(p.OwnerZ-p.TargetZ,2)<=2.25;}
 sealed class Clock:TimeProvider{long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long ms)=>now+=ms;}
}
