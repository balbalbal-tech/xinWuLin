using System.Security.Cryptography;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessScripts;

if(args.Length!=1)throw new ArgumentException("one mode required: vectors / source-failure / success / cache-boundary");
int checks=0;
void Check(bool yes,string code){if(!yes)throw new InvalidDataException("check:"+code);checks++;}
void Reject(Action action,string code){try{action();}catch(Exception e)when(e.Message==code){checks++;return;}throw new InvalidDataException("expected:"+code);}
byte[] Snapshot(OnlineState state)=>JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
OnlineState Fresh()=>new(){ActiveSkillWorld=new(){RandomSeed=123},Characters={
 [1]=new(1,"qa35_config","config","new-test-fixture","source binding check",[])},AdventurePlayers={
 [1]=new(){CharacterId=1,CharacterGeneration=1,Hp=100,MaxHp=100,Position=new(100,10*AdventurePosition.Scale,10*AdventurePosition.Scale)}},Gameplay=new(){Actors={
 [1]=new(){Id=1,Generation=1,Level=1,Map=100,X=10,Y=10}}}};
OnlineState Legacy(bool world=true)
{
 var s=Fresh();s.AdventurePlayers[1].Sect=1;s.AdventurePlayers[1].Route=4;s.Gameplay.Actors[1].Level=12;
 s.AdventurePlayers[1].CombatResources=new(){Gas=10,MaxGas=10};
 s.ActiveSkills.Add(1,new(){CharacterId=1,Generation=1,Learned=new(){[34]=new(34,1,1),[35]=new(35,1,1)},Target=new(){Id=3_500_000_001,Position=new(100,13*AdventurePosition.Scale,10*AdventurePosition.Scale)}});
 if(!world)s.ActiveSkillWorld=null;return s;
}
if(args[0]=="vectors")
{
 string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
 byte[] master=File.ReadAllBytes(Path.Combine(root,"native","skills.txt")),helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),script=File.ReadAllBytes(Path.Combine(root,"legacy-gs35","35.lua"));
 var p=LegacyGs35OriginalParameters.Read(35,1,master,helper,script);Check(p.Damage.Coefficients==new FactorCoefficients(0,0,0,0,0,0,95,0,0)&&p.Damage.Maximum==0&&p.FetterProbability==25,"original-operands");
 Check((p.Damage.PA,p.Damage.PB,p.Damage.PC,p.Damage.PD,p.Damage.PX)==(0,20,0,100,100),"original-probability");
 var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,7);Check(records.Count==6&&LegacyGs35OriginalParameters.Compile(records)==p,"six-records");
 Reject(()=>LegacyGs35OriginalParameters.Read(36,1,master,helper,script),"legacy_gs35_original_L1_only");
 Reject(()=>LegacyGs35OriginalParameters.Read(35,2,master,helper,script),"legacy_gs35_original_L1_only");
 foreach(int which in new[]{0,1,2}){var inputs=new[]{master.ToArray(),helper.ToArray(),script.ToArray()};inputs[which][20]^=1;Reject(()=>LegacyGs35OriginalParameters.Read(35,1,inputs[0],inputs[1],inputs[2]),"legacy_gs35_original_source_identity");}
 for(int i=0;i<records.Count;i++){var changed=records.ToArray();changed[i]=(changed[i].Category,changed[i].Index,changed[i].Value+"0");Reject(()=>LegacyGs35OriginalParameters.Compile(changed),"legacy_gs35_original_exact_configuration");}
 Reject(()=>LegacyGs35OriginalParameters.Compile(records.Take(5).ToArray()),"legacy_gs35_original_exact_configuration");
 Reject(()=>LegacyGs35OriginalParameters.Compile(records.Reverse().ToArray()),"legacy_gs35_original_exact_configuration");
 foreach(int attack in new[]{0,1,50,100,1000})
 {
  Check(TrainingArithmetic.Factor(new(new(0,0,0,0,0),p.Damage.Coefficients,attack,0,1))==TrainingArithmetic.Factor(new(new(0,0,0,0,0),new(0,0,0,0,0,0,95,0,0),attack,0,1)),"pure-factor");
  Check(TrainingArithmetic.Probability(new(p.Damage.PA,p.Damage.PB,p.Damage.PC,p.Damage.PD,p.Damage.PX,attack,0,1))==100,"pure-probability");
 }
 // Runtime cost data is never read by this owner; the harness installs a
 // deliberately unusable NEW cost config and a modified runtime-source alias.
 Check(LegacyGs35OriginalParameters.Current==p,"owned-independent-current");
 Console.WriteLine(JsonSerializer.Serialize(new{mode=args[0],checks,parameters=p,sha256=Hash(JsonSerializer.SerializeToUtf8Bytes(p)),rngExecuted=false}));
}
else if(args[0]=="source-failure")
{
 // Harness corrupts only the independently deployed original script before
 // process start. No successful cast, Tick, replay receipt or RNG is executed.
 foreach(bool hasWorld in new[]{false,true})
 {
  var s=Legacy(hasWorld);byte[] before=Snapshot(s);int saves=0;
  Reject(()=>_ = new ActiveSkillService(s,()=>saves++,TimeProvider.System,123),"legacy_gs35_original_source_identity");
  Check(saves==0&&before.SequenceEqual(Snapshot(s)),"constructor-source-failure-atomic");
 }
 var seedless=Legacy(false);int seedSaves=0;byte[] seedBefore=Snapshot(seedless);
 Reject(()=>_ = new ActiveSkillService(seedless,()=>seedSaves++,TimeProvider.System,null),"active_explicit_qa_seed_required");
 Check(seedSaves==0&&seedBefore.SequenceEqual(Snapshot(seedless)),"old-seed-error-first");
 foreach(bool deferred in new[]{false,true})
 {
  var s=Fresh();int saves=0;var service=new ActiveSkillService(s,()=>saves++,TimeProvider.System,null);byte[] before=Snapshot(s);
  Reject(()=>service.PrepareIsolatedQa(1,-1,deferred),"active_qa_requires_fresh_isolated_character");
  Check(saves==0&&before.SequenceEqual(Snapshot(s)),"old-admission-error-first");
  Reject(()=>service.PrepareIsolatedQa(1,10,deferred),"legacy_gs35_original_source_identity");
  Check(saves==0&&before.SequenceEqual(Snapshot(s)),"prepare-source-failure-atomic");
 }
 // Empty services do not acquire an original-source dependency, including the
 // unchanged explicit seed -> initial world save behavior.
 var empty=new OnlineState();int emptySaves=0;_ = new ActiveSkillService(empty,()=>emptySaves++,TimeProvider.System,123);
 Check(emptySaves==1&&empty.ActiveSkillWorld!.RandomSeed==123,"empty-service-no-dependency");
 // Invalid whole profile rejects at its old first guard, before any source
 // reader/Resolve loop. Successful whole gameplay is intentionally not tested.
 var whole=Legacy();whole.ActiveSkills[1].Whole=new(){Profile=new(){Policy="invalid-guard-only"}};byte[] wholeBefore=Snapshot(whole);int wholeSaves=0;
 Reject(()=>_ = new ActiveSkillService(whole,()=>wholeSaves++,TimeProvider.System,null),"luohan_profile");
 Check(wholeSaves==0&&wholeBefore.SequenceEqual(Snapshot(whole)),"whole-only-no-legacy-source");
 // A failed Lazy is not a prepared source; the bridge must not re-enter its
 // cached exception or attempt a retry while the original file is unavailable.
 var failedState=Fresh();var failedService=new ActiveSkillService(failedState,()=>throw new InvalidDataException("unexpected-save"),TimeProvider.System,null);
 string failedPath=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources","legacy-gs35","35.lua");string heldPath=failedPath+".isolated-failed-held";
 File.Move(failedPath,heldPath);
 try
 {
  Check(LegacyGs35OriginalParameters.Prepared is null,"failed-lazy-not-prepared");
  Reject(()=>{try{_ = typeof(ActiveSkillService).GetProperty("PreparedLegacySource",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(failedService);}
    catch(TargetInvocationException e)when(e.InnerException is InvalidOperationException){throw e.InnerException;}},"active_legacy_source_not_prepared");
  Check(LegacyGs35OriginalParameters.Prepared is null,"failed-bridge-never-loads");
 }
 finally{File.Move(heldPath,failedPath);}
 Console.WriteLine(JsonSerializer.Serialize(new{mode=args[0],checks,sourceFailureAtomic=true,rngExecuted=false}));
}
else if(args[0]=="cache-boundary")
{
    // Getter only: never Cast/Tick. Both service instances predate admission.
    var state=Fresh();int saves=0;
    var first=new ActiveSkillService(state,()=>saves++,TimeProvider.System,null);
    var second=new ActiveSkillService(state,()=>saves++,TimeProvider.System,null);
    var accessor=typeof(ActiveSkillService).GetProperty("PreparedLegacySource",BindingFlags.Instance|BindingFlags.NonPublic)!;
    object ReadPrepared(ActiveSkillService service)
    {
        try{return accessor.GetValue(service)!;}
        catch(TargetInvocationException e)when(e.InnerException is InvalidOperationException)
        {throw e.InnerException;}
    }
    string path=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources","legacy-gs35","35.lua");
    string held=path+".isolated-check-held";
    Check(LegacyGs35OriginalParameters.Prepared is null,"cold-static-cache-empty");
    File.Move(path,held);
    try
    {
        Reject(()=>_ = ReadPrepared(first),"active_legacy_source_not_prepared");
        Check(LegacyGs35OriginalParameters.Prepared is null,"cold-getter-never-loads");
    }
    finally{File.Move(held,path);}
    second.PrepareIsolatedQa(1);
    var prepared=LegacyGs35OriginalParameters.Prepared;Check(prepared is not null,"other-instance-prepared-static");
    byte[] beforeBridge=Snapshot(state);int savesBeforeBridge=saves;
    File.Move(path,held);
    try
    {
        Check(ReferenceEquals(ReadPrepared(first),prepared),"older-instance-bridges-without-file");
        Check(ReferenceEquals(ReadPrepared(second),prepared),"preparer-retains-same-owner");
        Check(ReferenceEquals(ReadPrepared(first),prepared),"bridged-instance-caches-same-owner");
        Check(saves==savesBeforeBridge&&beforeBridge.SequenceEqual(Snapshot(state)),"bridge-no-state-or-save-mutation");
    }
    finally{File.Move(held,path);}
    Console.WriteLine(JsonSerializer.Serialize(new{mode=args[0],checks,crossInstanceBridge=true,coldNoIo=true,warmNoIo=true,rngExecuted=false}));
}
else if(args[0]=="success")
{
 // Only zero-cast admission/state validation; ValidateCastSchedule is not reached.
 var observations=new List<object>();
 foreach(bool deferred in new[]{false,true})
 {
  var s=Fresh();int saves=0;var service=new ActiveSkillService(s,()=>saves++,TimeProvider.System,null);
  service.PrepareIsolatedQa(1,10,deferred);Check(saves==(deferred?0:1),"save-count");
  _ = new ActiveSkillService(s,()=>saves++,TimeProvider.System,null);
  observations.Add(new{deferred,saves,stateSha256=Hash(Snapshot(s)),state=s});
 }
 Console.WriteLine(JsonSerializer.Serialize(new{mode=args[0],checks,observations,rngExecuted=false}));
}
else throw new ArgumentException("unknown mode");
