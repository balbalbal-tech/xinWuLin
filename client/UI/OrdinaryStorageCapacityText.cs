using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// Read-only aggregate of the already-validated server view, never admission authority.
internal static class OrdinaryStorageCapacityText
{
    // Fixed ordinary 8x8 bag contract (AdventureInitialPolicy), not Mobile capacity.
    private const int OrdinaryBagSlots=8*8;
    internal static string Header(OrdinaryStorageState? state,bool busy,bool fresh)
    {
        if(state is null||!OrdinaryStorageEnvelope.Valid(state))return "NEW · 储物箱24格 · 行囊容量待确认";
        string age=busy||!fresh?"上次记录 · ":"";
        int occupied=state.Stored.Select(i=>i.Slot).Distinct().Count();
        int free=Enumerable.Range(0,OrdinaryBagSlots).Except(state.BagItems.Select(i=>i.Slot)).Count();
        return $"{age}NEW · 箱内{occupied}/{state.Capacity} · 行囊空{free}/{OrdinaryBagSlots}格";
    }
}
