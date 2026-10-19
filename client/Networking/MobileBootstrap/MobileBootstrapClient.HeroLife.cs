using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileHeroLifeState { Unknown,Alive,Dead,Reviving,AwaitingHealth }
public sealed record MobileHeroLifeSnapshot(MobileHeroLifeState State,object? HeroCreation,object? DeathIdentity,ObjGuid KillerGuid,string KillerName);
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatRevive {get;}
    private bool _combatReviveAccepted,_heroReviveNotified,_heroRecoveryHealth;
    private MobileHeroLifeState _heroLife;
    private object? _heroLifeCreation,_heroDeathIdentity;
    private ObjGuid _heroKiller;
    private Jianxia2.Client.Networking.OrdinaryObjects.New_OrdinaryObject? _deadCombatTarget;
    private uint _deadCombatSerial,_deadCombatDisplay;
    private ulong _deadCombatInstance;
    private string _heroKillerName="";
    public MobileHeroLifeSnapshot HeroLife=>new(_heroLife,_heroLifeCreation,_heroDeathIdentity,_heroKiller,_heroKillerName);
    public bool HeroLifeEnabled=>EnableCombatRevive||BladeRootMode&&_bladeRootEnemyCombatAccepted;
    private bool HeroLifeAccepted=>EnableCombatRevive&&_combatReviveAccepted||BladeRootMode&&_bladeRootEnemyCombatAccepted;
    public bool CanMutateLivingHero=>!HeroLifeEnabled||HeroLifeAccepted&&_heroLife==MobileHeroLifeState.Alive&&ReferenceEquals(_heroLifeCreation,Presentation.Hero);
    public bool CanRequestDefaultRevive=>HeroLifeEnabled&&HeroLifeAccepted&&WorldOwnerCurrent&&Connection.Connected&&Phase==MobileBootstrapPhase.InMap&&_heroLife==MobileHeroLifeState.Dead&&ReferenceEquals(_heroLifeCreation,Presentation.Hero);
    public bool TryRequestDefaultRevive()
    {
        if(!CanRequestDefaultRevive)return false;
        _heroReviveNotified=false;_heroRecoveryHealth=false;_heroLife=MobileHeroLifeState.Reviving;
        var packet=MobileWorldCodec.EncodeDefaultReviveRequest();
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_movementScope.Token);
        return true; // Original159 has no ACK; only actual172+health completes this request.
    }
    private void InstallHeroLife(bool dead)
    {
        if(!HeroLifeEnabled)return;
        RetireLethalRetaliation();
        if(!HeroLifeAccepted||Presentation.Hero is null)throw new InvalidDataException("hero_life_creation");
        _heroLifeCreation=Presentation.Hero;_heroLife=MobileHeroLifeState.Alive;
        _heroDeathIdentity=null;_heroReviveNotified=false;_heroRecoveryHealth=false;
        if(dead)MarkHeroDead(default,"");
    }
    private void MarkHeroDead(ObjGuid killer,string killerName)
    {
        if(_heroLife is MobileHeroLifeState.Dead or MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth)return;
        if(HeroAttributes is not {Active:true} attributes||!ReferenceEquals(attributes.Scope.CreationIdentity,_heroLifeCreation))throw new InvalidDataException("hero_death_attributes");
        var lethalRetaliation = TakeLethalRetaliation();
        _heroLife=MobileHeroLifeState.Dead;_heroDeathIdentity=new();_heroKiller=killer;_heroKillerName=killerName;
        _heroReviveNotified=false;_heroRecoveryHealth=false;
        _deadCombatTarget=_combatTarget;_deadCombatSerial=_combatPendingSerial;_deadCombatDisplay=_combatPendingDisplay;_deadCombatInstance=_combatInstance;
        bool hadSpeed=_combatHasSpeed;
        RetireCombatPractice();_combatHasSpeed=hadSpeed;
        PublishLethalRetaliation(lethalRetaliation);
        if(BladeRootMode&&_bladeRootEnemyCombatAccepted)RetireBladeOwnerForDeath();
        RepeatedPath?.StopForDeath();
        _movementScope.Cancel();_movementScope.Dispose();_movementScope=new();
        // Keep the existing tail as an ordering barrier; cancelled writes cannot be revived.
        var deathHero=Presentation.Hero;
        attributes.Apply(AttributeCodec.CreateMasked(85,HeroGuid,ObjectPropertyType.Hero,[new(3,0)]));
        if(!WorldOwnerCurrent||!attributes.Active||!ReferenceEquals(HeroAttributes,attributes)||!ReferenceEquals(Presentation.Hero,deathHero)||!ReferenceEquals(_heroLifeCreation,deathHero))return;
        Presentation=new(Presentation.Map,true,Presentation.Hero,Presentation.Npcs,attributes,_renamedObjects);
    }
    private bool ReceiveHeroLife(MobilePacket packet)
    {
        var r=new PacketReader(packet.Payload);var guid=r.Guid();
        if(guid!=HeroGuid)return false;
        ObjGuid killer=default;string name="";
        if(packet.Opcode==171){_=r.String16();if(r.Remaining!=0){killer=r.Guid();name=r.String16()??"";}}
        r.EnsureEnd();
        if(!HeroLifeEnabled||!HeroLifeAccepted||!WorldOwnerCurrent||Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingEnter)||!ReferenceEquals(_heroLifeCreation,Presentation.Hero)||_heroLifeCreation is null)throw new InvalidDataException("hero_life_scope");
        if(packet.Opcode==171)MarkHeroDead(killer,name);
        else
        {
            if(_heroLife!=MobileHeroLifeState.Reviving)throw new InvalidDataException("hero_revive_without_current_request");
            _deadCombatTarget=null;_deadCombatSerial=0;_deadCombatDisplay=0;_deadCombatInstance=0;
            RetireLethalRetaliation();
            _heroReviveNotified=true;_heroLife=MobileHeroLifeState.AwaitingHealth;CompleteHeroRevive();
        }
        return true;
    }
    private void ObserveHeroLifeHealth(AttributeUpdate update)
    {
        if(!HeroLifeEnabled||_heroLife is not (MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth))return;
        if(update.Opcode!=85||update.Guid!=HeroGuid||!ReferenceEquals(_heroLifeCreation,Presentation.Hero))return;
        foreach(var value in update.Values)if(value.Index==3)_heroRecoveryHealth=BladeRootMode&&_bladeRootEnemyCombatAccepted ? value.RawBits==MobileBladeEnemyCombatContract.ReviveHp&&Presentation.CurrentMaxHp==MobileBladeEnemyCombatContract.MaximumHp : value.RawBits>0&&value.RawBits<=int.MaxValue;
        CompleteHeroRevive();
    }
    private void CompleteHeroRevive()
    {if(_heroLife!=MobileHeroLifeState.Alive&&_heroReviveNotified&&_heroRecoveryHealth&&Presentation.CurrentHp is >0){_heroLife=MobileHeroLifeState.Alive;if(BladeRootMode&&_bladeRootEnemyCombatAccepted)RequestTumoState();else TryRequestCombatPracticeState();}}
    private bool ConsumeDeadCombatFrame(MobilePacket packet)
    {
        if(!EnableCombatRevive||CanMutateLivingHero)return false;
        if(packet.Opcode==176)
        {
            var h=MobileWorldCodec.DecodeUnitHurt(packet);if(h.Target==HeroGuid)return false;
            if(_deadCombatTarget is not {} t||OrdinaryScope is not {} scope||!scope.Current(t)||h.Target!=t.Guid||h.Attacker!=HeroGuid||h.SpellId!=_deadCombatDisplay||h.AttackResult is not (1 or 2)||h.Damage<0||h.FinalHp<0||h.FinalHp>144)throw new InvalidDataException("hero_dead_old_hurt");
            return true;
        }
        if(packet.Opcode==188)
        {
            var a=MobileWorldCodec.DecodeSpellCastResponse(packet);
            if(_deadCombatSerial==0||a.SpellSerial!=_deadCombatSerial||a.Error!=0||a.InstanceId==0)throw new InvalidDataException("hero_dead_old_cast_response");
            _deadCombatInstance=a.InstanceId;return true;
        }
        var c=MobileWorldCodec.DecodeSpellStage(packet);
        if(_deadCombatTarget is not {} target||OrdinaryScope is not {} current||!current.Current(target)||c.Caster!=HeroGuid||c.Target!=target.Guid||c.SpellId!=_deadCombatDisplay||c.SpellSerial!=_deadCombatSerial||c.InstanceId!=_deadCombatInstance||c.Level!=1)throw new InvalidDataException("hero_dead_old_cast_stage");
        return true;
    }
    private void RetireHeroLife()
    {RetireLethalRetaliation();_deadCombatTarget=null;_deadCombatSerial=0;_deadCombatDisplay=0;_deadCombatInstance=0;_heroLife=MobileHeroLifeState.Unknown;_heroLifeCreation=null;_heroDeathIdentity=null;_heroKiller=default;_heroKillerName="";_heroReviveNotified=false;_heroRecoveryHealth=false;}
}
