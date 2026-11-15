using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Program
{
 static int checks;static void Check(bool v,string name){if(!v)throw new Exception(name);checks++;}
 static PracticeTargetRef Ref(int generation,int local=1)=>new(uint.MaxValue,int.MaxValue,new('a',64),generation,new('b',64),local);
 static ActiveSkillTarget Target(PracticeTargetRef r)=>new(r.LocalId,r.RoundGeneration,long.MaxValue,10025,50,50,"alive",new(64+(r.LocalId-1)%5,0,75+(r.LocalId-1)/5),0,0,0){PracticeTarget=r};
 static ActiveSkillEvent Event(int seq,int index,string kind="FetterExpired")
 {
  int root=seq%2==0?35:36;string cast=$"{root}-{uint.MaxValue}-{int.MaxValue}-{seq}";
  return new(index,cast,kind,root,root,root==35?2:1,root==35?11069:11070,uint.MaxValue,int.MaxValue,1,seq+1,long.MaxValue,"alive",long.MaxValue,0,50,50,1,1,96,2,long.MaxValue,OrdinaryCombatContract.Policy)
   {PracticeTarget=Ref(seq+1),PlayerRevision=long.MaxValue,StageSlot=1,ImpactId=cast+":1"};
 }
 static ActiveSkillState State(ActiveSkillEvent[] events,ActiveSkillTarget[] targets)=>new(){
  RequestId=new('a',128),Enabled=true,Saved=true,CharacterId=uint.MaxValue,Generation=int.MaxValue,Revision=long.MaxValue,PlayerRevision=long.MaxValue,PositionRevision=long.MaxValue,
  SkillId=35,SkillLevel=2,LearnedSkills=[new(35,2,2),new(36,1,1)],CompatibilityPolicy=OrdinaryCombatContract.Policy,MovementSession=new('a',32),
  Hp=int.MaxValue,MaxHp=int.MaxValue,Gas=1,MaxGas=10,CasterPosition=new(64,0,75),NextCastSequence=33,ServerTimeMs=long.MaxValue,CooldownUntilMs=long.MaxValue,
  Target=new(900001,1,long.MaxValue,10001,0,100,"dead",new(),0,0,0),PracticeTargets=targets,Events=events,LastEventId=events.Max(e=>e.EventId),Provenance=new('a',2048)};
 static void Main()
 {
  // 32 persisted cast histories, conservatively 16 events each. Real snapshot keeps only bounded final history.
  var owner=new StoredActiveSkillOwner{Whole=new()};int id=0;
  for(int c=1;c<=32;c++){var ev=Enumerable.Range(0,16).Select(_=>Event(c,++id)).ToList();owner.Whole.Casts.Add(new(){CastId=ev[0].CastId,Intent=new(){PracticeTarget=ev[0].PracticeTarget},Events=ev});owner.Events.AddRange(ev);}
  var projected=SnapshotSlice.WholeSnapshotEvents(owner);
  Check(projected.Length<=16&&WireJson.Encode(projected).Length<=24*1024,"actual snapshot byte/count limiter");
  // Deliberately overestimate catalogue: current ten PLUS 16 different historical refs, even if byte trim emits fewer.
  var catalogue=Enumerable.Range(1,10).Select(x=>Target(Ref(100,x))).Concat(Enumerable.Range(18,16).Select(x=>Target(Ref(x)))).ToArray();
  var state=State(projected,catalogue);
  state=state with{Target=state.Target! with{Generation=32},
   DummyRenewals=Enumerable.Range(1,31).Select(i=>new OrdinaryDummyRenewalView(i+1,i,long.MaxValue-100+i,long.MaxValue-100+i,long.MaxValue-100+i,long.MaxValue-100+i)).ToArray(),
   GasRecoveries=Enumerable.Range(1,3).Select(i=>new OrdinaryGasRecoveryView(i*10,long.MaxValue-10+i,long.MaxValue-10+i,long.MaxValue-10+i,long.MaxValue-10+i,0,10)).ToArray(),
   RabbitTargets=Enumerable.Range(1,10).Select(i=>new ActiveSkillTarget(i,1,long.MaxValue,10025,0,50,"dead",new(64+(i-1)%5,0,75+(i-1)/5),0,0,0){RabbitTarget=new(ActiveSkillEnvelope.RabbitPolicy,"owned-novice-rabbit",uint.MaxValue,int.MaxValue,long.MaxValue-200,i,1,100,10025)}).ToArray()};
  var bytes=WireJson.Encode(state);
  Check(ActiveSkillEnvelope.StateShape(System.Text.Json.JsonSerializer.SerializeToElement(state,WireJson.Options))&&ActiveSkillEnvelope.Valid(state),"full real envelope accepts 26-ref catalogue and bounded history");
  var replay=new ActiveSkillReply{RequestId=new('\u2028',128),Code="active_save_pending",RequestOpcode=ActiveSkillOp.Cast,Accepted=true,Saved=true,WasReplay=true,State=state with{RequestId=""},Events=owner.Whole.Casts[0].Events};
  int replyBytes=WireJson.Encode(replay).Length;
  Console.WriteLine($"snapshot={bytes.Length}; replyDoubleEvents={replyBytes}; projectedEvents={projected.Length}; catalogue={catalogue.Length}; frameCap={FrameCodec.MaxPayload}");
  Check(bytes.Length<=FrameCodec.MaxPayload&&replyBytes<=FrameCodec.MaxPayload,"real frame payload includes both event arrays");
  Check(ActiveSkillEnvelope.TryRead(new Packet(ActiveSkillOp.Reply,WireJson.Encode(replay)),out _,out _),"real reply envelope decodes replay plus snapshot");
  // Stress the production required-prefix branch, which bypasses 24KiB trimming.
  // Sixteen longest-field cue events exceed the actual pending prefix count;
  // this is byte stress only, not a fabricated valid pending cast sequence.
  owner.PendingCastId=owner.Whole.Casts[^1].CastId;
  var pendingProjection=SnapshotSlice.WholeSnapshotEvents(owner);
  var pendingBytes=WireJson.Encode(replay with{State=state with{RequestId="",Events=pendingProjection,PendingCastId=owner.PendingCastId,PendingImpactAtMs=long.MaxValue}}).Length;
  Console.WriteLine($"pendingRequiredStressReply={pendingBytes}");
  Check(pendingProjection.Count(e=>e.CastId==owner.PendingCastId)==16&&pendingBytes<=FrameCodec.MaxPayload,"required prefix retained with longest fixed cue fields inside frame");
  var old=Ref(18);var replacement=Ref(19);
  Check(!ActiveSkillEnvelope.SameTarget(Event(1,1),Target(replacement)),"same local id never aliases next life");
  Check(ActiveSkillEnvelope.TargetFor(state,null,old)?.PracticeTarget==old,"historical complete ref resolves own life");
  Check(!ActiveSkillEnvelope.Valid(state with{PracticeTargets=[..catalogue,Target(old)]}),"duplicate or excessive catalogue rejected");
  Console.WriteLine($"{checks} DTO/wire checks; artificial maximal value payload, not Host/Store or full gameplay execution");
 }
}
