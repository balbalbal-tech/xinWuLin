using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;

// Disabled read-only bridge for the existing task-only producer. As with
// SourceItemInventoryHostAdapter, task-owner validation of the COMPLETE task
// ledger/action membership must precede this call. Receipts from a client/save
// are not authorization. Does not recurse into task validation or mutate state.
internal static class GsTaskItemRoomAdapter
{
    internal static GsTaskItemCountObservation CountVerifiedTaskOnly(SourceItemCatalog catalog,
        StoredAdventurePlayer player,IReadOnlyList<SourceItemGrantReceipt> verifiedTaskReceipts,
        IReadOnlyList<SourceItemLocationReceipt> verifiedLocationReceipts,SourceItemKey query)
    {
        if(catalog is null||player is null||verifiedTaskReceipts is null||verifiedLocationReceipts is null)
            return new(null,"unknown-task-item-authority");
        if(!catalog.Grants.ContainsKey(query))return new(null,"unsupported-query-item-definition");
        try
        {
            var snapshot=SourceItemInventoryHostAdapter.Observe(player);
            // Proves exact item/receipt membership, one bag-or-equipment location,
            // definition identity, quantity1, owner/generation and replayed moves.
            TaskOnlySourceItemInventoryAdapter.Validate(catalog,snapshot,verifiedTaskReceipts,verifiedLocationReceipts);
            var equipped=snapshot.Equipment.Values.ToHashSet();var records=new List<GsTaskNativeItemRecord>();
            foreach(var item in snapshot.Items.Values.OrderBy(i=>i.InstanceId))
            {
                if(item.SourceKey is not {} key||key.Genre is <0 or >255||key.Detail is <0 or >255||key.Particular is <0 or >65535)
                    return new(null,"unsupported-native-key-projection");
                // Source task grant/location contracts currently require exactly1;
                // keep the width check explicit rather than cast/truncate host stacks.
                if(item.Quantity is <1 or >short.MaxValue)return new(null,"unsupported-native-stack-projection");
                records.Add(new(checked((int)item.InstanceId),equipped.Contains(item.InstanceId)?1:2,
                    new((byte)key.Genre,(byte)key.Detail,(ushort)key.Particular,(short)item.Quantity,0)));
            }
            return GsTaskItemAvailability.CountDefault(query.Genre,query.Detail,query.Particular,records,true);
        }
        catch(InvalidDataException){return new(null,"unknown-task-item-state");}
        catch(InvalidOperationException){return new(null,"unknown-task-item-definition-or-history");}
        catch(ArgumentException){return new(null,"unknown-task-item-state");}
        catch(OverflowException){return new(null,"unsupported-native-projection-range");}
    }
}
