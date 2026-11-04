using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// A committed public receipt authorizes one original176 only. Resources and life
// still arrive through their original85/171/172 producers.
public sealed record MobileBladeEnemyCombatEvent(long Sequence, long ScopeEpoch, MobileBladeEnemyImpactWitness Witness,
    New_OrdinaryObject Attacker, object AttackerCreation, int AttackerRefresh, object ObserverHero,
    ObjGuid TargetGuid, object TargetCreation, New_OrdinaryObject? RemoteTarget, int TargetRefresh);

public sealed partial class MobileBootstrapClient
{
    private bool _bladeRootEnemyCombatAccepted;
    private MobileBladeEnemyCombatEvent? _bladeEnemyPending;
    private readonly List<MobileBladeEnemyCombatEvent> _bladeEnemyEvents=[];
    private readonly HashSet<string> _bladeEnemySeen=new(StringComparer.Ordinal);
    private readonly Dictionary<uint,(object Npc,object Target,string World,long NpcGeneration,int CharacterGeneration,long TargetGeneration,long Counter)> _bladeEnemyBindings=[];
    private long _bladeEnemyEventSequence;
    public bool CanUseBladeRootEnemyCombat=>BladeRootMode&&_bladeRootEnemyCombatAccepted&&CanUseBladeRootPresentation;
    public int? BladeEnemyReviveHp=>CanUseBladeRootEnemyCombat?MobileBladeEnemyCombatContract.ReviveHp:null;
    public IReadOnlyList<MobileBladeEnemyCombatEvent> BladeEnemyCombatEvents=>_bladeEnemyEvents.AsReadOnly();
    private bool CurrentBladeEnemyIdentity(MobileBladeEnemyCombatEvent e)=>CanUseBladeRootEnemyCombat&&
        e.ScopeEpoch==ScopeEpoch&&ReferenceEquals(e.ObserverHero,Presentation.Hero)&&
        OrdinaryScope is {} scope&&scope.Current(e.Attacker)&&ReferenceEquals(e.Attacker.CreationIdentity,e.AttackerCreation)&&e.Attacker.RefreshCount==e.AttackerRefresh&&
        (e.RemoteTarget is {} target?RemotePlayerScope is {} remote&&remote.Current(target)&&ReferenceEquals(target.CreationIdentity,e.TargetCreation)&&target.RefreshCount==e.TargetRefresh:
            e.TargetGuid==HeroGuid&&ReferenceEquals(e.TargetCreation,Presentation.Hero));
    public bool CurrentBladeEnemyCombatEvent(MobileBladeEnemyCombatEvent e)=>_bladeEnemyEvents.Any(v=>ReferenceEquals(v,e))&&CurrentBladeEnemyIdentity(e);
    private void ReceiveBladeEnemyImpact(Jianxia2.Shared.Packet packet)
    {
        if(!BladeRootMode||!_bladeRootEnemyCombatAccepted)throw new InvalidDataException("blade_enemy_capability");
        var w=ReadControl<MobileBladeEnemyImpactWitness>(packet);
        if(!MobileBladeEnemyCombatContract.IsWitnessValid(w)||w.RequestId!="")throw new InvalidDataException("blade_enemy_witness_shape");
        if(!CanUseBladeRootEnemyCombat||Phase!=MobileBootstrapPhase.InMap||EnteredMap?.InstanceGuid.MapId!=8||
            _tumoState is not {} state||w.RecipientCharacterId!=HeroGuid.Uid||w.RecipientGeneration!=state.Generation||
            w.RecipientMovementSession!=state.MovementSession||w.MapId!=state.MapId||_bladeEnemySeen.Contains(w.PublicationId))return;
        if(_bladeEnemySeen.Count>=4096)return;
        _bladeEnemySeen.Add(w.PublicationId); // An unknown or retired sighting never becomes a late replay.
        if(_bladeEnemyPending is {} pending&&CurrentBladeEnemyIdentity(pending))throw new InvalidDataException("blade_enemy_witness_overlap");
        _bladeEnemyPending=null;
        var npcGuid=ObjGuid.Create(w.NpcUid,10);var targetGuid=ObjGuid.Create(w.TargetCharacterId,11);
        if(OrdinaryScope is not {} scope||scope.Registry.FindController(npcGuid) is not {} npc||!scope.Current(npc)||
            npc.Snapshot().Body.Unit.IsDead||scope.Project(npc).Asset!=OrdinaryAssetContract.Creature1183||Presentation.Hero is not {} hero)return;
        object targetCreation;New_OrdinaryObject? remoteTarget=null;int refresh=0;
        if(w.OwnerExactHealth)
        {
            if(targetGuid!=HeroGuid||w.TargetCharacterGeneration!=state.Generation||!CanMutateLivingHero||Presentation.CurrentMaxHp!=w.MaximumHp)return;
            targetCreation=hero;
        }
        else
        {
            if(targetGuid==HeroGuid||RemotePlayerScope is not {} remote||remote.Registry.FindController(targetGuid) is not {} target||!remote.Current(target)||
                target.Snapshot().Body.Unit.IsDead||remote.Project(target).Asset!=OrdinaryAssetContract.Male1011||remote.Project(target).MaximumHealth64!=100)return;
            remoteTarget=target;targetCreation=target.CreationIdentity;refresh=target.RefreshCount;
            if(_bladeObserverCasters.TryGetValue(targetGuid.Uid,out var caster)&&ReferenceEquals(caster.Creation,targetCreation)&&
                (caster.CharacterGeneration!=w.TargetCharacterGeneration||caster.Generation!=w.TargetCreationGeneration))return;
        }
        if(_bladeObserverTargets.TryGetValue(w.NpcUid,out var observedNpc)&&ReferenceEquals(observedNpc.Creation,npc.CreationIdentity)&&
            (observedNpc.Epoch!=w.WorldEpoch||observedNpc.Generation!=w.NpcCreationGeneration))return;
        if(_bladeEnemyBindings.TryGetValue(w.TargetCharacterId,out var old))
        {
            bool sameNpc=ReferenceEquals(old.Npc,npc.CreationIdentity),sameTarget=ReferenceEquals(old.Target,targetCreation);
            if(sameNpc?(old.World!=w.WorldEpoch||old.NpcGeneration!=w.NpcCreationGeneration):old.World==w.WorldEpoch&&w.NpcCreationGeneration<=old.NpcGeneration)return;
            if(sameTarget?(old.CharacterGeneration!=w.TargetCharacterGeneration||old.TargetGeneration!=w.TargetCreationGeneration):w.TargetCharacterGeneration<old.CharacterGeneration||w.TargetCreationGeneration<=old.TargetGeneration)return;
            if(sameNpc&&sameTarget&&w.CounterSequence<=old.Counter)return;
        }
        _bladeEnemyBindings[w.TargetCharacterId]=(npc.CreationIdentity,targetCreation,w.WorldEpoch,w.NpcCreationGeneration,w.TargetCharacterGeneration,w.TargetCreationGeneration,w.CounterSequence);
        _bladeEnemyPending=new(0,ScopeEpoch,w,npc,npc.CreationIdentity,npc.RefreshCount,hero,targetGuid,targetCreation,remoteTarget,refresh);
    }
    private bool TryReceiveBladeEnemyWorld(MobilePacket packet)
    {
        if(!BladeRootMode||packet.Opcode!=176)return false;
        var h=MobileWorldCodec.DecodeUnitHurt(packet);
        if(h.Attacker.TypeId!=10||h.Target.TypeId!=11)return false;
        if(!_bladeRootEnemyCombatAccepted)throw new InvalidDataException("blade_enemy_capability");
        if(Phase==MobileBootstrapPhase.Leaving||!CanUseBladeRootEnemyCombat)return true;
        if(_bladeEnemyPending is not {} held||!CurrentBladeEnemyIdentity(held))throw new InvalidDataException("blade_enemy_hurt_without_witness");
        var w=held.Witness;
        if(h.Attacker!=held.Attacker.Guid||h.Target!=held.TargetGuid||h.SpellId!=w.SkillId||h.AttackResult!=w.AttackResult||h.Damage!=w.Damage||h.FinalHp!=w.FinalHp)
            throw new InvalidDataException("blade_enemy_hurt_witness_mismatch");
        _bladeEnemyPending=null;
        if(_bladeEnemyEvents.Count==128)_bladeEnemyEvents.RemoveAt(0);
        _bladeEnemyEvents.Add(held with{Sequence=checked(++_bladeEnemyEventSequence)}); // Zero and miss consume too.
        return true;
    }
    private void ObserveBladeEnemyLifecycle(MobilePacket packet)
    {
        if(!_bladeRootEnemyCombatAccepted||packet.Opcode is not (82 or 83 or 172))return;
        var guid=new PacketReader(packet.Payload).Guid();
        if(_bladeEnemyPending is {} held&&(held.TargetGuid==guid||held.Attacker.Guid==guid))_bladeEnemyPending=null;
        _bladeEnemyEvents.RemoveAll(e=>e.TargetGuid==guid||e.Attacker.Guid==guid);
        // Same-creation171 keeps a confirmed lethal receipt;172 begins a new life, and83/new82 never inherits it.
    }
    private void RetireBladeOwnerForDeath()
    {
        // Host writes matching cancel197 before the lethal witness/176/85/171.
        // Clear only still-unsent owner intent, never Gas/CD/catalog or another Player's root.
        _tumoCancellation.Cancel();_tumoCancellation.Dispose();_tumoCancellation=new();
        _tumoRoot=null;_tumoStage=0;_rootChantProgress.Clear();_tumoEvents.Clear();ResetBladeRootImpact();
        _tumoAwaitFresh=true;_tumoFreshFloor=_tumoState?.StateSequence??0;
        long supplySequence=_bladeGasSupplySequence;RetireBladeGasSupply();_bladeGasSupplySequence=supplySequence;
    }
    private void RetireBladeEnemyCombat()
    { _bladeEnemyPending=null;_bladeEnemyEvents.Clear();_bladeEnemySeen.Clear();_bladeEnemyBindings.Clear(); }
}
