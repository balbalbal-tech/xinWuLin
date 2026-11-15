using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Program
{
 static int checks;static void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
 static NoviceHuntingState State(bool claimed=false)=>new(){CharacterId=1,CharacterGeneration=1,Revision=100,PositionRevision=100,
  MovementSession=new('a',32),Session=new('b',64),SessionExpiresUnixMs=2000,ServerUnixMs=1000,
  PolicyId=NoviceHuntingEnvelope.Policy,SourceCatalogSha256=NoviceHuntingEnvelope.Catalog,Adopted=true,QuestCompleted=true,
  AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,
  Practice=new(2,"new-ordinary-skill-practice-round-v2",2,10,1500,true,""){BeginRequestSha256=new('c',64),CanBeginSkills=true,
   Grant=new(1,"new-one-time-advanced-practice-grant-v1",1000,claimed,!claimed,claimed?"practice_grant_claimed":"")},
  Targets=Enumerable.Range(1,10).Select(i=>new NoviceHuntingTarget(i,2,"练功兔（NEW）",100,10025,NoviceHuntingEnvelope.Anchors[i-1],0,50,false,false)
   {PracticeTarget=new(1,1,new('d',64),2,new('c',64),i)}).ToArray()};
 static bool Decode(NoviceHuntingState s)=>NoviceHuntingEnvelope.TryReply(new Packet(NoviceHuntingOp.Reply,
  WireJson.Encode(new NoviceHuntingReply{RequestId="grant-check",RequestOpcode=OrdinaryPracticeOp.ClaimGrant,Enabled=true,Accepted=true,Saved=true,State=s})),out _);
 static void Main()
 {
  var before=State();var after=State(true) with{Revision=101,PositionRevision=101};
  Check(Decode(before),"actual unclaimed grant wire accepted");Check(Decode(after),"actual claimed grant wire accepted");
  Check(NoviceHuntingEnvelope.Follows(after,before,1,1),"claim one revision follows");
  Check(!NoviceHuntingEnvelope.Follows(before with{Revision=102,PositionRevision=102},after,1,1),"claimed cannot revert at newer revision");
  Check(!NoviceHuntingEnvelope.Follows(State(false) with{Revision=101,PositionRevision=101},after,1,1),"same revision cannot undo claim");
  Check(!Decode(before with{Practice=before.Practice! with{Grant=before.Practice.Grant! with{Amount=999}}}),"wrong amount rejected");
  Check(!Decode(after with{Practice=after.Practice! with{Grant=after.Practice.Grant! with{CanClaim=true,Code=""}}}),"claimed cannot advertise claim");
  Check(Decode(before with{Practice=before.Practice! with{Grant=null}}),"optional missing grant retained");
  Check(NoviceHuntingEnvelope.Follows(before with{Practice=before.Practice! with{Grant=before.Practice.Grant! with{CanClaim=false,Code="busy"}}},before,1,1),"same authority transient eligibility can change");
  Check(WireJson.Encode(new NoviceHuntingReply{RequestId="grant-check",RequestOpcode=OrdinaryPracticeOp.ClaimGrant,Enabled=true,Accepted=true,Saved=true,State=after}).Length<65531,"real reply bounded");
  Console.WriteLine($"PASS {checks} actual NH/Grant DTO-envelope cases; no service, Store, engine or full-root execution");
 }
}
