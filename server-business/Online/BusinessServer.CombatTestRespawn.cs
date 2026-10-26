using Jianxia2.BusinessHost.CombatTest;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private uint _combatTestRespawnCursor;
    // Ephemeral attempt throttle; persisted journal separately limits committed
    // steps across restart. Time/budget-ineligible polls do not clone; eligible
    // no-segment attempts may clone once per interval but never commit.
    private readonly Dictionary<uint,long> _combatTestApproachNextAttempt=[];
    // NEW bounded work per owning lifecycle tick; sorted round-robin ownership
    // prevents a permanently full first owner from starving another owner.
    private void TickCombatTestRespawns(IReadOnlySet<uint> authenticatedOwners)
    {
        if(_combatTest is null||_combatTestCombat is null||!_combatTest.Enabled||!AllBusinessSaved)return;
        var owners=authenticatedOwners.OrderBy(id=>id<=_combatTestRespawnCursor?1:0).ThenBy(id=>id).ToArray();
        int attempts=0;
        foreach(uint id in owners)
        {
            _combatTestRespawnCursor=id;
            if(!_selected.TryGetValue(id,out long peerId)||!_peers.TryGetValue(peerId,out var peer)||
                CombatTestCallerFor(peer) is not{} caller||CombatTestAuthority(caller,false) is not null||!TravelAllowsMovement(id))continue;
            bool systemDue=CombatTestCombatService.HasPopulationUpgrade(_store.State,id)||CombatTestCombatService.HasDueRespawn(_store.State,id,Now);
            if(!systemDue)
            {
                int interval=_combatTestCombat.ApproachIntervalMs;long now=Now;
                if(interval==0||now<_combatTestApproachNextAttempt.GetValueOrDefault(id))continue;
                _combatTestApproachNextAttempt[id]=checked(now+interval);
                if(!_combatTestCombat.HasDueApproach(_store.State,id,now))continue;
            }
            _combatTest.TickRespawns(caller,_combatTestCombat,()=>TravelAllowsMovement(id));
            if(ObserveUnpublishedRecovery()||!AllBusinessSaved||++attempts>=2)break;
        }
    }
}
