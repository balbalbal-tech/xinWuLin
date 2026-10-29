using XinWuLin.GuideSixQuest;
using System.Text.Json;
internal static class Program
{
 static int count;
 static void Check(string name,bool ok){if(!ok)throw new Exception(name);count++;}
 static void Reject(string name,Action action){try{action();}catch(InvalidOperationException){count++;return;}throw new Exception("accepted:"+name);}
 static void Main()
 {
  var initial=new GuideRootObservation(new("fixture-only",1,1,1,1,1,2,0,0,0,true),10,new string('a',64),1,2,3);
  // Full Contracts slice also contains the old opaque caps; exercise its mutable flags
  // rather than disabling CS0649 or editing product declarations for this small build.
  var contact=new ContactEvidence(Guid.NewGuid(),ActionKind.Accept,1204,initial.World,new(1,1,1,1,"fixture"),10,0);
  var death=new DeathEvidence(Guid.NewGuid(),new("fixture","fixture-only",1,1,1,new(2,2,2,1,"fixture")),initial.World,0,10);
  Check("contracts cap flags initially false",!contact.Used&&!death.Used);contact.Used=true;death.Used=true;
  Check("contracts cap flags mutable",contact.Used&&death.Used);
  var target=new GuideSourceTarget(2,1,1,new string('b',64),1,2,3);
  var authority=new FakeAuthority(initial);var clock=new Clock();var scope=new GuideVisitProofScope(authority,clock);
  var cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);
  Check("Prepare no fake writes",authority.Writes==0);
  Check("opaque exact observation",scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target)==initial);
  Reject("replay",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));
  var other=new GuideVisitProofScope(authority,clock);var foreign=other.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);
  cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);
  Reject("foreign",()=>scope.Consume(foreign,1206,"fixture-accepted-instance",new string('c',64),target));
  Reject("foreign consumed local pending",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));
  foreach(var mutate in new Func<GuideRootObservation,GuideRootObservation>[] {
   o=>o with{StoreRevision=11},o=>o with{AggregateSha256=new string('d',64)},o=>o with{X=1.01},o=>o with{Y=2.01},
   o=>o with{World=o.World with{Connection=2}},o=>o with{World=o.World with{Epoch=2}},o=>o with{World=o.World with{PoseRevision=2}},o=>o with{World=o.World with{Alive=false}},
   o=>o with{World=o.World with{CharacterId="foreign"}},o=>o with{World=o.World with{MapId=2}},o=>o with{X=double.NaN}})
  {
   authority.Current=initial;var c=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);authority.Current=mutate(initial);
   Reject("changed exact root context",()=>scope.Consume(c,1206,"fixture-accepted-instance",new string('c',64),target));
  }
  authority.Current=initial;cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);clock.Milliseconds=10000;
  Reject("TTL exact boundary",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));
  clock.Milliseconds=10001;cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);clock.Milliseconds=9999;
  Reject("clock backward",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));clock.Milliseconds=10002;
  cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);
  Reject("wrong accepted instance",()=>scope.Consume(cap,1206,"different",new string('c',64),target));
  cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);
  Reject("wrong quest source",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('e',64),target));
  cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);scope.Cancel();
  Reject("cancel retires",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));
  authority.Current=initial with{Y=3.5};cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);
  Check("3D inclusive boundary",scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target)==authority.Current);
  authority.Current=initial with{Y=3.50001};Reject("3D excess",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));authority.Current=initial;
  authority.DenyDirectPrevious=true;Reject("earlier root insufficient",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));authority.DenyDirectPrevious=false;
  cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);authority.OnActive=()=>clock.Milliseconds+=10000;Reject("TTL crosses in authority",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));authority.OnActive=null;
  authority.DenyActive=true;Reject("authority rejects fake active",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));authority.DenyActive=false;
  authority.OnRequire=()=>authority.Current=initial with{StoreRevision=11};Reject("authority mutation after read",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));authority.OnRequire=null;authority.Current=initial;
  authority.OnRead=()=>scope.Retire();Reject("reentrant retire rejected",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));authority.OnRead=null;
  authority.OnRead=()=>scope.Cancel();Reject("reentrant cancel rejected",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));authority.OnRead=null;
  cap=scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target);scope.Retire();Reject("retired prepare",()=>scope.Prepare(1206,"fixture-accepted-instance",new string('c',64),target));Reject("retired consume",()=>scope.Consume(cap,1206,"fixture-accepted-instance",new string('c',64),target));
  Check("all fake observations read only",authority.Writes==0);
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PURE_PROOF_HELPER_ONLY_NOT_SOURCE_BINDING_OR_STORE",count}));
 }
 sealed class Clock:IMonotonicClock{public long Milliseconds{get;set;}}
 // Deliberately fake: tests cannot prove actual lease, Store history, or XP durability.
 sealed class FakeAuthority(GuideRootObservation current):IGuideRootProofAuthority
 {
  public GuideRootObservation Current=current;public Action? OnRead;public bool DenyDirectPrevious;public bool DenyActive;public Action? OnRequire;public Action? OnActive;public int Writes=>0;
  public GuideRootObservation ReadCurrent(){OnRead?.Invoke();return Current;}
  public void RequireActiveInstance(GuideRootObservation root,uint quest,string instance,string source,GuideSourceTarget target){if(DenyActive||root!=Current||quest!=1206||instance!="fixture-accepted-instance"||source!=new string('c',64))throw new InvalidOperationException("fake_active_instance");OnActive?.Invoke();}
  public void RequireDirectPreviousRoot(GuideRootObservation expected){if(DenyDirectPrevious||expected!=Current)throw new InvalidOperationException("fake_direct_previous");OnRequire?.Invoke();}
 }
}
