using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Training;

int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string code){try{action();throw new Exception("expected_"+code);}catch(InvalidDataException e)when(e.Message==code){Check(true,"reject_"+code);}}
var parent=new StoredMobileTumoCast{Sequence=9,SourceSkillId=2336,DisplaySkillId=11802,DefinitionId=MobileQiongtuRootContract.DefinitionId,
    TargetUid=28732,TargetCreation=12,TargetSessionEpoch="0123456789abcdef0123456789abcdef",Status="pending"};
var trace=new BladeRootCombatTrace("test",2336,11802,1,1,0,new(10,10,10,10,10),215,100,95,1234,5678,3,
    new(1234,1,true),new(2345,1,true),null,100,90,10,"hit");
var child=MobileQiongtuRootPolicy.CreateChildReceipt(parent,trace,116);
var rootImpact=new StoredMobileBladeRootImpact{ResolvedMs=100,Frame=3,AcceptedCoreFrame=100,TargetSessionEpoch=parent.TargetSessionEpoch,
    MapId=8,TargetUid=28732,TargetCreation=12,TargetRevision=2,MaximumHp=144,Trace=trace};
var pending=parent with{RootImpact=rootImpact,QiongtuSubskill=child,FirstImpactAcceptedCoreFrame=100,FollowupDueAcceptedCoreFrame=116};
MobileQiongtuRootPolicy.ValidateChild(pending);
Check(child.PolicyId==MobileQiongtuSubskillContract.PolicyId&&child.PolicySha256==MobileQiongtuSubskillContract.Sha256&&
    child.CastSequence==9&&child.ParentSkillId==2336&&child.ChildSkillId==2340&&child.Ordinal==2&&child.TargetCreation==12&&
    child.SelectionSeedAfter==child.SelectionDraw!.Value.NextSeed&&child.DueAcceptedCoreFrame==(child.Status=="pending"?116:null),
    "versioned independent selection receipt binds sequence/ordinal/target life and replay seed");
Reject(()=>MobileQiongtuRootPolicy.ValidateChild(pending with{QiongtuSubskill=child with{SelectionSeedBefore=child.SelectionSeedBefore+1}}),"qiongtu_child_selection_replay");
var selectedParent=Enumerable.Range(10,256).Select(seq=>parent with{Sequence=seq}).FirstOrDefault(candidate=>
    MobileQiongtuRootPolicy.CreateChildReceipt(candidate,trace,116).Status=="pending")??throw new Exception("deterministic child proc fixture unavailable");
var selectedReceipt=MobileQiongtuRootPolicy.CreateChildReceipt(selectedParent,trace,116);
var selectedCast=selectedParent with{RootImpact=rootImpact,FollowupDueAcceptedCoreFrame=116,QiongtuSubskill=selectedReceipt};
MobileQiongtuRootPolicy.ValidateChild(selectedCast);
Check(selectedReceipt.Status=="pending"&&selectedReceipt.SelectionDraw is{Passed:true},"deterministic independent proc stream produces replayable child decision");
{
    var second=QiongtuRootCombatArithmetic.ResolveChild(trace,7,99);
    var secondImpact=new StoredMobileBladeRootImpact{ResolvedMs=150,Frame=4,AcceptedCoreFrame=116,TargetSessionEpoch=parent.TargetSessionEpoch,
        MapId=8,TargetUid=28732,TargetCreation=12,TargetRevision=3,MaximumHp=144,Trace=second};
    var resolved=selectedCast with{FollowupImpact=secondImpact,QiongtuSubskill=selectedReceipt with{Status="resolved",Impact=secondImpact}};
    MobileQiongtuRootPolicy.ValidateChild(resolved);
    Check(second.SourceSkillId==2340&&second.Damage==2&&second.HpAfter==5&&second.SeedAfter==99&&second.DrawCount==0,
        "NEW child factor20 uses floor of committed primary damage with separate RNG stream");
    var cold= selectedCast with{Status="cancelled",QiongtuSubskill=MobileQiongtuRootPolicy.EndPendingOnCancel(selectedReceipt,true)};
    MobileQiongtuRootPolicy.ValidateChild(cold);
    Check(cold.FollowupImpact is null&&cold.QiongtuSubskill!.Status=="terminated"&&MobileQiongtuRootPolicy.EndPendingOnCancel(selectedReceipt,false)==selectedReceipt,
        "pending child end-on-cancel terminates with no damage replay while normal resolution preserves it");
}
Check(MobileQiongtuSubskillContract.Probability==30&&MobileQiongtuSubskillContract.FactorPercent==20&&
    MobileQiongtuSubskillContract.DelayAcceptedCoreFrames==16&&MobileQiongtuSubskillContract.Followup.SourceSkillId==2340&&
    MobileQiongtuSubskillContract.Followup.DelayAcceptedCoreFrames==16,
    "source 30/20/wait16 literals are explicitly NEW two-ordinal policy");
Console.WriteLine($"QIONGTU_SUBSKILL_POLICY_PASS {checks}");
