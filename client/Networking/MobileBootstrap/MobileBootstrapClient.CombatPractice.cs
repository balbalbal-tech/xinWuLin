using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileCombatPracticeLoadState { Unknown,Loading,Ready,Error }
public enum MobileCombatPracticeEventKind { Cast,Hurt,Death,Chant,Channel,ChantCancelled,Stop }
public sealed record MobileCombatPracticeSnapshot(MobileCombatPracticeLoadState State,OrdinaryCombatState? Lesson,string Error);
public sealed record MobileCombatPracticeEvent(long Sequence,MobileCombatPracticeEventKind Kind,long ScopeEpoch,ObjGuid CasterGuid,New_OrdinaryObject Target,object TargetCreation,uint SkillId,long Damage,long FinalHp,Vector3f? CastDirection=null,Vector3f? CastPosition=null,uint CastSerial=0,ulong CastInstance=0,long ImpactOrdinal=0)
{
    // Actual176 field; zero means unavailable, never inferred from damage.
    public int AttackResult { get; init; }
    public int TargetRefreshCount { get; init; }
    public bool IsCanceled { get; init; }
    public int InterruptBy { get; init; }
    public object? CasterCreation { get; init; }
}
public sealed record MobileCombatRetaliationEvent(long Sequence,long ScopeEpoch,New_OrdinaryObject Attacker,object AttackerCreation,object AttackerDeath,ObjGuid HeroGuid,object HeroCreation,long Damage,long FinalHp,uint SkillId)
{ public object? HeroDeathIdentity { get; init; } }
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatPractice {get;}
    public bool EnableCombatDensity {get;}
    public bool EnableCombatSecond {get;}
    public bool EnableCombatDaxumi {get;}
    private bool _combatDaxumiAccepted;
    public bool CanUseCombatDaxumi=>CanUseCombatWeituo&&EnableCombatDaxumi&&_combatDaxumiAccepted;
    public bool EnableCombatWeituo {get;}
    private bool _combatWeituoAccepted;
    public bool CanUseCombatWeituo=>CanUseCombatPractice&&EnableCombatWeituo&&_combatWeituoAccepted;
    public bool EnableCombatWenshu {get;}
    private bool _combatWenshuAccepted;
    public bool CanUseCombatWenshu=>CanUseCombatPractice&&EnableCombatWenshu&&_combatWenshuAccepted;
    private readonly Queue<(OrdinaryCombatMissileImpact Item,New_OrdinaryObject Target,object Creation)> _combatMissileImpacts=[];
    private long _combatImpactOrdinal;
    private bool _combatImpactTerminal,_combatWenshuCastConfirmed;
    public bool EnableCombatFuhu {get;}
    private bool _combatFuhuAccepted;
    public bool EnableCombatField {get;}
    public bool EnableCombatRetaliation {get;}
    private bool _combatRetaliationAccepted;
    private readonly List<MobileCombatRetaliationEvent> _combatRetaliationEvents=[];
    public bool CanUseCombatRetaliation=>CanUseCombatPractice&&EnableCombatRetaliation&&_combatRetaliationAccepted;
    public IReadOnlyList<MobileCombatRetaliationEvent> CombatRetaliationEvents=>_combatRetaliationEvents.AsReadOnly();
    private bool _combatFieldAccepted;
    private bool _combatSecondAccepted;
    private int _combatPendingRoot;
    private uint _combatPendingDisplay;
    private bool _combatDensityAccepted;
    private readonly Dictionary<uint,(New_OrdinaryObject Target,long Generation)> _combatRebuildTargets=[];
    private bool _combatPracticeAccepted,_combatSending;
    private string? _combatPending;
    private ushort _combatOpcode;
    private OrdinaryCombatState? _combatLesson;
    private MobileCombatPracticeLoadState _combatState;
    private string _combatError="";
    private uint _combatSerial,_combatPendingSerial,_combatSpeedEpoch;
    private bool _combatHasSpeed;
    private long _combatRequestedAt,_combatEventSequence;
    private ulong _combatInstance;
    private New_OrdinaryObject? _combatTarget;
    private readonly List<MobileCombatPracticeEvent> _combatEvents=[];
    private CancellationTokenSource _combatCancellation=new();
    public bool CanUseCombatPractice=>EnableCombatPractice&&_combatPracticeAccepted&&EnableStarter261&&_starter261Accepted&&WorldOwnerCurrent&&Connection.Connected&&Phase==MobileBootstrapPhase.InMap;
    public bool CanUseCombatFuhu=>CanUseCombatPractice&&EnableCombatFuhu&&_combatFuhuAccepted;
    public bool CanUseCombatSecond=>CanUseCombatPractice&&EnableCombatSecond&&_combatSecondAccepted;
    public MobileCombatPracticeSnapshot CombatPractice=>new(_combatState,_combatLesson,_combatError);
    public bool HasPendingCombatPracticeRequest=>_combatPending is not null;
    public IReadOnlyList<MobileCombatPracticeEvent> CombatPracticeEvents=>_combatEvents.AsReadOnly();
    public bool TryRequestCombatPracticeState()=>SubmitCombatPractice(OrdinaryCombatOp.StateRequest,new EmptyRequest());
    public bool TryOpenCombatPractice()=>TryOpenCombatPractice(35);
    public bool TryOpenCombatPractice(int skillId)=>CanMutateLivingHero&&AdmitCombatSkill(skillId)&&_combatLesson is {} s&&SubmitCombatPractice(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skillId==35?null:skillId,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision});
    public bool TryLearnCombatPractice()=>TryLearnCombatPractice(35);
    public bool TryLearnCombatPractice(int skillId)=>CanMutateLivingHero&&AdmitCombatSkill(skillId)&&_combatLesson is {CanLearn:true,LearningToken.Length:>0} s&&(s.OfferedSkillId??35)==skillId&&SubmitCombatPractice(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{LessonSkillId=skillId==35?null:skillId,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    private bool AdmitCombatSkill(int skillId)=>skillId==35||!EnableEquipmentCombat&&(skillId==36&&CanUseCombatSecond||skillId==46&&CanUseCombatFuhu||skillId==39&&CanUseCombatWenshu||skillId==38&&CanUseCombatWeituo||skillId==41&&CanUseCombatDaxumi);
    private bool OwnsCombatSkill(int skillId)=>CanMutateLivingHero&&AdmitCombatSkill(skillId)&&_combatLesson?.Learned.Any(s=>s.Id==skillId&&s.BaseLevel==1&&s.EffectiveLevel==1)==true;
    public bool TrySupplyCombatPractice()=>CanMutateLivingHero&&_combatLesson is {CanSupply:true,LearningToken.Length:>0} s&&SubmitCombatPractice(OrdinaryCombatOp.Supply,new OrdinaryCombatSupplyRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    private bool IsCombatPracticeTarget(ObjGuid guid)=>guid.TypeId==10&&guid.ServerId==0&&(EnableGsNpcHealthV2?IsConfiguredBasicTarget(guid):MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,guid.Uid,EnableCombatDensity&&_combatDensityAccepted,EnableCombatField&&_combatFieldAccepted));
    public bool CanRebuildCombatPractice(New_OrdinaryObject target)=>CanMutateLivingHero&&CanUseCombatPractice&&_combatState==MobileCombatPracticeLoadState.Ready&&_combatPending is null&&_combatPendingSerial==0&&_combatLesson is {Enabled:true,Saved:true,Learned.Count:>0,Combat.PendingCastId:""}&&EnteredMap?.InstanceGuid.MapId==8&&IsCombatPracticeTarget(target.Guid)&&_combatRebuildTargets.TryGetValue(target.Guid.Uid,out var bound)&&ReferenceEquals(target,bound.Target)&&OrdinaryScope is {} scope&&scope.Current(target)&&target.Snapshot().Body.Unit.IsDead;
    public bool TryRebuildCombatPractice(New_OrdinaryObject target)=>CanRebuildCombatPractice(target)&&_combatLesson is {} s&&SubmitCombatPractice(OrdinaryCombatOp.Rebuild,new OrdinaryCombatRebuildRequest{Generation=s.Generation,MovementSession=s.MovementSession,TargetUid=EnableCombatDensity&&_combatDensityAccepted?target.Guid.Uid:null,TargetCreationGeneration=_combatRebuildTargets[target.Guid.Uid].Generation});
    private void BindCombatRebuildTarget(OrdinaryCombatState? state)
    {
        _combatRebuildTargets.Clear();
        if(state is null||EnteredMap?.InstanceGuid.MapId!=8||OrdinaryScope is not {} scope)return;
        if(EnableGsNpcHealthV2||EnableCombatDensity&&_combatDensityAccepted)
        {
            if(state.Targets is not null)foreach(var item in state.Targets)Bind(item.TargetUid,item.CreationGeneration);
        }
        else if(state.TargetCreationGeneration is >0)Bind(28732,state.TargetCreationGeneration.Value);
        void Bind(uint uid,long generation){if(scope.Registry.FindController(ObjGuid.Create(uid,10)) is {} target&&scope.Current(target))_combatRebuildTargets.Add(uid,(target,generation));}
    }
    private bool SubmitCombatPractice(ushort opcode,Versioned value)
    {
        if(!CanUseCombatPractice||_combatPending is not null)return false;
        _combatSending=true;
        try{_combatPending=SendControl(opcode,value);_combatOpcode=opcode;_combatState=MobileCombatPracticeLoadState.Loading;_combatError="";return true;}
        finally{_combatSending=false;}
    }
    private static bool IsCombatPracticeRequest(ushort opcode)=>opcode is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or OrdinaryCombatOp.Supply or OrdinaryCombatOp.Rebuild;
    private bool AdmitCombatPracticeControl(ushort opcode,Versioned value)=>_combatSending&&CanUseCombatPractice&&(opcode switch{OrdinaryCombatOp.StateRequest=>value is EmptyRequest,OrdinaryCombatOp.Open=>value is OrdinaryCombatOpenRequest and not OrdinaryCombatLearnRequest and not OrdinaryCombatSupplyRequest,OrdinaryCombatOp.Learn=>value is OrdinaryCombatLearnRequest,OrdinaryCombatOp.Supply=>value is OrdinaryCombatSupplyRequest,OrdinaryCombatOp.Rebuild=>value is OrdinaryCombatRebuildRequest,_=>false});
    private Versioned PrepareCombatPracticeAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.CombatPractice&&!EnableCombatPractice)throw new InvalidOperationException("mobile_combat_not_enabled");_combatPracticeAccepted=false;_combatDensityAccepted=false;_combatSecondAccepted=false;_combatFuhuAccepted=false;_combatFuhuTimingAccepted=false;_combatLuohanTimingAccepted=false;_combatJiayeTimingAccepted=false;_combatBasicAttackAccepted=false;_combatWenshuAccepted=false;_combatWeituoAccepted=false;_combatDaxumiAccepted=false;_combatFieldAccepted=false;_combatRetaliationAccepted=false;_combatReviveAccepted=false;_combatRemoteLifeAccepted=false;if(a.CombatRemoteLife&&!EnableCombatRemoteLife)throw new InvalidOperationException("mobile_combat_remote_life_not_enabled");if(a.CombatRevive&&!EnableCombatRevive)throw new InvalidOperationException("mobile_combat_revive_not_enabled");if(a.CombatRetaliation&&!EnableCombatRetaliation)throw new InvalidOperationException("mobile_combat_retaliation_not_enabled");if(a.CombatField&&!EnableCombatField)throw new InvalidOperationException("mobile_combat_field_not_enabled");if(a.CombatDaxumi&&!EnableCombatDaxumi)throw new InvalidOperationException("mobile_combat_daxumi_not_enabled");if(a.CombatWeituo&&!EnableCombatWeituo)throw new InvalidOperationException("mobile_combat_weituo_not_enabled");if(a.CombatWenshu&&!EnableCombatWenshu)throw new InvalidOperationException("mobile_combat_wenshu_not_enabled");if(a.CombatBasicAttack&&!EnableCombatBasicAttack)throw new InvalidOperationException("mobile_combat_basic_attack_not_enabled");if(a.CombatJiayeTiming&&!EnableCombatJiayeTiming)throw new InvalidOperationException("mobile_combat_jiaye_timing_not_enabled");if(a.CombatLuohanTiming&&!EnableCombatLuohanTiming)throw new InvalidOperationException("mobile_combat_luohan_timing_not_enabled");if(a.CombatFuhuTiming&&!EnableCombatFuhuTiming)throw new InvalidOperationException("mobile_combat_fuhu_timing_not_enabled");if(a.CombatFuhu&&!EnableCombatFuhu)throw new InvalidOperationException("mobile_combat_fuhu_not_enabled");if(a.CombatSecond&&!EnableCombatSecond)throw new InvalidOperationException("mobile_combat_second_not_enabled");if(a.CombatDensity&&!EnableCombatDensity)throw new InvalidOperationException("mobile_combat_density_not_enabled");if(a.GsNpcHealthVersion!=0&&a.GsNpcHealthVersion!=(EnableGsNpcHealthV2?2:0))throw new InvalidOperationException("mobile_gs_npc_health_request");_gsNpcHealthDomain=null;return a with{GsNpcHealthVersion=EnableGsNpcHealthV2?2:0,CombatPractice=EnableCombatPractice,CombatDensity=EnableCombatDensity,CombatSecond=EnableCombatSecond,CombatFuhu=EnableCombatFuhu,CombatFuhuTiming=EnableCombatFuhuTiming,CombatLuohanTiming=EnableCombatLuohanTiming,CombatJiayeTiming=EnableCombatJiayeTiming,CombatBasicAttack=EnableCombatBasicAttack,CombatWenshu=EnableCombatWenshu,CombatWeituo=EnableCombatWeituo,CombatDaxumi=EnableCombatDaxumi,CombatField=EnableCombatField,CombatRetaliation=EnableCombatRetaliation,CombatRevive=EnableCombatRevive,CombatRemoteLife=EnableCombatRemoteLife};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.CombatPractice&&!EnableCombatPractice)throw new InvalidOperationException("mobile_combat_not_enabled");_combatPracticeAccepted=false;_combatDensityAccepted=false;_combatSecondAccepted=false;_combatFuhuAccepted=false;_combatFuhuTimingAccepted=false;_combatLuohanTimingAccepted=false;_combatJiayeTimingAccepted=false;_combatBasicAttackAccepted=false;_combatWenshuAccepted=false;_combatWeituoAccepted=false;_combatDaxumiAccepted=false;_combatFieldAccepted=false;_combatRetaliationAccepted=false;_combatReviveAccepted=false;_combatRemoteLifeAccepted=false;if(r.CombatRemoteLife&&!EnableCombatRemoteLife)throw new InvalidOperationException("mobile_combat_remote_life_not_enabled");if(r.CombatRevive&&!EnableCombatRevive)throw new InvalidOperationException("mobile_combat_revive_not_enabled");if(r.CombatRetaliation&&!EnableCombatRetaliation)throw new InvalidOperationException("mobile_combat_retaliation_not_enabled");if(r.CombatField&&!EnableCombatField)throw new InvalidOperationException("mobile_combat_field_not_enabled");if(r.CombatDaxumi&&!EnableCombatDaxumi)throw new InvalidOperationException("mobile_combat_daxumi_not_enabled");if(r.CombatWeituo&&!EnableCombatWeituo)throw new InvalidOperationException("mobile_combat_weituo_not_enabled");if(r.CombatWenshu&&!EnableCombatWenshu)throw new InvalidOperationException("mobile_combat_wenshu_not_enabled");if(r.CombatBasicAttack&&!EnableCombatBasicAttack)throw new InvalidOperationException("mobile_combat_basic_attack_not_enabled");if(r.CombatJiayeTiming&&!EnableCombatJiayeTiming)throw new InvalidOperationException("mobile_combat_jiaye_timing_not_enabled");if(r.CombatLuohanTiming&&!EnableCombatLuohanTiming)throw new InvalidOperationException("mobile_combat_luohan_timing_not_enabled");if(r.CombatFuhuTiming&&!EnableCombatFuhuTiming)throw new InvalidOperationException("mobile_combat_fuhu_timing_not_enabled");if(r.CombatFuhu&&!EnableCombatFuhu)throw new InvalidOperationException("mobile_combat_fuhu_not_enabled");if(r.CombatSecond&&!EnableCombatSecond)throw new InvalidOperationException("mobile_combat_second_not_enabled");if(r.CombatDensity&&!EnableCombatDensity)throw new InvalidOperationException("mobile_combat_density_not_enabled");if(r.GsNpcHealthVersion!=0&&r.GsNpcHealthVersion!=(EnableGsNpcHealthV2?2:0))throw new InvalidOperationException("mobile_gs_npc_health_request");_gsNpcHealthDomain=null;return r with{GsNpcHealthVersion=EnableGsNpcHealthV2?2:0,CombatPractice=EnableCombatPractice,CombatDensity=EnableCombatDensity,CombatSecond=EnableCombatSecond,CombatFuhu=EnableCombatFuhu,CombatFuhuTiming=EnableCombatFuhuTiming,CombatLuohanTiming=EnableCombatLuohanTiming,CombatJiayeTiming=EnableCombatJiayeTiming,CombatBasicAttack=EnableCombatBasicAttack,CombatWenshu=EnableCombatWenshu,CombatWeituo=EnableCombatWeituo,CombatDaxumi=EnableCombatDaxumi,CombatField=EnableCombatField,CombatRetaliation=EnableCombatRetaliation,CombatRevive=EnableCombatRevive,CombatRemoteLife=EnableCombatRemoteLife};}return value;
    }
    private void ReceiveCombatPracticeControl(Jianxia2.Shared.Packet packet)
    {
        if(!EnableCombatPractice||!_combatPracticeAccepted)throw new InvalidDataException("mobile_combat_capability");
        if(packet.Opcode==OrdinaryCombatOp.Changed)
        {
            var changed=ReadControl<OrdinaryCombatState>(packet);
            if(!CanUseCombatPractice||_combatLesson is not {} previous)return;
            ValidateCombatLesson(changed);
            if(changed.Generation!=previous.Generation||changed.MovementSession!=previous.MovementSession||changed.ActorRevision<previous.ActorRevision||changed.PlayerRevision<previous.PlayerRevision)throw new InvalidDataException("mobile_combat_changed_owner");
            BindCombatRebuildTarget(changed);
            AdmitMissileImpacts(changed);
            ObserveCombatPracticeCooldown(changed);ObserveCombatDaxumiWindow(changed);
            ObserveFuhuTimingTerminal(changed);ObserveLuohanTimingTerminal(changed);ObserveJiayeTimingTerminal(changed);ObserveBasicAttackState(changed);ObserveBasicAttackTerminal(changed);
            _combatLesson=changed with{MissileImpacts=null};
            if(_combatPendingRoot!=1&&_combatPendingSerial!=0&&CanCompletePracticeCastFromState&&changed.Combat is {PendingCastId:""})
            { if(_combatPendingRoot is (38 or 39 or 41)&&_combatMissileImpacts.Count>0)_combatImpactTerminal=true;else{_combatPendingSerial=0;if(_combatInstance==0)_combatTarget=null;} }
            if(_combatPending is null){_combatState=changed.Enabled&&string.IsNullOrEmpty(changed.Code)?MobileCombatPracticeLoadState.Ready:MobileCombatPracticeLoadState.Error;_combatError=changed.Code;}
            return;
        }
        OrdinaryCombatState? state;bool accepted=true;string code="";string id;ushort request;
        if(packet.Opcode==OrdinaryCombatOp.State){var s=ReadControl<OrdinaryCombatState>(packet);state=s;id=s.RequestId;request=OrdinaryCombatOp.StateRequest;accepted=s.Enabled&&string.IsNullOrEmpty(s.Code);code=s.Code;}
        else if(packet.Opcode==OrdinaryCombatOp.Reply){var r=ReadControl<OrdinaryCombatReply>(packet);state=r.State;id=r.RequestId;request=r.RequestOpcode;accepted=r.Accepted;code=r.Code;}
        else throw new InvalidDataException("mobile_combat_control_opcode");
        if(id!=_combatPending)return;
        if(request!=_combatOpcode||!IsCombatPracticeRequest(request))throw new InvalidDataException("mobile_combat_correlation");
        if(!Correlate(id,request))return;
        if(state?.MissileImpacts is not null)throw new InvalidDataException("mobile_combat_authorization_replay");
        if(state is not null)ValidateCombatLesson(state);
        ObserveEquipmentInspection(id,state);
        ObserveTestPreparationCombat(id,request,accepted,state);
        ObserveTestSupplyReply(id,request,accepted,state,code);
        _combatPending=null;ObserveCombatPracticeCooldown(state);ObserveCombatDaxumiWindow(state);ObserveBasicAttackState(state);if(state is not null)ObserveBasicAttackTerminal(state);_combatLesson=state;BindCombatRebuildTarget(state);_combatState=accepted?MobileCombatPracticeLoadState.Ready:MobileCombatPracticeLoadState.Error;_combatError=code;
    }
    private void AdmitMissileImpacts(OrdinaryCombatState state)
    {
        if(state.MissileImpacts is not {} batch)return;
        if(_combatPendingRoot==1){AdmitBasicAttackImpact(state,batch);return;}
        if(_combatPendingRoot is not (38 or 39 or 41)||!OwnsCombatSkill(_combatPendingRoot)||!_combatWenshuCastConfirmed||_combatPendingSerial==0||_combatInstance==0||batch.CastSerial!=_combatPendingSerial||batch.CastInstance!=_combatInstance||batch.Generation!=state.Generation||batch.MovementSession!=state.MovementSession||batch.DisplaySkillId!=_combatPendingDisplay||batch.Items is null||batch.Items.Count<1||batch.Items.Count>(_combatPendingRoot is 38 or 41?9:29)||_combatMissileImpacts.Count!=0||OrdinaryScope is not {} scope)
            throw new InvalidDataException("mobile_combat_impact_batch_owner");
        // Validate the complete batch before installing any authorization. Repeated
        // defender IDs are valid; ordinal, not UID, identifies one actual impact.
        var staged=new List<(OrdinaryCombatMissileImpact Item,New_OrdinaryObject Target,object Creation)>();
        long ordinal=_combatImpactOrdinal;
        foreach(var item in batch.Items)
        {
            if(item is null||item.MissileIdentity<=0||item.ActualFrame<0||item.Ordinal!=checked(ordinal+1)||item.TargetCreationGeneration<=0||item.AttackResult is not (1 or 2)||item.Damage<0||item.FinalHp is <0 or >144||!IsCombatPracticeTarget(ObjGuid.Create(item.TargetUid,10))||!_combatRebuildTargets.TryGetValue(item.TargetUid,out var bound)||bound.Generation!=item.TargetCreationGeneration||!scope.Current(bound.Target))
                throw new InvalidDataException("mobile_combat_impact_batch_target");
            staged.Add((item,bound.Target,bound.Target.CreationIdentity));ordinal=item.Ordinal;
        }
        foreach(var entry in staged)_combatMissileImpacts.Enqueue(entry);
        _combatImpactOrdinal=ordinal;
    }
    private void ValidateCombatLesson(OrdinaryCombatState state)
    {
        ValidateCombatDaxumiWindow(state);ValidateBasicAttackState(state);ValidateEquipmentInspection(state);
        if(EnableEquipmentCombat&&(state.Learned is null||state.Learned.Any(s=>s.Id!=35)||state.Combat is {} projected&&projected.CompatibilityPolicy!=MobileEquipmentCombatLaunchOptions.Policy))
            throw new InvalidDataException("mobile_equipment_combat_only_gs35");
        if(state.Targets is not null)
        {
            if(EnableGsNpcHealthV2)
            {
                if(state.BasicAttack?.ConfiguredPopulationDigest!=MobileConfiguredSpawnCatalog.Digest||state.Targets.Count>MobileConfiguredSpawnCatalog.Population||state.Targets.Any(t=>t is null||t.CreationGeneration<=0||!MobileConfiguredSpawnCatalog.IsMonster(t.TargetUid))||state.Targets.Select(t=>t.TargetUid).Distinct().Count()!=state.Targets.Count||state.TargetCreationGeneration is not null)throw new InvalidDataException("configured_combat_current_roster");
            }
            else if(!EnableCombatDensity||!_combatDensityAccepted||state.Targets.Count>(EnableCombatField&&_combatFieldAccepted?29:3)||state.Targets.Any(t=>t is null||t.CreationGeneration<=0||!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,t.TargetUid,true,EnableCombatField&&_combatFieldAccepted))||state.Targets.Select(t=>t.TargetUid).Distinct().Count()!=state.Targets.Count)throw new InvalidDataException("mobile_combat_density_targets");
            var primary=state.Targets.FirstOrDefault(t=>t.TargetUid==28732);
            if(primary is not null&&state.TargetCreationGeneration!=primary.CreationGeneration)throw new InvalidDataException("mobile_combat_density_primary_generation");
        }
        if(EnableGsNpcHealthV2&&state.Targets is null||state.TargetCreationGeneration is <=0)throw new InvalidDataException("mobile_combat_target_generation");
        if(state.CharacterId!=_selectingCharacter||state.Generation<=0||state.PolicyId!=(EnableEquipmentCombat?MobileEquipmentCombatLaunchOptions.Policy:"new-mobile-l2-practice-gs35-v1")||state.CombatNamespace!="new-mobile-practice/gs35-v1"||state.Learned is null||state.Learned.Count>1+(EnableCombatSecond&&_combatSecondAccepted?1:0)+(EnableCombatFuhu&&_combatFuhuAccepted?1:0)+(EnableCombatWenshu&&_combatWenshuAccepted?1:0)+(EnableCombatWeituo&&_combatWeituoAccepted?1:0)+(EnableCombatDaxumi&&_combatDaxumiAccepted?1:0)||state.Learned.Any(s=>(s.Id!=35&&!(s.Id==36&&EnableCombatSecond&&_combatSecondAccepted)&&!(s.Id==46&&EnableCombatFuhu&&_combatFuhuAccepted)&&!(s.Id==39&&EnableCombatWenshu&&_combatWenshuAccepted)&&!(s.Id==38&&EnableCombatWeituo&&_combatWeituoAccepted)&&!(s.Id==41&&EnableCombatDaxumi&&_combatDaxumiAccepted))||s.BaseLevel!=1||s.EffectiveLevel!=1)||state.Learned.Select(s=>s.Id).Distinct().Count()!=state.Learned.Count||state.Learned.Count>0&&!state.Learned.Any(s=>s.Id==35))throw new InvalidDataException("mobile_combat_state_owner");
        if(state.Learned.Any(s=>s.Id==41)&&!state.Learned.Any(s=>s.Id==38))throw new InvalidDataException("mobile_combat_daxumi_prerequisite");
        if(state.Combat is {} combat&&(combat.CharacterId!=state.CharacterId||combat.Generation!=state.Generation||combat.SkillId!=35||combat.SkillLevel!=1||combat.Gas is not (>=0 and <=10)||combat.MaxGas!=10))throw new InvalidDataException("mobile_combat_resource_owner");
        if((state.Learned.Count>0)!=(state.Combat is not null))throw new InvalidDataException("mobile_combat_learned_owner");
    }
    public bool CanCastCombatPractice(New_OrdinaryObject target)=>CanCastCombatPractice(target,35);
    public bool CanCastCombatPractice(New_OrdinaryObject target,int skillId)=>!EnableGsNpcHealthV2&&!HasPendingBasicAttack&&CanMutateLivingHero&&OwnsCombatSkill(skillId)&&(skillId!=46||MobileFuhuMpRequirement.IsSatisfied(Presentation.CurrentMp))&&(skillId is not (38 or 39 or 41)||_combatLesson?.Combat?.Gas>=2)&&(skillId!=41||CombatDaxumiWindow is {Known:true,RemainingMs:>0})&&CanUseCombatPractice&&CombatPracticeCooldown is {Known:true,RemainingMs:0}&&_combatState==MobileCombatPracticeLoadState.Ready&&_combatLesson is {Enabled:true,Saved:true,Combat.PendingCastId:""}&&_combatPendingSerial==0&&_combatHasSpeed&&EnteredMap?.InstanceGuid.MapId==8&&RepeatedPath is {Motion.Moving:false}&&_movementTail.IsCompletedSuccessfully&&OrdinaryScope is {} scope&&scope.Current(target)&&IsCombatPracticeTarget(target.Guid)&&!target.Snapshot().Body.Unit.IsDead;
    public bool TryCastCombatPractice(New_OrdinaryObject target)=>TryCastCombatPractice(target,35);
    public bool TryCastCombatPractice(New_OrdinaryObject target,int skillId)
    {
        if(!CanCastCombatPractice(target,skillId)||_combatSerial==uint.MaxValue)return false;
        var motion=RepeatedPath!.Motion;var position=target.Snapshot().Body.Locatable.Position;
        var direction=motion.Direction;
        if(MobileTargetCastDirection.Applies(skillId)&&!MobileTargetCastDirection.TryResolve(motion.Position,position,direction,out direction))return false;
        var serial=++_combatSerial;uint display=skillId switch{35=>11069u,36=>11070u,46=>11046u,39=>11073u,38=>11072u,41=>11075u,_=>throw new InvalidOperationException("mobile_combat_skill_domain")};
        var packet=MobileWorldCodec.EncodeSpellCastRequest(new(checked((int)display),serial,target.Guid,position,_combatSpeedEpoch,motion.Position,direction));
        ClearFuhuTiming();ClearLuohanTiming();ClearJiayeTiming();ClearBasicAttackRoot();
        _combatMissileImpacts.Clear();_combatImpactOrdinal=0;_combatImpactTerminal=false;_combatWenshuCastConfirmed=false;
        _combatPendingRoot=skillId;_combatPendingDisplay=display;_combatTarget=target;_combatPendingSerial=serial;_combatInstance=0;_combatRequestedAt=_milliseconds();
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_combatCancellation.Token);return true;
    }
    private void TickCombatPractice()
    {
        if(_combatPendingSerial!=0&&_milliseconds()-_combatRequestedAt>=5000)
        {
            // Timeout is a local warning, never proof of cancellation. Keep the
            // serial/target/instance fence:176 has no SN and may still arrive.
            _combatState=MobileCombatPracticeLoadState.Error;_combatError="combat_response_waiting_for_completion";
        }
    }
    private New_OrdinaryObject RequireCombatTarget(ObjGuid target)
    {
        if(!CanUseCombatPractice||OrdinaryScope is not {} scope||_combatTarget is not {} current||current.Guid!=target||!scope.Current(current))throw new InvalidDataException("mobile_combat_target_owner");return current;
    }
    private void AddCombatEvent(MobileCombatPracticeEventKind kind,New_OrdinaryObject target,long damage,long hp,Vector3f? direction=null,Vector3f? position=null,long impactOrdinal=0,int attackResult=0)
    {
        if(_combatEvents.Count==128)_combatEvents.RemoveAt(0);
        _combatEvents.Add(new(checked(++_combatEventSequence),kind,ScopeEpoch,HeroGuid,target,target.CreationIdentity,_combatPendingDisplay,damage,hp,direction,position,_combatPendingSerial,_combatInstance,impactOrdinal){AttackResult=attackResult,TargetRefreshCount=target.RefreshCount});
    }
    private void ReceiveCombatPracticeWorld(MobilePacket packet)
    {
        if(!CanUseCombatPractice)throw new InvalidDataException("mobile_combat_world_scope");
        if(packet.Opcode is 193 or 194)
        {
            if(_combatPendingRoot==1) { if(!CanUseCombatBasicAttack)throw new InvalidDataException("mobile_basic_attack_capability"); }
            else if(_combatPendingRoot==35) { if(!CanUseCombatLuohanTiming)throw new InvalidDataException("mobile_combat_luohan_timing_capability"); }
            else if(_combatPendingRoot==36) { if(!CanUseCombatJiayeTiming)throw new InvalidDataException("mobile_combat_jiaye_timing_capability"); }
            else if(!CanUseCombatFuhuTiming)throw new InvalidDataException("mobile_combat_fuhu_timing_capability");
        }
        if(ConsumeDeadCombatFrame(packet))return;
        if((packet.Opcode is 193 or 194 or 195)&&_combatPendingRoot==1){ReceiveBasicAttackStage(packet);return;}
        if((packet.Opcode is 193 or 194 or 195)&&_combatPendingRoot==35&&CanUseCombatLuohanTiming){ReceiveLuohanTimingStage(packet);return;}
        if((packet.Opcode is 193 or 194 or 195)&&_combatPendingRoot==36&&CanUseCombatJiayeTiming){ReceiveJiayeTimingStage(packet);return;}
        if((packet.Opcode is 193 or 194)||packet.Opcode==195&&_combatPendingRoot==46&&CanUseCombatFuhuTiming){ReceiveFuhuTimingStage(packet);return;}
        if(packet.Opcode==188){var r=MobileWorldCodec.DecodeSpellCastResponse(packet);if(ConsumeBasicAttackRejection(r)||ConsumePracticeCastReply(r))return;if(r.SpellSerial!=_combatPendingSerial||r.Error!=0||r.InstanceId==0||(_combatPendingRoot==1&&CanUseCombatBasicAttack||_combatPendingRoot==46&&CanUseCombatFuhuTiming||_combatPendingRoot==35&&CanUseCombatLuohanTiming||_combatPendingRoot==36&&CanUseCombatJiayeTiming)&&_combatInstance!=0)throw new InvalidDataException("mobile_combat_cast_response");_combatInstance=r.InstanceId;CaptureAcceptedPracticeStop();return;}
        if(packet.Opcode==195){var s=MobileWorldCodec.DecodeSpellStage(packet);var target=RequireCombatTarget(s.Target);if(s.Caster!=HeroGuid||s.SpellId!=_combatPendingDisplay||!OwnsCombatSkill(_combatPendingRoot)||s.Level!=1||s.SpellSerial!=_combatPendingSerial||s.InstanceId!=_combatInstance)throw new InvalidDataException("mobile_combat_stage_owner");if(_combatPendingRoot is 38 or 39 or 41){if(_combatPendingSerial==0||_combatInstance==0)throw new InvalidDataException("mobile_combat_root_not_confirmed");if(_combatWenshuCastConfirmed)throw new InvalidDataException("mobile_combat_duplicate_root_stage");_combatWenshuCastConfirmed=true;}AddCombatEvent(MobileCombatPracticeEventKind.Cast,target,0,target.Snapshot().Body.Values64[3],s.Direction,s.Position);return;}
        var hurt=MobileWorldCodec.DecodeUnitHurt(packet);
        if(hurt.Target==HeroGuid)
        {
            if(!CanUseCombatRetaliation||EnteredMap?.InstanceGuid.MapId!=8||OrdinaryScope is not {} retaliationScope||!IsCombatPracticeTarget(hurt.Attacker)||retaliationScope.Registry.FindController(hurt.Attacker) is not {} attacker||!retaliationScope.Current(attacker)||attacker.Snapshot().Body.Unit.IsDead||Presentation.Hero is not {} hero||Presentation.CurrentMaxHp is not {} maxHp||hurt.SpellId!=0||hurt.AttackResult is not (1 or 2)||hurt.Damage<0||hurt.Damage>maxHp||hurt.FinalHp<(EnableCombatRevive&&_combatReviveAccepted?0:1)||hurt.FinalHp>maxHp)throw new InvalidDataException("mobile_combat_retaliation_owner");
            RecordMobileRetaliation(new(checked(++_combatEventSequence),ScopeEpoch,attacker,attacker.CreationIdentity,attacker.DeathIdentity,HeroGuid,hero,hurt.Damage,hurt.FinalHp,hurt.SpellId));
            return;
        }
        if(_combatPendingRoot==1){ReceiveBasicAttackHurt(hurt);return;}
        if(_combatPendingRoot is 38 or 39 or 41)
        {
            if(!OwnsCombatSkill(_combatPendingRoot)||_combatMissileImpacts.Count==0||OrdinaryScope is not {} impactScope)throw new InvalidDataException("mobile_combat_impact_authorization_missing");
            var next=_combatMissileImpacts.Peek();var item=next.Item;
            if(!impactScope.Current(next.Target)||!ReferenceEquals(next.Creation,next.Target.CreationIdentity)||hurt.Target!=next.Target.Guid||hurt.Attacker!=HeroGuid||hurt.SpellId!=_combatPendingDisplay||hurt.Damage!=item.Damage||hurt.FinalHp!=item.FinalHp||hurt.AttackResult!=item.AttackResult)throw new InvalidDataException("mobile_combat_impact_authorization_mismatch");
            AddCombatEvent(MobileCombatPracticeEventKind.Hurt,next.Target,hurt.Damage,hurt.FinalHp,impactOrdinal:item.Ordinal,attackResult:hurt.AttackResult);
            _combatMissileImpacts.Dequeue();
            if(_combatMissileImpacts.Count==0&&_combatImpactTerminal){_combatPendingSerial=0;_combatImpactTerminal=false;}
            return;
        }
        var actor=RequireCombatTarget(hurt.Target);if(hurt.Attacker!=HeroGuid||hurt.SpellId!=_combatPendingDisplay||!OwnsCombatSkill(_combatPendingRoot)||hurt.AttackResult is not (1 or 2)||hurt.Damage<0||hurt.FinalHp<0||hurt.FinalHp>144||_combatInstance==0)throw new InvalidDataException("mobile_combat_hurt_domain");
        if(_combatPendingRoot==46&&CanUseCombatFuhuTiming&&_fuhuTimingStage!=3)throw new InvalidDataException("mobile_combat_fuhu_hurt_before_cast");
        if(_combatPendingRoot==35&&CanUseCombatLuohanTiming)
        { if(_luohanTimingStage!=3)throw new InvalidDataException("mobile_combat_luohan_hurt_before_cast");_luohanTimingReceivedHurt=true; }
        if(_combatPendingRoot==36&&CanUseCombatJiayeTiming)
        { if(_jiayeTimingStage!=3)throw new InvalidDataException("mobile_combat_jiaye_hurt_before_cast");_jiayeTimingReceivedHurt=true; }
        AddCombatEvent(MobileCombatPracticeEventKind.Hurt,actor,hurt.Damage,hurt.FinalHp,attackResult:hurt.AttackResult);
    }
    private void ObserveCombatDeath(ObjGuid target)
    {if(EnableCombatPractice&&_combatPracticeAccepted&&_combatTarget is {} current&&current.Guid==target&&OrdinaryScope is {} scope&&scope.Current(current))AddCombatEvent(MobileCombatPracticeEventKind.Death,current,0,current.Snapshot().Body.Values64[3]);}
    private void RetireCombatPractice()
    {
        ClearPracticeStopRoot();DismissEquipmentInspection();ClearCombatPracticeCooldown();ClearCombatDaxumiWindow();ClearFuhuTiming();ClearLuohanTiming();ClearJiayeTiming();RetireBasicAttack();
        if(_combatPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _combatCancellation.Cancel();_combatCancellation.Dispose();_combatCancellation=new();_combatPending=null;_combatLesson=null;_combatTarget=null;_combatRebuildTargets.Clear();_combatPendingSerial=0;_combatInstance=0;_combatPendingRoot=0;_combatPendingDisplay=0;_combatHasSpeed=false;_combatEvents.Clear();_combatRetaliationEvents.Clear();RetireLethalRetaliation();_combatMissileImpacts.Clear();_combatImpactOrdinal=0;_combatImpactTerminal=false;_combatWenshuCastConfirmed=false;_combatState=MobileCombatPracticeLoadState.Unknown;_combatError="";
    }
}
