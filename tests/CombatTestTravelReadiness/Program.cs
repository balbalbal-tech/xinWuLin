using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Client;
using Jianxia2.Shared;

// Real service/store/menu + WireJson + production Client text helper.
// Authority/contact delegates are fixture-owned. No full Host/TCP or rendered UI claim.
if(args.Length!=2)throw new ArgumentException("SOURCE_ROOT FRESH_OUTPUT_DIRECTORY");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);
if(Directory.Exists(output)||File.Exists(output))throw new InvalidOperationException("fresh_output_required");
Directory.CreateDirectory(output);
var labels=new List<string>();bool passed=false;string? error=null;
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);labels.Add(label);Console.WriteLine("PASS TRAVEL_READINESS "+label);}
string Fingerprint(OnlineState state)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json)));
try
{
    QaEnvironment.Initialize(root);
    foreach(bool learnFirst in new[]{false,true})
    {
        string prefix=learnFirst?"learn_first":"level_first";
        string directory=Path.Combine(output,prefix);
        var clock=new ReadinessClock();
        var rules=CombatTestCombatRules.Load(null);
        var caller=new CombatTestCaller(1,1,"readiness",1);
        int sequence=100;
        CombatTestService Service(BusinessStore store)
        {
            var service=new CombatTestService(store,true,(who,_)=>who==caller?null:"qa_owner",who=>who==caller?null:"qa_contact",()=>true,clock);
            QaEnvironment.HookService(service,rules,clock);return service;
        }
        CombatTestState Menu(CombatTestService service)
        {
            clock.Advance();
            if(service.Open(caller) is not{Accepted:true,Saved:true})throw new InvalidDataException("menu_open");
            return WireJson.Decode<CombatTestReply>(WireJson.Encode(new CombatTestReply{RequestId="10000000000000000000000000000000",RequestOpcode=CombatTestOp.Open,
                Accepted=true,Saved=service.IsSaved,State=service.View(caller)})).State??throw new InvalidDataException("menu_decode");
        }
        CombatTestResult Act(CombatTestService service,string action)
        {
            var before=Menu(service);sequence++;
            return service.Command(caller,new CombatTestActionRequest{RequestId=sequence.ToString("x32"),OperationId=sequence.ToString("x32"),
                Action=action,Generation=caller.Generation,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,
                ExpectedTestRevision=before.Revision,MenuToken=before.MenuToken,TargetMap=action=="travel-out"?105:0});
        }
        void Observe(CombatTestService service,int level,int learned,bool ready,string point)
        {
            var state=Menu(service);var option=state.Menu.Single(x=>x.Action=="travel-out");
            Check(state.Level==level&&state.LearnedSkillCount==learned,prefix+"_"+point+"_state");
            Check(option.Enabled==ready&&option.Code==(ready?"":"combat_test_training_required"),prefix+"_"+point+"_menu");
            Check(CombatTestTrainingPresentation.Ready(state)==ready&&CombatTestTrainingPresentation.Status(state).Contains($"当前等级：{level}；已学测试技能：{learned} 项。"),prefix+"_"+point+"_client_status");
        }
        void RejectTravel(BusinessStore store,CombatTestService service,string point)
        {
            string before=Fingerprint(store.State);var result=Act(service,"travel-out");
            Check(result is{Accepted:false,Saved:true,WasReplay:false,Code:"combat_test_training_required"},prefix+"_"+point+"_authoritative_reject");
            Check(Fingerprint(store.State)==before,prefix+"_"+point+"_no_mutation");
        }
        string learnedHash;
        using(var store=QaEnvironment.OpenStore(directory,true,rules))
        {
            var service=Service(store);
            var credential=PasswordCredentials.Create(Guid.NewGuid().ToString("N"));
            store.State.Accounts.Add(caller.Account,new(){Username=caller.Account,Salt=credential.Salt,PasswordHash=credential.Hash});store.Save();
            string nonce=AdventureInitialPolicy.Digest("travel-readiness-"+prefix);
            uint id=store.CreateAdventurePlayer(caller.Account,AdventureInitialPolicy.CreationKey(caller.Account,nonce),nonce,
                AdventureInitialPolicy.RequestDigest("传送前置核验",1011,"male"),"传送前置核验",1011,"male",clock.GetUtcNow(),(_,_)=>()=>{});
            Check(id==caller.CharacterId,prefix+"_actual_created");
            Observe(service,1,0,false,"fresh");RejectTravel(store,service,"fresh");
            Check(Act(service,learnFirst?"learn-all-skills":"level-60") is{Accepted:true,Saved:true,WasReplay:false},prefix+"_first_manual_action");
            Observe(service,learnFirst?1:60,learnFirst?1245:0,false,"partial");RejectTravel(store,service,"partial");
            Check(Act(service,learnFirst?"level-60":"learn-all-skills") is{Accepted:true,Saved:true,WasReplay:false},prefix+"_second_manual_action");
            Observe(service,60,1245,true,"ready");
            learnedHash=service.View(caller)!.LearnedSkillsSha256;
            Check(store.State.CombatTestWorld!.Players[caller.CharacterId].Receipts.Count==2,prefix+"_exact_two_receipts");
        }
        byte[] beforeLoad=File.ReadAllBytes(Path.Combine(directory,"business-world.json"));
        using(var store=QaEnvironment.OpenStore(directory,true,rules))
        {
            var service=Service(store);Observe(service,60,1245,true,"cold");
            Check(service.View(caller)!.LearnedSkillsSha256==learnedHash&&File.ReadAllBytes(Path.Combine(directory,"business-world.json")).SequenceEqual(beforeLoad),prefix+"_cold_preserves_skill_hash_and_bytes");
            string before=Fingerprint(store.State);
            Check(Act(service,"learn-all-skills") is{Accepted:false,Saved:true,Code:"combat_test_already_learned"}&&Fingerprint(store.State)==before,prefix+"_duplicate_learn_no_mutation");
            Check(Act(service,"travel-out") is{Accepted:true,Saved:true,WasReplay:false}&&service.View(caller) is{Map:105,Level:60,LearnedSkillCount:1245},prefix+"_actual_travel_saved");
        }
    }
    Check(CombatTestTrainingPresentation.Requirements(null).Contains("提升到60级")&&CombatTestTrainingPresentation.Requirements(null).Contains("学习所有门派技能（1级）"),"null_state_both_steps");
    Check(CombatTestTrainingPresentation.Requirements(new(){Level=60,LearnedSkillCount=0}).StartsWith("已到60级，请再选择"),"level_only_learn_instruction");
    Check(CombatTestTrainingPresentation.Requirements(new(){Level=1,LearnedSkillCount=1245}).StartsWith("技能已学，请先选择"),"learn_only_level_instruction");
    Check(!CombatTestTrainingPresentation.Ready(new(){Level=61,LearnedSkillCount=1245})&&CombatTestTrainingPresentation.Requirements(new(){Level=61,LearnedSkillCount=1245}).Contains("勿删档"),"abnormal_61_no_auto_upgrade");
    Check(CombatTestTrainingPresentation.Requirements(new(){Level=60,LearnedSkillCount=1245}).Contains("重新打开"),"ready_but_rejected_refresh_instruction");
    Check(CombatTestTrainingPresentation.Explain("combat_test_training_required",null).Contains("战斗测试员")&&CombatTestTrainingPresentation.Explain("combat_test_menu_stale",null)=="combat_test_menu_stale","only_training_reason_translated");
    passed=true;
}
catch(Exception ex){error=ex.ToString();Console.Error.WriteLine(error);}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{schema="combat-test-travel-readiness-v1",passed,checks=labels.Count,labels,error,
    actualServiceStore=true,actualWireJson=true,clientProductionTextHelper=true,fullServerTcp=false,renderedUi=false},new JsonSerializerOptions{WriteIndented=true}));
return passed?0:1;

sealed class ReadinessClock:TimeProvider
{
    private DateTimeOffset now=new(2026,10,12,12,0,0,TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow()=>now;
    internal void Advance()=>now=now.AddSeconds(1);
}
