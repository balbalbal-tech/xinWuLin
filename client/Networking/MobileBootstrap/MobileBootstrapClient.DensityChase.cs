using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatDensityChase { get; }
    private bool _combatDensityChaseAccepted;
    public bool CanUseCombatDensityChase=>EnableCombatDensityChase&&_combatDensityChaseAccepted&&CanUseCombatChase&&CanUseCombatDensityWander;
    private Versioned PrepareDensityChaseAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)
        {
            if(a.CombatDensityChase&&!EnableCombatDensityChase)throw new InvalidOperationException("mobile_combat_density_chase_not_enabled");
            _combatDensityChaseAccepted=false;return a with{CombatDensityChase=EnableCombatDensityChase};
        }
        if(opcode==Op.AuthResume&&value is ResumeRequest r)
        {
            if(r.CombatDensityChase&&!EnableCombatDensityChase)throw new InvalidOperationException("mobile_combat_density_chase_not_enabled");
            _combatDensityChaseAccepted=false;return r with{CombatDensityChase=EnableCombatDensityChase};
        }
        return value;
    }
}
