using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public void ObserveCombatTestItems(CombatTestState state)
    {
        if(!CombatTestItemsOpen||_combatItemsState is not{} old)return;
        if(state.CharacterId!=old.CharacterId||state.Generation!=old.Generation){ResetCombatTestItems();return;}
        if(!CombatTestItemGate.ValidInventory(state)||state.Revision<old.Revision||state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision)
        {SetCombatTestItemsBusy(true);return;}
        bool changed=!old.Items.SequenceEqual(state.Items)||old.InventoryFreeCells!=state.InventoryFreeCells||old.InventoryWeight!=state.InventoryWeight||old.InventoryMaximumWeight!=state.InventoryMaximumWeight;
        _combatItemsState=state;
        if(changed)RenderCombatTestItems();
    }
}
