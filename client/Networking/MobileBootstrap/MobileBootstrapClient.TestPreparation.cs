using Jianxia2.Shared;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileTestPreparationStatus { Idle,Running,Completed,Stopped }
public sealed record MobileTestPreparationSnapshot(MobileTestPreparationStatus Status,string Step,string Error,IReadOnlyList<string> Confirmed);

// NEW UI coordinator, not a new reward/learning service. Each write goes through its existing authenticated request.
public sealed partial class MobileBootstrapClient
{
    private enum PreparationStep { None,StoryState,StoryOpen,StoryAccept,StoryFinish,StoryClose,Level,Timer,PracticeState,SkillOpen,SkillLearn }
    private PreparationStep _preparationStep;
    private OrdinaryCombatState? _preparationCombatReply;
    private bool _preparationCombatAccepted,_preparationCombatReceived;
    private MobileTestPreparationStatus _preparationStatus;
    private readonly List<string> _preparationConfirmed=[];
    private int[] _preparationSkills=[];
    private int _preparationSkillIndex;
    private string _preparationText="",_preparationError="",_preparationRequest="";
    private long _preparationDeadline,_preparationScope,_preparationConnection,_preparationTimer,_preparationAnnouncementSequence;
    private MobileHeroPresentation? _preparationHero;
    private New_OrdinaryObject? _preparationNpc;
    private object? _preparationNpcDeath;
    public MobileTestPreparationSnapshot TestPreparation
    {
        get { CheckTestPreparationOwner();return new(_preparationStatus,_preparationText,_preparationError,_preparationConfirmed.ToArray()); }
    }
    public static IReadOnlyList<int> TestPreparationSkills(bool equipmentCombat,bool second,bool weituo,bool wenshu,bool daxumi,bool fuhu)
    {
        List<int> result=[35];if(equipmentCombat)return result.AsReadOnly();
        if(second)result.Add(36);if(weituo)result.Add(38);if(wenshu)result.Add(39);
        if(weituo&&daxumi)result.Add(41);if(fuhu)result.Add(46);return result.AsReadOnly();
    }
    private bool TestPreparationOwnerCurrent()
    {
        if(!CanUseStarter261||!CanUseCombatPractice||!CanMutateLivingHero||ScopeEpoch!=_preparationScope||
            ConnectionGeneration!=_preparationConnection||!ReferenceEquals(Presentation.Hero,_preparationHero)||
            !ReferenceEquals(CurrentStarter261Npc,_preparationNpc)||_preparationNpc is not {Alive:true} npc||
            !ReferenceEquals(npc.DeathIdentity,_preparationNpcDeath)||npc.Snapshot().Body.Unit.IsDead||
            RepeatedPath is not {ActiveOperation:null} path||path.Motion.Moving||!MovementWritesCompleted||MovementWritesFailed)return false;
        var a=path.Motion.Position;var b=npc.Snapshot().Body.Locatable.Position;
        double x=a.X-b.X,z=a.Z-b.Z;return double.IsFinite(x)&&double.IsFinite(z)&&x*x+z*z<=4;
    }
    private void CheckTestPreparationOwner()
    {if(_preparationStatus==MobileTestPreparationStatus.Running&&!TestPreparationOwnerCurrent())StopTestPreparation("角色、连接、地图或野叟交谈范围已改变；后续准备已停止。");}
    public void CancelTestPreparation()=>StopTestPreparation("已主动停止；已确认保存的项目保留，已发出的单项仍由服务器裁决。");
    private void StopTestPreparation(string error)
    {
        if(_preparationStatus!=MobileTestPreparationStatus.Running)return;
        _preparationStatus=MobileTestPreparationStatus.Stopped;_preparationError=error;
        _preparationStep=PreparationStep.None;_preparationRequest="";
    }
    public bool TryBeginTestPreparation()
    {
        if(_testSupplyStatus==MobileTestPreparationStatus.Running||_medicinePending is not null||_ironSpearPending is not null||_medicineUsePending||
            _preparationStatus==MobileTestPreparationStatus.Running||!CanUseStarter261||!CanUseCombatPractice||
            _starter261Pending is not null||_combatPending is not null||EquipmentState is {Busy:true})return false;
        _preparationHero=Presentation.Hero;_preparationNpc=CurrentStarter261Npc;_preparationNpcDeath=_preparationNpc?.DeathIdentity;
        _preparationScope=ScopeEpoch;_preparationConnection=ConnectionGeneration;
        if(!TestPreparationOwnerCurrent())return false;
        _preparationConfirmed.Clear();_preparationError="";_preparationStatus=MobileTestPreparationStatus.Running;
        _preparationSkills=TestPreparationSkills(EnableEquipmentCombat,CanUseCombatSecond,CanUseCombatWeituo,CanUseCombatWenshu,CanUseCombatDaxumi,CanUseCombatFuhu).ToArray();_preparationSkillIndex=0;
        QueuePreparation(PreparationStep.StoryState,"读取服务器任务261状态",TryRequestStarter261State);return _preparationStatus==MobileTestPreparationStatus.Running;
    }
    private void QueuePreparation(PreparationStep step,string text,Func<bool> submit)
    {
        if(_preparationStatus!=MobileTestPreparationStatus.Running)return;
        _preparationStep=step;_preparationText=text;_preparationDeadline=checked(_milliseconds()+20_000);
        _preparationCombatReply=null;_preparationCombatAccepted=false;_preparationCombatReceived=false;
        if(!submit()){StopTestPreparation("请求未发出："+text+"。请检查状态后重新开始，不会后台重试。");return;}
        _preparationRequest=step is PreparationStep.StoryState or PreparationStep.StoryOpen or PreparationStep.StoryAccept or PreparationStep.StoryFinish or PreparationStep.StoryClose?
            _starter261Pending??"":_combatPending??"";
    }
    private void ConfirmPreparation(string text)=>_preparationConfirmed.Add(text);
    // Called by the visible preparation panel only. Reading a snapshot never submits the next operation.
    public void AdvanceTestPreparation()
    {
        CheckTestPreparationOwner();if(_preparationStatus!=MobileTestPreparationStatus.Running)return;
        if(_milliseconds()>_preparationDeadline){StopTestPreparation("等待服务器确认超时；结果未知，后续已停止，请重新读取状态。");return;}
        if(_preparationStep==PreparationStep.Level)
        {
            if(Presentation.CurrentLevel==1)
            {
                if(_systemAnnouncementSequence!=_preparationAnnouncementSequence)
                    StopTestPreparation("升级期间收到服务器提示，后续停止："+(_systemAnnouncements.LastOrDefault()?.Text??"未知结果"));
                return;
            }
            if(Presentation.CurrentLevel!=2){StopTestPreparation("服务器等级超出当前1→2测试范围。");return;}
            ConfirmPreparation("服务器84确认：角色已到2级");WaitPreparationTimer();return;
        }
        if(_preparationStep==PreparationStep.Timer)
        {
            if(_milliseconds()<_preparationTimer)return;
            QueuePreparation(PreparationStep.PracticeState,"确认原成长回调与当前已学技能",TryRequestCombatPracticeState);return;
        }
        if(_preparationStep is PreparationStep.StoryState or PreparationStep.StoryOpen or PreparationStep.StoryAccept or PreparationStep.StoryFinish or PreparationStep.StoryClose)
        {
            var snap=Starter261;
            if(snap.State==MobileStarter261LoadState.Loading)return;
            if(snap.State!=MobileStarter261LoadState.Ready||snap.Reply is not {Accepted:true,Saved:true,State:{} state} reply||reply.RequestId!=_preparationRequest)
            {StopTestPreparation("任务服务未确认保存："+snap.Error);return;}
            // State.Tasks is the no-NPC summary (its action flags can be starter_wrong_npc).
            // Only the correlated, validated current NPC Menu.Tasks authorizes accepting/finishing.
            var task=(_preparationStep is PreparationStep.StoryOpen or PreparationStep.StoryAccept ?
                reply.Menu?.Tasks : state.Tasks)?.SingleOrDefault(t=>t.TaskId==261);
            if(task is null||state.Level is <1 or >2){StopTestPreparation("服务器任务或等级不在当前已开放范围。");return;}
            switch(_preparationStep)
            {
                case PreparationStep.StoryState:
                    // Always reacquire a real current NPC menu; it evaluates original conditions, not client task bits.
                    QueuePreparation(PreparationStep.StoryOpen,"取得野叟真实任务条件",TryOpenStarter261);return;
                case PreparationStep.StoryOpen:
                    if(task.Completed){ConfirmPreparation("任务261已完成，跳过奖励");ClosePreparationStory();return;}
                    if(!task.Accepted&&task.CanAccept){QueuePreparation(PreparationStep.StoryAccept,"接受原任务261",TryAcceptStarter261);return;}
                    if(task.Accepted&&task.CanFinish&&task.ObjectiveMet){QueuePreparation(PreparationStep.StoryFinish,"完成原任务261",TryFinishStarter261);return;}
                    StopTestPreparation("原任务条件未满足："+(task.Accepted?task.FinishCode:task.AcceptCode));return;
                case PreparationStep.StoryAccept:
                    if(!task.Accepted||task.Completed){StopTestPreparation("服务器未确认任务261已接受。");return;}
                    ConfirmPreparation("任务261接受已保存");
                    if(!task.CanFinish||!task.ObjectiveMet){StopTestPreparation("原任务目标尚未满足："+task.FinishCode);return;}
                    QueuePreparation(PreparationStep.StoryFinish,"完成原任务261",TryFinishStarter261);return;
                case PreparationStep.StoryFinish:
                    if(!task.Completed){StopTestPreparation("服务器未确认任务261完成。");return;}
                    ConfirmPreparation("任务261完成与原奖励已保存");ClosePreparationStory();return;
                case PreparationStep.StoryClose:
                    if(state.Level==2){ConfirmPreparation("服务器当前已为2级，跳过升级");WaitPreparationTimer();return;}
                    if(state.Experience<10){StopTestPreparation("服务器当前经验不足10，未提交升级。");return;}
                    _preparationStep=PreparationStep.Level;_preparationText="等待原622后的真实84等级确认";_preparationDeadline=checked(_milliseconds()+20_000);
                    _preparationAnnouncementSequence=_systemAnnouncementSequence;
                    if(!TryRequestManualLevelUp())StopTestPreparation("原622未发出；后续停止。");return;
            }
        }
        var combat=CombatPractice;
        if(!_preparationCombatReceived && combat.State==MobileCombatPracticeLoadState.Loading)return;
        if(!_preparationCombatReceived||!_preparationCombatAccepted||combat.State!=MobileCombatPracticeLoadState.Ready||_preparationCombatReply is not {Enabled:true,Saved:true,Code:""} lesson||!ReferenceEquals(combat.Lesson,lesson))
        {StopTestPreparation("技能服务未确认保存："+combat.Error);return;}
        if(_preparationStep==PreparationStep.PracticeState){ConfirmPreparation("服务器成长/技能状态已确认");NextPreparationSkill(lesson);return;}
        int skill=_preparationSkills[_preparationSkillIndex];
        if(_preparationStep==PreparationStep.SkillOpen)
        {
            if(!lesson.CanLearn||(lesson.OfferedSkillId??35)!=skill){StopTestPreparation("服务器尚未允许学习"+PreparationSkillName(skill)+"，后续停止。");return;}
            QueuePreparation(PreparationStep.SkillLearn,"等待保存"+PreparationSkillName(skill)+"1级",()=>TryLearnCombatPractice(skill));return;
        }
        if(_preparationStep==PreparationStep.SkillLearn)
        {
            if(!lesson.Learned.Any(s=>s.Id==skill&&s.BaseLevel==1&&s.EffectiveLevel==1)){StopTestPreparation("未收到技能保存确认："+PreparationSkillName(skill));return;}
            ConfirmPreparation(PreparationSkillName(skill)+"1级已保存");_preparationSkillIndex++;NextPreparationSkill(lesson);
        }
    }
    private void ObserveTestPreparationCombat(string request,ushort opcode,bool accepted,OrdinaryCombatState? state)
    {
        if(_preparationStatus!=MobileTestPreparationStatus.Running||request!=_preparationRequest)return;
        ushort expected=_preparationStep switch{PreparationStep.PracticeState=>OrdinaryCombatOp.StateRequest,PreparationStep.SkillOpen=>OrdinaryCombatOp.Open,PreparationStep.SkillLearn=>OrdinaryCombatOp.Learn,_=>0};
        if(expected==0||opcode!=expected){StopTestPreparation("技能回复类型不匹配，后续停止。");return;}
        _preparationCombatReceived=true;_preparationCombatAccepted=accepted;_preparationCombatReply=state;
    }
    private void ClosePreparationStory()=>QueuePreparation(PreparationStep.StoryClose,"关闭原任务交互后再升级",TryCloseStarter261);
    private void WaitPreparationTimer()
    {
        // NEW presentation wait: original timer is1000ms. The next actual query still owns final admission.
        // A rejection (including a still-reserved timer) stops; it never retries a write or invents timer completion.
        _preparationStep=PreparationStep.Timer;_preparationText="等待原成长回调（随后由服务器确认）";
        _preparationTimer=checked(_milliseconds()+1100);_preparationDeadline=checked(_milliseconds()+20_000);_preparationRequest="";
    }
    private void NextPreparationSkill(OrdinaryCombatState lesson)
    {
        while(_preparationSkillIndex<_preparationSkills.Length)
        {
            int skill=_preparationSkills[_preparationSkillIndex];
            if(lesson.Learned.Any(s=>s.Id==skill&&s.BaseLevel==1&&s.EffectiveLevel==1))
            {ConfirmPreparation(PreparationSkillName(skill)+"1级已存在，跳过学习");_preparationSkillIndex++;continue;}
            QueuePreparation(PreparationStep.SkillOpen,"取得"+PreparationSkillName(skill)+"教学确认",()=>TryOpenCombatPractice(skill));return;
        }
        _preparationStatus=MobileTestPreparationStatus.Completed;_preparationStep=PreparationStep.None;
        _preparationText="当前2级与已开放技能准备完成";_preparationRequest="";
    }
    private static string PreparationSkillName(int skill)=>skill switch{35=>"罗汉拳",36=>"迦叶腿",38=>"韦陀拳",39=>"文殊出云腿",41=>"大须弥掌",46=>"伏虎气功",_=>throw new InvalidDataException("preparation_skill_domain")};
}
