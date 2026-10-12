using Jianxia2.BusinessHost.CombatTest;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private uint _combatTestRespawnCursor;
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
                CombatTestCallerFor(peer) is not{} caller||CombatTestAuthority(caller,false) is not null||!TravelAllowsMovement(id)||
                (!CombatTestCombatService.HasPopulationUpgrade(_store.State,id)&&!CombatTestCombatService.HasDueRespawn(_store.State,id,Now)))continue;
            _combatTest.TickRespawns(caller,_combatTestCombat,()=>TravelAllowsMovement(id));
            if(ObserveUnpublishedRecovery()||!AllBusinessSaved||++attempts>=2)break;
        }
    }
}
