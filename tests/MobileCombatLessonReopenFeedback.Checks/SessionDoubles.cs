// Some fixture fields deliberately model unreachable production branches.
#pragma warning disable CS0649, CS0414
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
// Explicit facts, not authenticated PlayerConnection, real scope registry, or network.
namespace Jianxia2.Client.Networking.OrdinaryObjects
{
    public sealed class New_OrdinaryObject
    {
        public ObjGuid Guid {get;set;}=ObjGuid.Create(24849,10);
        public object CreationIdentity{get;set;}=new();public object DeathIdentity{get;set;}=new();
        public bool Dead;public Vector3f Position=new(0,0,0);
        public SnapshotDouble Snapshot()=>new(new(new(Dead),new(Position)));
    }
    public sealed record SnapshotDouble(BodyDouble Body);
    public sealed record BodyDouble(UnitDouble Unit,LocatableDouble Locatable);
    public sealed record UnitDouble(bool IsDead);public sealed record LocatableDouble(Vector3f Position);
    public sealed class New_OrdinaryRenderScope
    {
        public New_OrdinaryObject? Expected;public bool Live=true;
        public bool Current(New_OrdinaryObject e)=>Live&&ReferenceEquals(Expected,e);
        public bool AllowsCreature(ObjGuid id)=>Expected?.Guid==id;
        public InstanceDouble Instance {get;}=new(8);
        public ProjectionDouble Project(New_OrdinaryObject e)=>new("fixture NPC",OrdinaryAssetContract.Creature1183);
    }
    public sealed record InstanceDouble(ushort MapId);
    public sealed record ProjectionDouble(string Name,OrdinaryAssetContract Asset);
}
namespace Jianxia2.Client.Networking.MobileBootstrap
{
    public sealed class ConnectionDouble {public bool Connected=true;}
    public sealed class MobileHeroPresentation {public ObjGuid Guid=ObjGuid.Create(701,3);}
    public sealed class PresentationDouble
    {public MobileHeroPresentation? Hero=new();public long? CurrentMp=10;public string CurrentName(ObjGuid id)=>"fixture hero";}
    public sealed class PathDouble {public object? ActiveOperation;public MotionDouble Motion{get;}=new();}
    public sealed class MotionDouble {public Vector3f Position=new(0,0,0);}
    internal sealed class DeadlineDouble {internal readonly List<string> Completed=[];internal void Complete(string id)=>Completed.Add(id);}
    internal static class SourceNpcRoster {internal static T Decode<T>(byte[] bytes)=>throw new InvalidOperationException("source_auth_outside_slice");}
    internal static class MobileEquipmentInspectionText {internal static string Format(object? inspection)=>inspection is null?"fixture inspection unavailable":throw new InvalidOperationException("inspection_outside_slice");}
    public sealed partial class MobileBootstrapClient
    {
        public readonly ConnectionDouble Connection=new();public readonly PresentationDouble Presentation=new();
        public MobileBootstrapPhase Phase=MobileBootstrapPhase.InMap;
        public bool WorldOwnerCurrent=true,CanMutateLivingHero=true,EnableCombatPractice=true,EnableStarter261=true;
        public bool EnableCombatWenshu,EnableCombatSecond,EnableCombatFuhu,EnableCombatWeituo,EnableCombatDaxumi;
        public bool EnableEquipmentCombat,EnableCombatDensity,EnableCombatField,EnableGsNpcHealthV2,EnableSourceWorld;
        private bool _combatPracticeAccepted=true,_starter261Accepted=true;
        private bool _combatWenshuAccepted,_combatSecondAccepted,_combatFuhuAccepted,_combatWeituoAccepted,_combatDaxumiAccepted;
        private bool _combatDensityAccepted,_combatFieldAccepted;
        private uint _selectingCharacter=701;
        private string? _combatPending;private ushort _combatOpcode;private bool _combatSending;
        private OrdinaryCombatState? _combatLesson;private MobileCombatPracticeLoadState _combatState;private string _combatError="";
        private readonly Dictionary<string,ushort> _pending=[];private readonly DeadlineDouble _controlDeadline=new();
        private readonly List<MobileCombatPracticeEvent> _combatEvents=[];
        private int _combatPendingRoot;private uint _combatPendingSerial;private ulong _combatInstance;
        private New_OrdinaryObject? _combatTarget;private readonly Queue<object> _combatMissileImpacts=[];private bool _combatImpactTerminal;
        public readonly List<(ushort Opcode,Versioned Request)> Sent=[];
        public int ControlDecodeCount;public long ConnectionGeneration=1,AuthenticationGeneration=1;
        public ObjGuid HeroGuid=>ObjGuid.Create(_selectingCharacter,3);
        public New_OrdinaryRenderScope OrdinaryScope=new();public PathDouble RepeatedPath=new();
        public bool MovementWritesCompleted=true,MovementWritesFailed;
        public MobileCombatCooldownSnapshot CombatPracticeCooldown=>new(false,0,0);
        public MobileCombatCooldownSnapshot CombatDaxumiWindow=>new(false,0,0);
        public object? CombatFuhuCastbar=>null;public object? EquipmentInspection=>null;
        public bool CanUseCombatBasicAttack=>false;private bool CanCompletePracticeCastFromState=>false;
        public MobileBootstrapClient(bool support39=false){EnableCombatWenshu=_combatWenshuAccepted=support39;}
        public void Set39Capability(bool value)=>EnableCombatWenshu=_combatWenshuAccepted=value;
        public void Feed(Jianxia2.Shared.Packet p)=>ReceiveCombatPracticeControl(p);
        public bool OwnsForChecks(int id)=>OwnsCombatSkill(id);
        public string PendingId=>_combatPending??throw new InvalidOperationException("fixture_no_request");
        public ushort PendingOpcode=>_combatOpcode;
        // Warning state is injected. This does not execute a clock or the deadline scheduler.
        public void InjectWarningForChecks(){_combatState=MobileCombatPracticeLoadState.Error;_combatError="combat_response_waiting_for_completion";}
        public bool HasPending=>HasPendingCombatPracticeRequest;
        public bool IsConfiguredBasicTarget(ObjGuid id)=>throw new InvalidOperationException("configured_target_outside_slice");
        private string SendControl(ushort op,Versioned v)
        {
            if(!AdmitCombatPracticeControl(op,v))throw new InvalidOperationException("fixture_send_not_admitted");
            string id="slice_"+(Sent.Count+1);Sent.Add((op,v));_pending.Add(id,op);return id;
        }
        // No cast/equipment subsystem is implemented by a permissive stub. Supply uses its real request method.
        public bool CanCastCombatPractice(New_OrdinaryObject target,int id=35)=>false;
        public bool CanCastCombatBasicAttack(New_OrdinaryObject target)=>false;
        public string CombatBasicAttackUnavailableReason(New_OrdinaryObject target)=>throw new InvalidOperationException("basic_attack_outside_slice");
        public bool TryRequestEquipmentInspection()=>throw new InvalidOperationException("inspection_request_outside_slice");
        public void DismissEquipmentInspection(){}
        private static void Excluded(object? value,string name) {if(value is not null)throw new InvalidOperationException("excluded_payload:"+name);}
        private void ValidateCombatDaxumiWindow(OrdinaryCombatState s)=>Excluded(s.DaxumiAvailableUntilUnixMs,"daxumi");
        private void ValidateBasicAttackState(OrdinaryCombatState s)=>Excluded(s.BasicAttack,"basic");
        private void ValidateEquipmentInspection(OrdinaryCombatState s)=>Excluded(s.EquipmentInspection,"equipment");
        private void BindCombatRebuildTarget(OrdinaryCombatState? s){if(s is not null)Excluded(s.Targets,"targets");}
        private void AdmitMissileImpacts(OrdinaryCombatState s)=>Excluded(s.MissileImpacts,"impacts");
        private void ObserveCombatPracticeCooldown(OrdinaryCombatState? s){}
        private void ObserveCombatDaxumiWindow(OrdinaryCombatState? s){if(s is not null)ValidateCombatDaxumiWindow(s);}
        private void ObserveBasicAttackState(OrdinaryCombatState? s){if(s is not null)ValidateBasicAttackState(s);}
        private void ObserveFuhuTimingTerminal(OrdinaryCombatState s){}
        private void ObserveLuohanTimingTerminal(OrdinaryCombatState s){}
        private void ObserveJiayeTimingTerminal(OrdinaryCombatState s){}
        private void ObserveBasicAttackTerminal(OrdinaryCombatState s)=>ValidateBasicAttackState(s);
        private void ObserveEquipmentInspection(string id,OrdinaryCombatState? s){if(s is not null)ValidateEquipmentInspection(s);}
        private void ObserveTestPreparationCombat(string id,ushort op,bool accepted,OrdinaryCombatState? s){}
        private void ObserveTestSupplyReply(string id,ushort op,bool accepted,OrdinaryCombatState? s,string code){}
    }
}
