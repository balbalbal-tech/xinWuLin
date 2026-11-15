using Jianxia2.Shared;
using Jianxia2.Client.Business;

// Compile with the actual resolver/model/envelope source closure, not substitute validators.
internal static class Task279NavigationChecks
{
 public static int Run()
 {
  var task=new StarterStoryTaskState(279,"test","from","delivery",true,false,false,false,false,"","",[],[]);
  var story=new StarterStoryState(1,1,10,1,0,0,1,0,100,0,0,[task],[],0,"","")
   {NoviceHunting=new(NoviceHuntingEnvelope.Policy,NoviceHuntingEnvelope.Catalog,true,true)};
  var m=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,PositionRevision=10,Session=new('a',32),Saved=true,GsMap=100,ClientMap=10025,
   PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,Position=new(64,0,75)};
  var w=new AdventureWorldState{CharacterId=1,CharacterGeneration=1,Saved=true,GsMap=100,ClientMap=10025,PolicyId=m.PolicyId,PolicyVersion=1,NavigationSha256=m.NavigationSha256,
   Self=new(){CharacterId=1,CharacterGeneration=1,Revision=10,Hp=100},Movement=m};
  var targets=Enumerable.Range(1,10).Select(i=>new NoviceHuntingTarget(i,1,"小白兔",100,10025,NoviceHuntingEnvelope.Anchors[i-1],50,50,false,false)).ToArray();
  var h=new NoviceHuntingState{CharacterId=1,CharacterGeneration=1,Revision=10,PositionRevision=10,MovementSession=m.Session,PolicyId=NoviceHuntingEnvelope.Policy,
   SourceCatalogSha256=NoviceHuntingEnvelope.Catalog,Adopted=true,QuestAccepted=true,ServerUnixMs=1,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,Targets=targets};
  int count=0;void Check(bool value){if(!value)throw new Exception("task279 resolver check "+(count+1));count++;}
  Check(NoviceHuntingEnvelope.StateValid(h));
  Check(Task279NoviceNavigation.Resolve(story,279,w,m,h).Destination?.TargetId==1);
  var tail=h with{Targets=targets.Select(t=>t.TargetId==10?t with{Hp=0,LootAvailable=true}:t).ToArray()};
  Check(Task279NoviceNavigation.Resolve(story,279,w,m,tail).Destination?.TargetId==10);
  Check(!Task279NoviceNavigation.Resolve(story,279,w,m,h with{MovementSession=new('b',32)}).CanNavigate);
  Check(!Task279NoviceNavigation.Resolve(story,279,w with{Self=w.Self with{Revision=9}},m,h).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,w,m with{Moving=true},h).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,w,m with{Saved=false},h).CanNavigate);
  Check(!Task279NoviceNavigation.Resolve(story,279,w,m,h with{CharacterId=2}).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,w with{GsMap=204,ClientMap=10433},m,h).CanNavigate);
  Check(!Task279NoviceNavigation.Resolve(story with{Tasks=[task with{ObjectiveMet=true}]},279,w,m,h).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story with{Tasks=[task with{Completed=true}]},279,w,m,h).CanNavigate);
  Check(!Task279NoviceNavigation.Resolve(story,279,w,m,h with{Targets=targets.Select(t=>t with{Hp=0,PickedUp=true}).ToArray()}).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,w,m,h with{Targets=[]}).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,w,m,h with{Targets=targets.Select(t=>t with{Generation=2}).ToArray()}).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,null,m,h).CanNavigate &&
   !Task279NoviceNavigation.Resolve(story,279,w,m,null).CanNavigate);
  Check(TaskJournalModel.ContactKey(task)=="delivery");
  return count;
 }
}
