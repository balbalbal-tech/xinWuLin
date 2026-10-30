using Jianxia2.BusinessHost.ConfiguredWorld;
using A=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryProximityAcquisition;
static class Program
{
 static int checks;static void C(string n,bool v){if(!v)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static void Bad(string n,Action action){try{action();throw new Exception("expected reject:"+n);}catch(InvalidOperationException){C(n,true);}}
 static readonly A.Scope S=new(1,3,1,"actual-owner-fixture",1);
 static readonly A.Candidate T=new(100013634,1,1,3,1183,4058,true,true,0,0,0,0);
 static A.Candidate? Pick(A a,long now,A.Candidate[]? rows=null,double x=5,double z=0,bool existing=false,bool los=true,A.Scope? scope=null)=>a.Select(scope??S,now,existing,x,z,()=>rows??[T],(_,_,_,_)=>los);
 static void Main()
 {
  C("NEW profile explicit immutable pilot",NewConfiguredOrdinaryProximityPolicy.Profile.StartsWith("NEW-")&&NewConfiguredOrdinaryProximityPolicy.Pilot is not null);
  C("one eligible source prototype within six metres",Pick(new(),0)==T);
  C("six metre boundary included",Pick(new(),0,x:6)==T);
  C("outside six metres excluded",Pick(new(),0,x:6.00001) is null);
  C("native LOS required",Pick(new(),0,los:false) is null);
  C("source home bound independent from live pose",Pick(new(),0,[T with{HomeX=20}]) is null);
  C("dead source target excluded",Pick(new(),0,[T with{Alive=false}]) is null);
  C("noneligible mobile flags excluded",Pick(new(),0,[T with{SourceEligible=false}]) is null);
  C("other prototype including rabbit excluded",Pick(new(),0,[T with{Prototype=1180}]) is null);
  C("wrong model excluded",Pick(new(),0,[T with{Model=4099}]) is null);
  C("wrong source map excluded",Pick(new(),0,[T with{Map=1}]) is null);
  C("wrong owner map excluded",Pick(new(),0,scope:S with{Map=1}) is null);
  C("wrong target life excluded",Pick(new(),0,[T with{Life=2}]) is null);
  C("zero generation excluded",Pick(new(),0,[T with{Generation=0}]) is null);
  C("nonfinite actor excluded",Pick(new(),0,[T with{X=double.NaN}]) is null);
  C("nonfinite player excluded",Pick(new(),0,x:double.PositiveInfinity) is null);
  var gate=new A();int reads=0;C("any existing manual retaliator prevents even candidate scan",gate.Select(S,0,true,5,0,()=>{reads++;return [T];},(_,_,_,_)=>true) is null&&reads==0);
  C("existing table is not consumed or replaced by gate",Pick(gate,1,existing:true) is null);
  C("empty table can acquire without altering manual cooldown",Pick(gate,2)==T);
  C("scan not repeated before500ms",Pick(gate,501) is null);
  C("scan admitted at500ms interval",Pick(gate,502)==T);
  var tie=new[]{T with{Entity=20,X=1},T with{Entity=10,X=1},T with{Entity=30,X=0}};C("one nearest candidate with deterministic entity tie",Pick(new(),0,tie)?.Entity==10);
  var pause=new A();_=Pick(pause,0);pause.Retire(T.Entity,1,1,0);
  C("blocked or leash retirement backoff suppresses same target",Pick(pause,500) is null);
  C("retirement backoff not shortened by repeated scan",Pick(pause,1500) is null);
  C("retirement expires at2000ms",Pick(pause,2000)==T);
  var generation=new A();_=Pick(generation,0);generation.Retire(T.Entity,1,1,0);C("new spawn generation does not inherit old target timer",Pick(generation,500,[T with{Generation=2}]) is not null);
  var life=new A();_=Pick(life,0);life.Retire(T.Entity,1,1,0);C("new owner life clears old targeting timers",Pick(life,1,[T with{Life=2}],scope:S with{Life=2}) is not null);
  var epoch=new A();_=Pick(epoch,0);epoch.Retire(T.Entity,1,1,0);C("new epoch clears old target ownership",Pick(epoch,1,scope:S with{Epoch=2}) is not null);
  var connection=new A();_=Pick(connection,0);connection.Retire(T.Entity,1,1,0);C("new connection does not resume old aggro timer",Pick(connection,1,scope:S with{Connection=2}) is not null);
  var clock=new A();_=Pick(clock,100);Bad("backward clock fails closed",()=>Pick(clock,99));
  Bad("over40 source candidates fails closed",()=>Pick(new(),0,Enumerable.Range(1,41).Select(i=>T with{Entity=(uint)i}).ToArray()));
  Bad("duplicate entity candidates fail closed",()=>Pick(new(),0,[T,T]));
  var bounded=new A();_=Pick(bounded,0);for(uint i=1;i<=40;i++)bounded.Retire(i,1,1,0);Bad("retirement memory bounded to40 source entities",()=>bounded.Retire(41,1,1,0));
  C("policy leaves existing combat constants external unchanged",NewConfiguredOrdinaryProximityPolicy.ScanMilliseconds==500&&NewConfiguredOrdinaryProximityPolicy.Detection==6);
  Console.WriteLine($"PASS TOTAL {checks} PURE_NEW_PROXIMITY_GATE_NOT_HOST_OR_SOURCE_AI_PROOF");
 }
}
