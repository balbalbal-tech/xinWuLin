using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;

// Disabled historical read adapter. Caller must supply a COMPLETE, source-action-
// validated task-only prefix through revision, not a filtered list from a client
// or save. Current inventory is deliberately not accepted: future grants/moves
// must not satisfy a historical prerequisite. Does not call task replay itself.
internal static class GsTaskItemHistoryAvailability
{
    internal static GsTaskItemCountObservation CountVerifiedPrefix(SourceItemCatalog catalog,
        IReadOnlyList<SourceItemGrantReceipt> verifiedGrants,IReadOnlyList<SourceItemLocationReceipt> verifiedLocations,
        uint owner,int generation,long revision,SourceItemKey query)
    {
        if(catalog is null||verifiedGrants is null||verifiedLocations is null)
            return new(null,"unknown-task-item-prefix-authority");
        if(!catalog.Grants.ContainsKey(query))return new(null,"unsupported-query-item-definition");
        try
        {
            SourceItemGrantPolicy.ValidateHistory(verifiedGrants,owner,generation);
            foreach(var grant in verifiedGrants)
            {
                var definition=AuthorizedTaskItemGrant.FromCompiledFinish(catalog,grant.Context,grant.RawSourceArguments,grant.Name).Definition;
                if(!SourceItemGrantPolicy.ReceiptMatchesDefinition(grant,definition))return new(null,"unknown-prefix-definition");
            }
            if(!SourceItemLocationContract.TryReplay(catalog.Grants.Values.Select(SourceItemWireProjection.Capability).ToArray(),
                verifiedGrants.Select(SourceItemWireProjection.Receipt).ToArray(),verifiedLocations,owner,generation,revision,out var locations))
                return new(null,"unknown-prefix-location-history");
            var records=new List<GsTaskNativeItemRecord>();
            foreach(var grant in verifiedGrants.OrderBy(g=>g.InstanceId))
            {
                var key=grant.Key;
                if(key.Genre is <0 or >255||key.Detail is <0 or >255||key.Particular is <0 or >65535||grant.Quantity is <1 or >short.MaxValue)
                    return new(null,"unsupported-prefix-native-projection");
                if(!locations.TryGetValue(grant.InstanceId,out var location))return new(null,"unknown-prefix-location");
                records.Add(new(checked((int)grant.InstanceId),location.BagCell>=0?2:1,
                    new((byte)key.Genre,(byte)key.Detail,(ushort)key.Particular,(short)grant.Quantity,0)));
            }
            return GsTaskItemAvailability.CountDefault(query.Genre,query.Detail,query.Particular,records,true);
        }
        catch(InvalidDataException){return new(null,"unknown-task-item-prefix");}
        catch(InvalidOperationException){return new(null,"unknown-task-item-prefix-definition");}
        catch(ArgumentException){return new(null,"unknown-task-item-prefix");}
        catch(OverflowException){return new(null,"unsupported-task-item-prefix-range");}
    }
}
