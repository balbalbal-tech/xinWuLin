using Jianxia2.Shared;
using LegacyPacket=Jianxia2.Shared.Packet;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public bool CanUseCombatDaxumi=>CanUseCombatWeituo&&EnableCombatDaxumi&&_combatDaxumiAccepted;
    public bool CanUseCombatWeituo=>CanUseCombatPractice&&EnableCombatWeituo&&_combatWeituoAccepted;
    public bool CanUseCombatWenshu=>CanUseCombatPractice&&EnableCombatWenshu&&_combatWenshuAccepted;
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
    private bool SubmitCombatPractice(ushort opcode,Versioned value)
    {
        if(!CanUseCombatPractice||_combatPending is not null)return false;
        _combatSending=true;
        try{_combatPending=SendControl(opcode,value);_combatOpcode=opcode;_combatState=MobileCombatPracticeLoadState.Loading;_combatError="";return true;}
        finally{_combatSending=false;}
    }
    private static bool IsCombatPracticeRequest(ushort opcode)=>opcode is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or OrdinaryCombatOp.Supply or OrdinaryCombatOp.Rebuild;
    private bool AdmitCombatPracticeControl(ushort opcode,Versioned value)=>_combatSending&&CanUseCombatPractice&&(opcode switch{OrdinaryCombatOp.StateRequest=>value is EmptyRequest,OrdinaryCombatOp.Open=>value is OrdinaryCombatOpenRequest and not OrdinaryCombatLearnRequest and not OrdinaryCombatSupplyRequest,OrdinaryCombatOp.Learn=>value is OrdinaryCombatLearnRequest,OrdinaryCombatOp.Supply=>value is OrdinaryCombatSupplyRequest,OrdinaryCombatOp.Rebuild=>value is OrdinaryCombatRebuildRequest,_=>false});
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
    private T ReadControl<T>(LegacyPacket packet) where T : Versioned
    {
        ControlDecodeCount++;
        var value = EnableSourceWorld && typeof(T) == typeof(AuthResult)
            ? SourceNpcRoster.Decode<T>(packet.Payload) : packet.Json<T>();
        if (value.Version != 1 || !ValidRequestId(value.RequestId)) throw new InvalidDataException("mobile_control_metadata_invalid");
        return value;
    }
    private static bool ValidRequestId(string? id) => id is not null && id.Length <= 64 &&
        id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.');
    private bool Correlate(string id, ushort expected)
    {
        if (!_pending.TryGetValue(id, out ushort actual) || actual != expected) return false;
        _pending.Remove(id); _controlDeadline.Complete(id); return true;
    }
}
