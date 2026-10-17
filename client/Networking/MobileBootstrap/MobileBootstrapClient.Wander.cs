using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatWander{get;}
    private bool _combatWanderAccepted;
    public bool EnableCombatDensityWander{get;}
    private bool _combatDensityWanderAccepted;
    public bool EnableCombatFieldWander{get;}
    private bool _combatFieldWanderAccepted;
    public bool CanUseCombatFieldWander=>EnableCombatFieldWander&&_combatFieldWanderAccepted&&CanUseCombatDensityWander&&EnableCombatField&&_combatFieldAccepted;
    public bool CanUseCombatDensityWander=>EnableCombatDensityWander&&_combatDensityWanderAccepted&&CanUseCombatWander&&EnableCombatDensity&&_combatDensityAccepted;
    public bool CanUseCombatWander=>EnableCombatWander&&_combatWanderAccepted&&CanUseCombatPractice;
    private Versioned PrepareWanderAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.CombatWander&&!EnableCombatWander)throw new InvalidOperationException("mobile_combat_wander_not_enabled");if(a.CombatDensityWander&&!EnableCombatDensityWander)throw new InvalidOperationException("mobile_combat_density_wander_not_enabled");if(a.CombatFieldWander&&!EnableCombatFieldWander)throw new InvalidOperationException("mobile_combat_field_wander_not_enabled");_combatWanderAccepted=false;_combatDensityWanderAccepted=false;_combatFieldWanderAccepted=false;return a with{CombatWander=EnableCombatWander,CombatDensityWander=EnableCombatDensityWander,CombatFieldWander=EnableCombatFieldWander};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.CombatWander&&!EnableCombatWander)throw new InvalidOperationException("mobile_combat_wander_not_enabled");if(r.CombatDensityWander&&!EnableCombatDensityWander)throw new InvalidOperationException("mobile_combat_density_wander_not_enabled");if(r.CombatFieldWander&&!EnableCombatFieldWander)throw new InvalidOperationException("mobile_combat_field_wander_not_enabled");_combatWanderAccepted=false;_combatDensityWanderAccepted=false;_combatFieldWanderAccepted=false;return r with{CombatWander=EnableCombatWander,CombatDensityWander=EnableCombatDensityWander,CombatFieldWander=EnableCombatFieldWander};}return value;
    }
    private bool TryReceiveWanderWorld(MobilePacket packet)
    {
        if(!EnableCombatWander||!_combatWanderAccepted||packet.Opcode is not (215 or 217))return false;
        var reader=new PacketReader(packet.Payload);var guid=reader.Guid();
        if(guid!=ObjGuid.Create(guid.Uid,10)||!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,guid.Uid,EnableCombatDensityWander&&_combatDensityWanderAccepted,EnableCombatFieldWander&&_combatFieldWanderAccepted))return false;
        if(Phase==MobileBootstrapPhase.Leaving)return true;
        if(!WorldOwnerCurrent||EnteredMap?.InstanceGuid.MapId!=8||OrdinaryScope is not {AllowCombatWander:true} scope||!scope.Registry.Active||Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingEnter)||scope.Registry.FindController(guid) is not {} target||!scope.Current(target))throw new InvalidDataException("mobile_combat_wander_owner");
        if(!scope.AllowsCombatWander(guid))throw new InvalidDataException("mobile_combat_density_wander_owner");
        if(packet.Opcode==215)
        {
            if(target.Snapshot().Body.Unit.IsDead)throw new InvalidDataException("mobile_combat_wander_dead_start");
            scope.ApplyPath(OrdinaryPathPacket.Decode(packet),true);
        }
        else
        {
            var position=reader.Vec3();var direction=reader.Vec3();reader.EnsureEnd();
            scope.ApplyStopCorrection(guid,position,direction);
        }
        return true;
    }
}
