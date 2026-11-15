using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Program
{
 static int count;static void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;}
 static void Main()
 {
  var original=new NoviceHuntingState{CharacterId=1,CharacterGeneration=1,Revision=100,PositionRevision=100,MovementSession=new('a',32),Session=new('b',64),
   SessionExpiresUnixMs=61000,PolicyId=NoviceHuntingEnvelope.Policy,SourceCatalogSha256=NoviceHuntingEnvelope.Catalog,Adopted=true,QuestCompleted=true,
   Admission279Revision=10,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,ServerUnixMs=1000,NextAttackUnixMs=1700,
   Practice=new(1,"new-ordinary-basic-practice-rounds-v1",1,0,0,true,""),
   Targets=Enumerable.Range(1,10).Select(id=>new NoviceHuntingTarget(id,1,"小白兔",100,10025,NoviceHuntingEnvelope.Anchors[id-1],0,50,false,true)).ToArray()};
  var next=original with{Revision=101,PositionRevision=101,NextAttackUnixMs=0,Practice=original.Practice! with{Generation=2,CanBegin=false,Code="ordinary_practice_round_wait"},
   Targets=original.Targets.Select(t=>t with{Generation=2,Name="练功兔（NEW）",Hp=50,PickedUp=false}).ToArray()};
  Check(NoviceHuntingEnvelope.StateValid(original)&&NoviceHuntingEnvelope.Follows(next,original,1,1),"explicit new life follows completed original generation without carrying old HP/pickup");
  var reply=new NoviceHuntingReply{RequestId="begin-1",RequestOpcode=OrdinaryPracticeOp.Begin,Enabled=true,Accepted=true,Saved=true,State=next};
  Check(NoviceHuntingEnvelope.TryReply(new(NoviceHuntingOp.Reply,WireJson.Encode(reply)),out _),"real wire encoding accepts matched2165 reply and practice metadata");
  Check(!NoviceHuntingEnvelope.Follows(original with{Revision=102,PositionRevision=102},next,1,1),"late original generation cannot replace practice");
  Check(!NoviceHuntingEnvelope.Follows(next with{Revision=102,PositionRevision=102,Practice=next.Practice! with{Generation=4},Targets=next.Targets.Select(t=>t with{Generation=4}).ToArray()},next,1,1),"cannot skip a life generation");
  Check(!NoviceHuntingEnvelope.Follows(next,original with{Targets=original.Targets.Select(t=>t.TargetId==1?t with{Hp=10,PickedUp=false}:t).ToArray()},1,1),"begin cannot erase still-living original target");
  var finished=next with{Revision=151,PositionRevision=151,Targets=next.Targets.Select(t=>t with{Hp=0}).ToArray(),Practice=next.Practice! with{CompletedLives=10,NextRoundUnixMs=6000}};
  Check(NoviceHuntingEnvelope.Follows(finished with{ServerUnixMs=7000,SessionExpiresUnixMs=67000,Practice=finished.Practice! with{CanBegin=true,Code=""}},finished,1,1),"same revision read-only cooldown eligibility refresh is accepted");
  Check(!NoviceHuntingEnvelope.StateValid(next with{Practice=next.Practice! with{Version=2}}),"unknown future practice version refused");
  Check(!NoviceHuntingEnvelope.StateValid(next with{Targets=next.Targets.Select(t=>t.TargetId==1?t with{LootAvailable=true}:t).ToArray()}),"practice cannot manufacture old tail loot");
  Console.WriteLine($"{count} actual novice-envelope checks; no Host/Store/Client application or engine executed");
 }
}
