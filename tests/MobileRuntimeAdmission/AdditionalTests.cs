using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using static Assertions;

internal static class AdditionalTests
{
 internal static void SamplerMutation()
 {
  for(int cursor=0;cursor<6;cursor++)for(int removed=0;removed<3;removed++)
  {
   StableSourceSubject Subject(uint id)=>new(id,1,()=>new(0x200,0,0,0,0,new(1,2,0,0,255)));
   var subjects=new[]{Subject(10),Subject(20),Subject(30)};
   var sampler=new StableCurrentRegionSampler(0,0,0,19,cursor,subjects,[new(1,10,1,false)]);
   Check(!sampler.TryAddSubject(Subject(10)),"duplicate numeric subject rejected");
   Check(!sampler.TryRemoveSubject(Subject(subjects[removed].SourceNpcId)),"remove requires exact subject reference");
   Check(sampler.TryRemoveSubject(subjects[removed]),"exact subject removed");
   var remaining=subjects.Where((_,i)=>i!=removed).ToArray();
   int expectedOrdinal=cursor/2;if(removed<expectedOrdinal)expectedOrdinal--;if(expectedOrdinal>=remaining.Length)expectedOrdinal=0;
   Check(sampler.SharedCursor==expectedOrdinal*2+(cursor&1)&&sampler.LinkedReceiverCount==1,"remove preserves successor parity and receivers");
   int before=sampler.SharedCursor;Check(sampler.TryAddSubject(Subject(40))&&sampler.SharedCursor==before&&sampler.LinkedReceiverCount==1,"append no cursor reset");
   var clock=new FrameClock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
   var order=new List<uint>();bool reentryRejected=false;
   sampler.Visit(AcceptedCoreFrame.From(core.Breathe(),0),_=>{},(subject,_)=>{order.Add(subject.SourceNpcId);try{sampler.TryRemoveSubject(subject);}catch(InvalidOperationException){reentryRejected=true;}});
   Check(order.SequenceEqual(remaining.Select(x=>x.SourceNpcId).Append(40u))&&reentryRejected,"serialized visit actual membership and reentry guard");
   foreach(var subject in remaining)Check(sampler.TryRemoveSubject(subject),"postvisit removal succeeds");
  }
  Group("dynamic sampler exact reference removal append cursor parity and reentry boundaries");
 }
 internal static void RuntimeBoundaries()
 {
  using var owner=new NewMobileRuntimeRegistry();using var foreign=new NewMobileRuntimeRegistry();
  var input=new NewMobileAdmissionInput("bounded-test-account","bounded-test-character",1,"bounded-test-peer",1,70,100,1450L*65536,2805L*65536);
  var handle=owner.Prepare(input);Check(!owner.IsLive(handle),"prepare not live before publish");
  var i=owner.Inspect(handle);Check(i.Hp==70&&i.MaxHp==100,"typed writer preserves belowmax HP");
  Check(((Recovered_NpcFreshConstruction)i.RootLifetime).ReadKnownDword(0x4b8)==10,"actual source fresh ABE10 retained");
  Throws(()=>owner.Capture(handle),"unpublished capture refused");Throws(()=>foreign.Publish(handle),"foreign registry handle refused");owner.Publish(handle);
  Throws(()=>owner.Publish(handle),"duplicate publication refused");Throws(()=>owner.Prepare(input),"occupied slot prepare refused");
  var clock=new FrameClock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
  AcceptedCoreFrame? last=null;
  for(int n=1;n<=182;n++)
  {
   if(n>1)clock.Elapsed+=56;var breathe=core.Breathe();Check(breathe.Advanced,"direct runtime only uses actual Breathe");
   last=AcceptedCoreFrame.From(breathe,clock.Elapsed);var result=owner.ContinueIdle(handle,last);
   Check(result.BoundaryPc==0x5aaec4,"bounded real admission full source return");
   Check(owner.Inspect(handle).Hp==(n<182?70:71),"actual idle regenerates belowmax HP at182 only");
  }
  long revision=owner.Capture(handle).RootRevision;Throws(()=>owner.ContinueIdle(handle,last!),"same accepted frame replay rejected");
  Check(owner.Capture(handle).RootRevision==revision,"replayed frame no mutation");
  owner.Retire(handle);Check(!owner.IsLive(handle),"retired bounded runtime nonlive");
  var next=owner.Prepare(input with{SelectionEpoch=2});owner.Publish(next);
  Throws(()=>owner.Retire(handle),"stale retirement cannot remove replacement");Check(owner.IsLive(next),"replacement survives stale retire");
  var root=(Recovered_NpcFreshConstruction)owner.Inspect(next).RootLifetime;owner.Dispose();
  Throws(()=>root.ReadKnownDword(0x1c8),"registry disposal disposes source root");
  Group("typed fresh admission belowmax HP source defaults and exact registry lifetime boundaries");
 }
 internal static async Task HostFailureBoundaries(BusinessServerOptions options,string output)
 {
  foreach(bool expiry in new[]{true,false})
  {
   var clock=new TestClock();await using var host=new BusinessServer(options with{SaveDirectory=Path.Combine(output,expiry?"expiry-save":"tailfailure-save")},clock);
   await host.StartAsync();using var wire=new Wire();await wire.Connect(host);Check((await wire.Authenticate()).Success,"failure boundary real auth");
   var made=await wire.Create(expiry?"过期新客":"尾部新客");Check(made.Accepted&&made.Saved,"failure boundary actual create");
   Check((await wire.Select(made.CharacterId)).Success,"failure boundary actual select");await wire.Ready();
   var h=host.MobileAdmissionDiagnostics.Handle!;var r=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;var i=r.Inspect(h);var root=(Recovered_NpcFreshConstruction)i.RootLifetime;
   if(expiry)
   {
    clock.Advance(2*60*60*1000+1);host.PollMobileBootstrapOnce();
    Check(!r.IsLive(h)&&host.MobileAdmissionDiagnostics.Heartbeats==0,"expired auth retired before sample callback");
    Check(host.MobileAdmissionDiagnostics.SampleReads==0,"expired subject not sampled");
    await wire.Until(()=>!wire.Connection.Connected);Throws(()=>root.ReadKnownDword(0x1c8),"expiry disposes actual root");
   }
   else
   {
    // Explicit fault injection in the actual owned player, never a fake Known.Of admission.
    i.PlayerLifetime.GetType().GetField("legacyFlags8721C",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(i.PlayerLifetime,2u);
    Throws(()=>host.PollMobileBootstrapOnce(),"actual host unsupported tail throws");
    Check(!r.IsLive(h)&&host.MobileAdmissionDiagnostics.Handle is null,"failed tail invalidates lifetime before cleanup");
    var result=host.MobileLastHeartbeatResult!;
    Check(result.Disposition==FiniteHeartbeatDisposition.UnsupportedOuterTail,"actual player flag mismatch rejected at outer tail");
    Check(result.Snapshot.Root.Idle18C4.Value==1,"earlier source callback retained across late failure");
    Check(result.Snapshot.Root.Attributes[0xc1]==0,"preflight avoids speculative tail c1 mutation");
    Throws(()=>root.ReadKnownDword(0x1c8),"failed tail source root disposed");
    await wire.Until(()=>!wire.Connection.Connected);
   }
   await host.DisposeAsync();Check(!r.IsLive(h),"failure cleanup dispose completes without stale double retire");
  }
  Group("real host token expiry and partial tail failure cleanup");
 }
 static void Throws(Action action,string name){bool threw=false;try{action();}catch(InvalidOperationException){threw=true;}Check(threw,name);}
 sealed class FrameClock:IFrameClock{internal long Elapsed;public long ElapsedMilliseconds=>Elapsed;public long WallClockSeconds=>Elapsed/1000;}
}
