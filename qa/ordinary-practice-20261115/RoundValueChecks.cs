using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.OrdinaryPractice;
static class Program
{
 static readonly JsonSerializerOptions Json=new(){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
 static int checks;static void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
 static void Main()
 {
  string hash=new('a',64),session=new('b',64),movement=new('c',32);
  var worst=new StoredPracticeRound{Generation=129,RequestId=new('d',64),RequestSha256=hash,SessionToken=session,MovementSession=movement,
   PositionXQ16=long.MaxValue,PositionYQ16=long.MaxValue,ExpectedPlayerRevision=1000000000,ExpectedActorRevision=1000000000,StartedUnixMs=253402300799999,CompletedUnixMs=253402300799999};
  for(int i=0;i<50;i++)worst.Hits.Add(new(new('d',64),hash,session,movement,long.MaxValue,long.MaxValue,129,10,1000000000,1000000000,253402300799999,50,40,2000000000,2000000000));
  object deep=worst;for(int i=0;i<58;i++)deep=new Dictionary<string,object>{{"p",deep}};
  int deepBytes=JsonSerializer.SerializeToUtf8Bytes(deep,Json).Length;
  int maxDepth=64;int maxName=typeof(StoredPracticeHit).GetProperties().Concat(typeof(StoredPracticeRound).GetProperties()).Max(p=>p.Name.Length);
  long line=2*maxDepth+maxName+2+2+66+2;
  long propertyBound=50*(typeof(StoredPracticeHit).GetProperties().Length*line+2*(2*maxDepth+3))+
    typeof(StoredPracticeRound).GetProperties().Length*line+4*maxDepth*(2*maxDepth+maxName+4);
  Console.WriteLine($"deepRoundBytes={deepBytes}; knownFieldDepthUpperBound={propertyBound}; reserve={OrdinaryPracticeContract.RoundReserveBytes}");
  Check(propertyBound<=OrdinaryPracticeContract.RoundReserveBytes,"ASCII64 metadata/primitive field bound at JSON depth64");
  Check(deepBytes<OrdinaryPracticeContract.RoundReserveBytes,"whole future round at deep serializable envelope fits reserve");
  object sixteen=Enumerable.Repeat(worst,16).ToArray();for(int i=0;i<6;i++)sixteen=new Dictionary<string,object>{{"p",sixteen}};
  int phaseBytes=JsonSerializer.SerializeToUtf8Bytes(sixteen,Json).Length;
  Console.WriteLine($"sixteenRoundBytes={phaseBytes}; eightCopies={8L*phaseBytes}; twoActiveCopies={2L*phaseBytes}");
  // Multipliers are diagnostics only; real owner-copy counts and remaining root state require integration proof.

  Check(phaseBytes<1024*1024,"sixteen-round encoded ledger alone under 1MiB, not full root proof");
  List<StoredPracticeRound> rounds=[];long rev=10,now=1000;
  for(int g=2;g<=3;g++)
  {
   var round=new StoredPracticeRound{Generation=g,RequestId=$"round-{g}",ExpectedPlayerRevision=rev,ExpectedActorRevision=rev,StartedUnixMs=now};rev++;
   for(int id=1;id<=10;id++)for(int hit=0;hit<5;hit++)
   {now+=700;round.Hits.Add(new($"hit-{g}-{id}-{hit}",hash,session,movement,0,0,g,id,rev,rev,now,50-hit*10,40-hit*10,0,hit==4?100:0));rev++;}
   round.CompletedUnixMs=now;rounds.Add(round);now+=5000;
  }
  Check(OrdinaryPracticeRoundRules.Replay(rounds,10,10,1000,rev,rev).All(x=>x==0),"two finite rounds have distinct life generations");
  var copy=JsonSerializer.Deserialize<List<StoredPracticeRound>>(JsonSerializer.Serialize(rounds,Json),Json)!;
  copy[1].StartedUnixMs=copy[0].CompletedUnixMs+4999;
  Reject(copy,rev,"server next round deadline");
  copy=JsonSerializer.Deserialize<List<StoredPracticeRound>>(JsonSerializer.Serialize(rounds,Json),Json)!;
  copy[1].Hits[0]=copy[1].Hits[0] with{Generation=2};Reject(copy,rev,"old life hit cannot address new round");
  copy=JsonSerializer.Deserialize<List<StoredPracticeRound>>(JsonSerializer.Serialize(rounds,Json),Json)!;
  copy[1].Hits[0]=copy[1].Hits[0] with{RequestId=copy[0].Hits[0].RequestId};Reject(copy,rev,"replayed hit identity");
  copy=JsonSerializer.Deserialize<List<StoredPracticeRound>>(JsonSerializer.Serialize(rounds,Json),Json)!;
  copy[0].Hits[4]=copy[0].Hits[4] with{HpAfter=10};Reject(copy,rev,"death cannot be rewritten");
  Console.WriteLine($"{checks} round/budget checks; deepRoundBytes={deepBytes}; sixteenRoundBytes={phaseBytes}; no root/Host/Store executed");
 }
 static void Reject(List<StoredPracticeRound> rounds,long rev,string label)
 {try{OrdinaryPracticeRoundRules.Replay(rounds,10,10,1000,rev,rev);}catch(InvalidDataException){checks++;return;}throw new Exception(label);}
}
