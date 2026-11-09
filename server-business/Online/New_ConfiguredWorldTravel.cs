using System.Collections.ObjectModel;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>No state mutation: the host atomically persists Position with its complete existing player/inventory object.</summary>
public sealed class NewConfiguredWorldTravelProposal
{
    internal object Owner{get;}
    public NewConfiguredWorldPosition Before{get;}
    public NewConfiguredWorldPosition After{get;}
    public NewConfiguredPortal Portal{get;}
    internal NewConfiguredWorldTravelProposal(object owner,NewConfiguredWorldPosition before,NewConfiguredWorldPosition after,NewConfiguredPortal portal)
    {Owner=owner;Before=before;After=after;Portal=portal;}
}
public sealed class NewConfiguredWorldTravel
{
    private readonly NewConfiguredWorldCatalog catalog;
    private readonly IReadOnlyDictionary<string,NewConfiguredPortalStatus> byKey;
    public IReadOnlyList<NewConfiguredPortalStatus> Portals{get;}
    public NewConfiguredWorldTravel(NewConfiguredWorldCatalog catalog,IEnumerable<NewConfiguredPortal> portals,bool includeNewWorldGuides=true)
    {
        this.catalog=catalog??throw new ArgumentNullException(nameof(catalog));ArgumentNullException.ThrowIfNull(portals);
        // Bound input enumeration before materialization. The guide graph is finite (at most 4096 squared forbidden).
        var list=portals.Take(8193).ToList();if(list.Count>8192)throw Bad("portal_budget");
        if(includeNewWorldGuides)
        {
            if(catalog.PlayableMaps.Count>512)throw Bad("guide_budget");
            // Explicit NEW network, not a recovered original path. One visible guide per map offers destinations.
            // Click-only travel avoids automatic ping-pong when arriving at a guide.
            foreach(var source in catalog.PlayableMaps)
            foreach(var target in catalog.PlayableMaps)
                if(source.ClientMapId!=target.ClientMapId&&!catalog.RequiresTravelAdmission(source.ClientMapId)&&!catalog.RequiresTravelAdmission(target.ClientMapId))list.Add(new($"NEW-guide:{source.ClientMapId}:{target.ClientMapId}",source.ClientMapId,
                    checked(0xE0000000u+source.ClientMapId),0,"四海传送使",catalog.Entry(source.ClientMapId).X,catalog.Entry(source.ClientMapId).Z,target.ClientMapId,0,catalog.Entry(target.ClientMapId).X,catalog.Entry(target.ClientMapId).Z,"NEW-configured-map-guide-network-v1"));
        }
        var index=new Dictionary<string,NewConfiguredPortalStatus>(StringComparer.Ordinal);
        foreach(var portal in list)
        {
            if(portal is null||portal.Key is not{Length:>0 and <=160}||portal.Key.Any(char.IsControl)||portal.Name is not{Length:>0 and <=256}||portal.Name.Any(char.IsControl)||portal.SpawnId==0||
                !NewConfiguredWorldContract.Finite(portal.X)||!NewConfiguredWorldContract.Finite(portal.Z)||!NewConfiguredWorldContract.Finite(portal.TargetX)||!NewConfiguredWorldContract.Finite(portal.TargetZ)||
                portal.Rule is not{Length:>0 and <=160}||!portal.Rule.StartsWith("NEW-",StringComparison.Ordinal)||portal.Rule.Any(char.IsControl))throw Bad("portal_shape");
            string code=catalog.RequiresTravelAdmission(portal.SourceClientMapId)||catalog.RequiresTravelAdmission(portal.TargetClientMapId)?NewConfiguredMapSourceContracts.TravelAdmissionPending:portal.SourceMapType!=1?"source_instance_type_unsupported":portal.TargetMapType!=1?"target_instance_type_unsupported":catalog.Find(portal.SourceClientMapId) is null?"source_map_unknown":catalog.Find(portal.TargetClientMapId) is null?"target_map_unknown":
                !catalog.Contains(portal.SourceClientMapId,portal.X,portal.Z)?"source_not_navigable":!catalog.Contains(portal.TargetClientMapId,portal.TargetX,portal.TargetZ)?"target_not_navigable":"";
            if(!index.TryAdd(portal.Key,new(portal,code.Length==0,code)))throw Bad("portal_duplicate");
        }
        byKey=new ReadOnlyDictionary<string,NewConfiguredPortalStatus>(index);Portals=Array.AsReadOnly(index.Values.ToArray());
    }
    public IReadOnlyList<NewConfiguredPortalStatus> ForMap(uint id)=>Array.AsReadOnly(Portals.Where(p=>p.Portal.SourceClientMapId==id).ToArray());
    public NewConfiguredWorldTravelProposal Prepare(NewConfiguredWorldPosition current,string key,long expectedMapEpoch,long expectedRevision)
    {
        NewConfiguredWorldContract.Validate(current);
        if(current.MapEpoch!=expectedMapEpoch||current.Revision!=expectedRevision)throw Bad("stale_scope");
        if(key is null||!byKey.TryGetValue(key,out var status)||!status.Available)throw Bad("portal_unavailable");
        var portal=status.Portal;
        if(current.ClientMapId!=portal.SourceClientMapId||!catalog.Contains(current.ClientMapId,current.X,current.Z))throw Bad("source_scope");
        double dx=current.X-portal.X,dz=current.Z-portal.Z;
        if(dx*dx+dz*dz>NewConfiguredWorldContract.PortalContactRadius*NewConfiguredWorldContract.PortalContactRadius||
            !catalog.ContainsSegment(current.ClientMapId,current.X,current.Z,portal.X,portal.Z))throw Bad("portal_contact_required");
        var target=catalog.RequirePlayable(portal.TargetClientMapId);
        if(!catalog.Contains(target.ClientMapId,portal.TargetX,portal.TargetZ))throw Bad("target_not_navigable");
        var after=new NewConfiguredWorldPosition(target.ClientMapId,target.RuntimeMapId,checked(current.MapEpoch+1),checked(current.Revision+1),portal.TargetX,portal.TargetZ);
        return new(this,current,after,portal);
    }
    public void ValidateCommit(NewConfiguredWorldPosition current,NewConfiguredWorldTravelProposal proposal)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        if(!ReferenceEquals(proposal.Owner,this)||current!=proposal.Before)throw Bad("commit_stale");
        // Re-evaluate navigation/contact before the caller's atomic whole-player replacement.
        var next=Prepare(current,proposal.Portal.Key,current.MapEpoch,current.Revision);
        if(next.After!=proposal.After)throw Bad("commit_identity");
    }
    private static InvalidOperationException Bad(string reason)=>new("configured_world_travel_"+reason);
}
