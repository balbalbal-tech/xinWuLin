using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileCombatPracticeLoadState { Unknown,Loading,Ready,Error }
public enum MobileCombatPracticeEventKind { Cast,Hurt,Death }
public sealed record MobileCombatPracticeSnapshot(MobileCombatPracticeLoadState State,OrdinaryCombatState? Lesson,string Error);
public sealed record MobileCombatPracticeEvent(long Sequence,MobileCombatPracticeEventKind Kind,long ScopeEpoch,ObjGuid CasterGuid,New_OrdinaryObject Target,object TargetCreation,uint SkillId,long Damage,long FinalHp,Vector3f? CastDirection=null,Vector3f? CastPosition=null);
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatPractice {get;}
    public bool EnableCombatDensity {get;}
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
    public MobileCombatPracticeSnapshot CombatPractice=>new(_combatState,_combatLesson,_combatError);
    public IReadOnlyList<MobileCombatPracticeEvent> CombatPracticeEvents=>_combatEvents.AsReadOnly();
    public bool TryRequestCombatPracticeState()=>SubmitCombatPractice(OrdinaryCombatOp.StateRequest,new EmptyRequest());
    public bool TryOpenCombatPractice()=>_combatLesson is {} s&&SubmitCombatPractice(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision});
    public bool TryLearnCombatPractice()=>_combatLesson is {CanLearn:true,LearningToken.Length:>0} s&&SubmitCombatPractice(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    public bool TrySupplyCombatPractice()=>_combatLesson is {CanSupply:true,LearningToken.Length:>0} s&&SubmitCombatPractice(OrdinaryCombatOp.Supply,new OrdinaryCombatSupplyRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    private bool IsCombatPracticeTarget(ObjGuid guid)=>guid.TypeId==10&&guid.ServerId==0&&MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,guid.Uid,EnableCombatDensity&&_combatDensityAccepted);
    public bool CanRebuildCombatPractice(New_OrdinaryObject target)=>CanUseCombatPractice&&_combatState==MobileCombatPracticeLoadState.Ready&&_combatPending is null&&_combatPendingSerial==0&&_combatLesson is {Enabled:true,Saved:true,Learned.Count:1,Combat.PendingCastId:""}&&EnteredMap?.InstanceGuid.MapId==8&&IsCombatPracticeTarget(target.Guid)&&_combatRebuildTargets.TryGetValue(target.Guid.Uid,out var bound)&&ReferenceEquals(target,bound.Target)&&OrdinaryScope is {} scope&&scope.Current(target)&&target.Snapshot().Body.Unit.IsDead;
    public bool TryRebuildCombatPractice(New_OrdinaryObject target)=>CanRebuildCombatPractice(target)&&_combatLesson is {} s&&SubmitCombatPractice(OrdinaryCombatOp.Rebuild,new OrdinaryCombatRebuildRequest{Generation=s.Generation,MovementSession=s.MovementSession,TargetUid=EnableCombatDensity&&_combatDensityAccepted?target.Guid.Uid:null,TargetCreationGeneration=_combatRebuildTargets[target.Guid.Uid].Generation});
    private void BindCombatRebuildTarget(OrdinaryCombatState? state)
    {
        _combatRebuildTargets.Clear();
        if(state is null||EnteredMap?.InstanceGuid.MapId!=8||OrdinaryScope is not {} scope)return;
        if(EnableCombatDensity&&_combatDensityAccepted)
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
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.CombatPractice&&!EnableCombatPractice)throw new InvalidOperationException("mobile_combat_not_enabled");_combatPracticeAccepted=false;_combatDensityAccepted=false;if(a.CombatDensity&&!EnableCombatDensity)throw new InvalidOperationException("mobile_combat_density_not_enabled");return a with{CombatPractice=EnableCombatPractice,CombatDensity=EnableCombatDensity};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.CombatPractice&&!EnableCombatPractice)throw new InvalidOperationException("mobile_combat_not_enabled");_combatPracticeAccepted=false;_combatDensityAccepted=false;if(r.CombatDensity&&!EnableCombatDensity)throw new InvalidOperationException("mobile_combat_density_not_enabled");return r with{CombatPractice=EnableCombatPractice,CombatDensity=EnableCombatDensity};}return value;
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
            _combatLesson=changed;BindCombatRebuildTarget(changed);
            if(_combatPendingSerial!=0&&changed.Combat is {PendingCastId:""})
            { _combatPendingSerial=0;if(_combatInstance==0)_combatTarget=null; }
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
        if(state is not null)ValidateCombatLesson(state);
        _combatPending=null;_combatLesson=state;BindCombatRebuildTarget(state);_combatState=accepted?MobileCombatPracticeLoadState.Ready:MobileCombatPracticeLoadState.Error;_combatError=code;
    }
    private void ValidateCombatLesson(OrdinaryCombatState state)
    {
        if(state.Targets is not null)
        {
            if(!EnableCombatDensity||!_combatDensityAccepted||state.Targets.Count>3||state.Targets.Any(t=>t is null||t.CreationGeneration<=0||!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,t.TargetUid,true))||state.Targets.Select(t=>t.TargetUid).Distinct().Count()!=state.Targets.Count)throw new InvalidDataException("mobile_combat_density_targets");
            var primary=state.Targets.FirstOrDefault(t=>t.TargetUid==28732);
            if(primary is not null&&state.TargetCreationGeneration!=primary.CreationGeneration)throw new InvalidDataException("mobile_combat_density_primary_generation");
        }
        if(state.TargetCreationGeneration is <=0)throw new InvalidDataException("mobile_combat_target_generation");
        if(state.CharacterId!=_selectingCharacter||state.Generation<=0||state.PolicyId!="new-mobile-l2-practice-gs35-v1"||state.CombatNamespace!="new-mobile-practice/gs35-v1"||state.Learned is null||state.Learned.Count>1||state.Learned.Any(s=>s.Id!=35||s.BaseLevel!=1||s.EffectiveLevel!=1))throw new InvalidDataException("mobile_combat_state_owner");
        if(state.Combat is {} combat&&(combat.CharacterId!=state.CharacterId||combat.Generation!=state.Generation||combat.SkillId!=35||combat.SkillLevel!=1||combat.Gas is not (>=0 and <=10)||combat.MaxGas!=10))throw new InvalidDataException("mobile_combat_resource_owner");
        if((state.Learned.Count==1)!=(state.Combat is not null))throw new InvalidDataException("mobile_combat_learned_owner");
    }
    public bool CanCastCombatPractice(New_OrdinaryObject target)=>CanUseCombatPractice&&_combatState==MobileCombatPracticeLoadState.Ready&&_combatLesson is {Enabled:true,Saved:true,Learned.Count:1,Combat.PendingCastId:""}&&_combatPendingSerial==0&&_combatHasSpeed&&EnteredMap?.InstanceGuid.MapId==8&&RepeatedPath is {Motion.Moving:false}&&_movementTail.IsCompletedSuccessfully&&OrdinaryScope is {} scope&&scope.Current(target)&&IsCombatPracticeTarget(target.Guid)&&!target.Snapshot().Body.Unit.IsDead;
    public bool TryCastCombatPractice(New_OrdinaryObject target)
    {
        if(!CanCastCombatPractice(target)||_combatSerial==uint.MaxValue)return false;
        var motion=RepeatedPath!.Motion;var position=target.Snapshot().Body.Locatable.Position;
        var serial=++_combatSerial;
        var packet=MobileWorldCodec.EncodeSpellCastRequest(new(11069,serial,target.Guid,position,_combatSpeedEpoch,motion.Position,motion.Direction));
        _combatTarget=target;_combatPendingSerial=serial;_combatInstance=0;_combatRequestedAt=_milliseconds();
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
    private void AddCombatEvent(MobileCombatPracticeEventKind kind,New_OrdinaryObject target,long damage,long hp,Vector3f? direction=null,Vector3f? position=null)
    {
        if(_combatEvents.Count==128)_combatEvents.RemoveAt(0);
        _combatEvents.Add(new(checked(++_combatEventSequence),kind,ScopeEpoch,HeroGuid,target,target.CreationIdentity,11069,damage,hp,direction,position));
    }
    private void ReceiveCombatPracticeWorld(MobilePacket packet)
    {
        if(!CanUseCombatPractice)throw new InvalidDataException("mobile_combat_world_scope");
        if(packet.Opcode==188){var r=MobileWorldCodec.DecodeSpellCastResponse(packet);if(r.SpellSerial!=_combatPendingSerial||r.Error!=0||r.InstanceId==0)throw new InvalidDataException("mobile_combat_cast_response");_combatInstance=r.InstanceId;return;}
        if(packet.Opcode==195){var s=MobileWorldCodec.DecodeSpellStage(packet);var target=RequireCombatTarget(s.Target);if(s.Caster!=HeroGuid||s.SpellId!=11069||s.Level!=1||s.SpellSerial!=_combatPendingSerial||s.InstanceId!=_combatInstance)throw new InvalidDataException("mobile_combat_stage_owner");AddCombatEvent(MobileCombatPracticeEventKind.Cast,target,0,target.Snapshot().Body.Values64[3],s.Direction,s.Position);return;}
        var hurt=MobileWorldCodec.DecodeUnitHurt(packet);var actor=RequireCombatTarget(hurt.Target);if(hurt.Attacker!=HeroGuid||hurt.SpellId!=11069||hurt.AttackResult is not (1 or 2)||hurt.Damage<0||hurt.FinalHp<0||hurt.FinalHp>144||_combatInstance==0)throw new InvalidDataException("mobile_combat_hurt_domain");
        AddCombatEvent(MobileCombatPracticeEventKind.Hurt,actor,hurt.Damage,hurt.FinalHp);
    }
    private void ObserveCombatDeath(ObjGuid target)
    {if(EnableCombatPractice&&_combatPracticeAccepted&&_combatTarget is {} current&&current.Guid==target&&OrdinaryScope is {} scope&&scope.Current(current))AddCombatEvent(MobileCombatPracticeEventKind.Death,current,0,current.Snapshot().Body.Values64[3]);}
    private void RetireCombatPractice()
    {
        if(_combatPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _combatCancellation.Cancel();_combatCancellation.Dispose();_combatCancellation=new();_combatPending=null;_combatLesson=null;_combatTarget=null;_combatRebuildTargets.Clear();_combatPendingSerial=0;_combatInstance=0;_combatHasSpeed=false;_combatEvents.Clear();_combatState=MobileCombatPracticeLoadState.Unknown;_combatError="";
    }
}
