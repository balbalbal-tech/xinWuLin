using Jianxia2.Shared;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileTestSupplyKind { HpMedicine,MpMedicine,IronSpear,BambooBow,WaterFireStick,JudgePen,WillowDualBlade,FlyingFishHand,WillowDart,BlackIronClaw,NoviceDagger }
public sealed record MobileTestSupplySnapshot(MobileTestPreparationStatus Status,string Step,string Error,IReadOnlyList<string> Confirmed);

// NEW explicit finite UI coordinator over existing negotiated grant services. Never originates a reward or RNG input.
public sealed partial class MobileBootstrapClient
{
    private enum TestSupplyStep { None,StoryClose,PracticeState,State,Open,Claim }
    private MobileTestPreparationStatus _testSupplyStatus;
    private TestSupplyStep _testSupplyStep;
    private MobileTestSupplyKind[] _testSupplyPlan=[];
    private int _testSupplyIndex;
    private readonly List<string> _testSupplyConfirmed=[];
    private string _testSupplyText="",_testSupplyError="",_testSupplyRequest="",_testSupplyReplyCode="";
    private ushort _testSupplyExpectedOpcode;
    private bool _testSupplyReceived,_testSupplyAccepted;
    private object? _testSupplyReply;
    private long _testSupplyScope,_testSupplyConnection,_testSupplyDeadline;
    private MobileHeroPresentation? _testSupplyHero;
    private New_OrdinaryObject? _testSupplyNpc;
    private object? _testSupplyNpcDeath;
    public MobileTestSupplySnapshot TestSupply
    {
        get { CheckTestSupplyOwner();return new(_testSupplyStatus,_testSupplyText,_testSupplyError,_testSupplyConfirmed.ToArray()); }
    }
    public static IReadOnlyList<MobileTestSupplyKind> TestSupplyPlan(bool medicine,bool hpMedicine,bool ironSpear,bool weaponSupply)
    {
        List<MobileTestSupplyKind> result=[];
        if(medicine){if(hpMedicine)result.Add(MobileTestSupplyKind.HpMedicine);result.Add(MobileTestSupplyKind.MpMedicine);}
        if(ironSpear){result.Add(MobileTestSupplyKind.IronSpear);if(weaponSupply){result.Add(MobileTestSupplyKind.BambooBow);result.Add(MobileTestSupplyKind.WaterFireStick);result.Add(MobileTestSupplyKind.JudgePen);result.Add(MobileTestSupplyKind.WillowDualBlade);result.Add(MobileTestSupplyKind.FlyingFishHand);result.Add(MobileTestSupplyKind.WillowDart);result.Add(MobileTestSupplyKind.BlackIronClaw);result.Add(MobileTestSupplyKind.NoviceDagger);}}
        return result.AsReadOnly();
    }
    private bool TestSupplyOwnerCurrent()
    {
        if(!CanUseStarter261||!CanMutateLivingHero||ScopeEpoch!=_testSupplyScope||ConnectionGeneration!=_testSupplyConnection||
            !ReferenceEquals(Presentation.Hero,_testSupplyHero)||!ReferenceEquals(CurrentStarter261Npc,_testSupplyNpc)||
            _testSupplyNpc is not {Alive:true} npc||!ReferenceEquals(npc.DeathIdentity,_testSupplyNpcDeath)||npc.Snapshot().Body.Unit.IsDead||
            RepeatedPath is not {ActiveOperation:null} path||path.Motion.Moving||!MovementWritesCompleted||MovementWritesFailed||
            EquipmentState is not {Active:true,Busy:false})return false;
        var a=path.Motion.Position;var b=npc.Snapshot().Body.Locatable.Position;
        double x=a.X-b.X,z=a.Z-b.Z;return double.IsFinite(x)&&double.IsFinite(z)&&x*x+z*z<=4;
    }
    private void CheckTestSupplyOwner()
    {if(_testSupplyStatus==MobileTestPreparationStatus.Running&&!TestSupplyOwnerCurrent())StopTestSupply("角色、连接、地图、装备操作或野叟交谈范围已改变；后续领取停止。");}
    public void CancelTestSupply()=>StopTestSupply("已主动停止；已确认保存的补给保留，已发出的单项仍由服务器裁决。");
    private void StopTestSupply(string error)
    {
        if(_testSupplyStatus!=MobileTestPreparationStatus.Running)return;
        _testSupplyStatus=MobileTestPreparationStatus.Stopped;_testSupplyError=error;_testSupplyStep=TestSupplyStep.None;_testSupplyRequest="";
    }
    public bool TryBeginTestSupply()
    {
        if(_testSupplyStatus==MobileTestPreparationStatus.Running||_preparationStatus==MobileTestPreparationStatus.Running||
            _starter261Pending is not null||_combatPending is not null||_medicinePending is not null||_ironSpearPending is not null||
            _medicineUsePending||!MedicineShortcutOperationIdle)return false;
        _testSupplyPlan=TestSupplyPlan(CanUseCombatMedicine,CanUseCombatHpMedicine,CanUseIronSpear,CanUseWeaponSupply).ToArray();
        if(_testSupplyPlan.Length==0)return false;
        _testSupplyHero=Presentation.Hero;_testSupplyNpc=CurrentStarter261Npc;_testSupplyNpcDeath=_testSupplyNpc?.DeathIdentity;
        _testSupplyScope=ScopeEpoch;_testSupplyConnection=ConnectionGeneration;
        if(!TestSupplyOwnerCurrent())return false;
        _testSupplyStatus=MobileTestPreparationStatus.Running;_testSupplyConfirmed.Clear();_testSupplyIndex=0;_testSupplyError="";
        _testSupplyText="检查当前测试补给前置";
        // Only medicine requires level2/learned35. The existing weapon-only service also permits real level1.
        if(CanUseCombatMedicine&&Presentation.CurrentLevel!=2)
        {StopTestSupply("药品需服务器真实2级且已学罗汉拳；请先选择人物准备，当前未升级或领取。");return true;}
        if(Starter261.Reply?.Menu is not null)
            QueueTestSupply(TestSupplyStep.StoryClose,"关闭当前任务交谈",StarterStoryOp.Close,TryCloseStarter261);
        else BeginTestSupplyPrerequisites();
        return true;
    }
    private void BeginTestSupplyPrerequisites()
    {
        if(CanUseCombatMedicine)QueueTestSupply(TestSupplyStep.PracticeState,"读取服务器罗汉拳学习前置",OrdinaryCombatOp.StateRequest,TryRequestCombatPracticeState);
        else NextTestSupply();
    }
    private void QueueTestSupply(TestSupplyStep step,string text,ushort opcode,Func<bool> submit)
    {
        CheckTestSupplyOwner();if(_testSupplyStatus!=MobileTestPreparationStatus.Running)return;
        _testSupplyStep=step;_testSupplyText=text;_testSupplyExpectedOpcode=opcode;_testSupplyDeadline=checked(_milliseconds()+20_000);
        _testSupplyReceived=_testSupplyAccepted=false;_testSupplyReply=null;_testSupplyReplyCode="";
        if(!submit()){StopTestSupply("请求未发出："+text+"。请重新确认状态，不会后台重试。");return;}
        _testSupplyRequest=step==TestSupplyStep.StoryClose?_starter261Pending??"":step==TestSupplyStep.PracticeState?_combatPending??"":
            IsTestSupplyMedicine?_medicinePending??"":_ironSpearPending??"";
        if(_testSupplyRequest.Length==0)StopTestSupply("请求关联缺失；结果未知，后续停止。");
    }
    private bool IsTestSupplyMedicine=>_testSupplyPlan[_testSupplyIndex] is MobileTestSupplyKind.HpMedicine or MobileTestSupplyKind.MpMedicine;
    private static string TestSupplyName(MobileTestSupplyKind kind)=>kind switch
    {MobileTestSupplyKind.HpMedicine=>"HP练习药",MobileTestSupplyKind.MpMedicine=>"MP练习药",MobileTestSupplyKind.IronSpear=>"铁枪",MobileTestSupplyKind.BambooBow=>"竹木弓",MobileTestSupplyKind.WaterFireStick=>"水火棍",MobileTestSupplyKind.JudgePen=>"判官笔",MobileTestSupplyKind.WillowDualBlade=>"柳叶双刀",MobileTestSupplyKind.FlyingFishHand=>"飞鱼手",MobileTestSupplyKind.WillowDart=>"柳叶刀",MobileTestSupplyKind.BlackIronClaw=>"黑铁爪",MobileTestSupplyKind.NoviceDagger=>"新手匕首",_=>throw new InvalidDataException("test_supply_kind")};
    private void NextTestSupply()
    {
        if(_testSupplyIndex==_testSupplyPlan.Length)
        {
            _testSupplyStatus=MobileTestPreparationStatus.Completed;_testSupplyStep=TestSupplyStep.None;_testSupplyRequest="";
            _testSupplyText="当前已协商测试补给处理完成；未开能力未请求";return;
        }
        string name=TestSupplyName(_testSupplyPlan[_testSupplyIndex]);
        QueueTestSupply(TestSupplyStep.State,"读取"+name+"领取账",IsTestSupplyMedicine?MobileMedicineOp.StateRequest:MobileIronSpearOp.StateRequest,
            IsTestSupplyMedicine?TryRequestMedicineState:TryRequestIronSpearState);
    }
    private void ConfirmTestSupply(string text)
    {_testSupplyConfirmed.Add(text);_testSupplyIndex++;NextTestSupply();}
    // Observation is called only after the existing correlation, Saved, owner, monotonic-revision and inventory checks.
    private void ObserveTestSupplyReply(string id,ushort opcode,bool accepted,object? state,string code)
    {
        if(_testSupplyStatus!=MobileTestPreparationStatus.Running||id!=_testSupplyRequest)return;
        if(opcode!=_testSupplyExpectedOpcode){StopTestSupply("服务器回应类型不匹配，后续停止。");return;}
        _testSupplyReceived=true;_testSupplyAccepted=accepted;_testSupplyReply=state;_testSupplyReplyCode=code;
    }
    // Called only by the visible panel or the finite consumer; getters never continue a request.
    public void AdvanceTestSupply()
    {
        CheckTestSupplyOwner();if(_testSupplyStatus!=MobileTestPreparationStatus.Running)return;
        if(_milliseconds()>_testSupplyDeadline){StopTestSupply("等待服务器确认超时；结果未知，后续停止，请重新读取状态。");return;}
        if(_testSupplyStep==TestSupplyStep.StoryClose)
        {
            var reply=Starter261;
            if(reply.State==MobileStarter261LoadState.Loading)return;
            if(reply.State!=MobileStarter261LoadState.Ready||reply.Reply is not {Accepted:true,Saved:true} value||value.RequestId!=_testSupplyRequest||value.RequestOpcode!=StarterStoryOp.Close)
            {StopTestSupply("任务交谈关闭未确认："+reply.Error);return;}
            BeginTestSupplyPrerequisites();return;
        }
        if(!_testSupplyReceived)return;
        if(!_testSupplyAccepted||_testSupplyReplyCode.Length>0)
        {StopTestSupply("服务器拒绝或结果未知："+_testSupplyReplyCode);return;}
        if(_testSupplyStep==TestSupplyStep.PracticeState)
        {
            if(_testSupplyReply is not OrdinaryCombatState{Enabled:true,Saved:true,Code:""} lesson||!ReferenceEquals(CombatPractice.Lesson,lesson)||
                !lesson.Learned.Any(s=>s.Id==35&&s.BaseLevel==1&&s.EffectiveLevel==1))
            {StopTestSupply("尚未收到已学罗汉拳1级的服务器确认；请先完成人物准备，本次不学习或领取。");return;}
            NextTestSupply();return;
        }
        var kind=_testSupplyPlan[_testSupplyIndex];string name=TestSupplyName(kind);
        bool claimed,canClaim;
        uint? confirmedMedicineRemaining=null;
        if(IsTestSupplyMedicine)
        {
            if(_testSupplyReply is not MobileMedicineState{Enabled:true,Saved:true,Code:""} state||!ReferenceEquals(Medicine.Value,state))
            {StopTestSupply("药品状态未获当前服务器确认。");return;}
            bool hp=kind==MobileTestSupplyKind.HpMedicine;claimed=hp?state.HpClaimed:state.Claimed;canClaim=hp?state.CanClaimHp:state.CanClaim;
            // The original receiver already matched this complete state to the current wire inventory.
            // Only its confirmed claimed ledger + absent item means zero; a missing/partial reply never reaches here.
            if(claimed)confirmedMedicineRemaining=(hp?state.HpItem:state.Item)?.Count??0u;
            if(_testSupplyStep==TestSupplyStep.Claim&&(hp?Medicine.HpItem:Medicine.Item) is not {Count:99})
            {StopTestSupply("药品领取未确认原99个库存；后续停止。");return;}
        }
        else
        {
            if(_testSupplyReply is not MobileIronSpearState{Enabled:true,Saved:true,Code:""} state||!ReferenceEquals(IronSpear.Value,state))
            {StopTestSupply("武器状态未获当前服务器确认。");return;}
            if(kind==MobileTestSupplyKind.IronSpear){claimed=state.Claimed;canClaim=state.CanClaim;}
            else
            {
                uint type=kind switch{MobileTestSupplyKind.BambooBow=>MobileWeaponSupplyCatalog.BambooBow.Type,MobileTestSupplyKind.WaterFireStick=>MobileWeaponSupplyCatalog.WaterFireStick.Type,MobileTestSupplyKind.JudgePen=>MobileWeaponSupplyCatalog.JudgePen.Type,MobileTestSupplyKind.WillowDualBlade=>MobileWeaponSupplyCatalog.WillowDualBlade.Type,MobileTestSupplyKind.FlyingFishHand=>MobileWeaponSupplyCatalog.FlyingFishHand.Type,MobileTestSupplyKind.WillowDart=>MobileWeaponSupplyCatalog.WillowDart.Type,MobileTestSupplyKind.BlackIronClaw=>MobileWeaponSupplyCatalog.BlackIronClaw.Type,MobileTestSupplyKind.NoviceDagger=>MobileWeaponSupplyCatalog.NoviceDagger.Type,_=>throw new InvalidDataException("test_supply_kind")};
                var row=state.Supplies?.SingleOrDefault(s=>s.Type==type);
                if(row is null){StopTestSupply("服务器未给出已协商"+name+"目录项。");return;}
                claimed=row.Claimed;canClaim=row.CanClaim;
            }
        }
        if(_testSupplyStep==TestSupplyStep.State)
        {
            if(claimed){ConfirmTestSupply(MobileTestSupplyFeedback.AlreadyClaimed(kind,confirmedMedicineRemaining));return;}
            QueueTestSupply(TestSupplyStep.Open,"取得"+name+"原领取许可",IsTestSupplyMedicine?MobileMedicineOp.Open:MobileIronSpearOp.Open,
                IsTestSupplyMedicine?TryOpenMedicine:TryOpenIronSpear);return;
        }
        if(_testSupplyStep==TestSupplyStep.Open)
        {
            if(claimed){StopTestSupply("领取账在交谈期间改变，请重新读取状态。");return;}
            if(!canClaim){StopTestSupply("服务器未允许领取"+name+"（请检查库存、资格及交谈状态）；未绕过限制。");return;}
            Func<bool> claim=kind switch{MobileTestSupplyKind.HpMedicine=>TryClaimHpMedicine,MobileTestSupplyKind.MpMedicine=>TryClaimMedicine,
                MobileTestSupplyKind.IronSpear=>TryClaimIronSpear,MobileTestSupplyKind.BambooBow=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.BambooBow.Type),MobileTestSupplyKind.WaterFireStick=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.WaterFireStick.Type),MobileTestSupplyKind.JudgePen=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.JudgePen.Type),MobileTestSupplyKind.WillowDualBlade=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.WillowDualBlade.Type),MobileTestSupplyKind.FlyingFishHand=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.FlyingFishHand.Type),MobileTestSupplyKind.WillowDart=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.WillowDart.Type),MobileTestSupplyKind.BlackIronClaw=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.BlackIronClaw.Type),MobileTestSupplyKind.NoviceDagger=>()=>TryClaimWeaponSupply(MobileWeaponSupplyCatalog.NoviceDagger.Type),_=>throw new InvalidDataException("test_supply_kind")};
            QueueTestSupply(TestSupplyStep.Claim,"等待"+name+"实际保存与库存确认",IsTestSupplyMedicine?MobileMedicineOp.Claim:MobileIronSpearOp.Claim,claim);return;
        }
        if(_testSupplyStep==TestSupplyStep.Claim)
        {
            if(!claimed){StopTestSupply(name+"未获已领保存确认，后续停止。");return;}
            ConfirmTestSupply(name+(IsTestSupplyMedicine?"99个":"1件")+"已保存并进入实际库存");
        }
    }
}
