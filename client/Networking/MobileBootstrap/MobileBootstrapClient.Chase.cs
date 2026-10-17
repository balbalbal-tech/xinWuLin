using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatChase { get; }
    private bool _combatChaseAccepted;
    public bool CanUseCombatChase => EnableCombatChase && _combatChaseAccepted && CanUseCombatWander && CanUseCombatRetaliation;
    private Versioned PrepareChaseAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if(a.CombatChase&&!EnableCombatChase)throw new InvalidOperationException("mobile_combat_chase_not_enabled");
            _combatChaseAccepted=false;return a with {CombatChase=EnableCombatChase};
        }
        if(opcode==Op.AuthResume && value is ResumeRequest r)
        {
            if(r.CombatChase&&!EnableCombatChase)throw new InvalidOperationException("mobile_combat_chase_not_enabled");
            _combatChaseAccepted=false;return r with {CombatChase=EnableCombatChase};
        }
        return value;
    }
}
