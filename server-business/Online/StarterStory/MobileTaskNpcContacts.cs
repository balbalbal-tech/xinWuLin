using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
namespace Jianxia2.BusinessHost.StarterStory;

// Only the explicitly configured task catalog receives the extra NEW contact.
// Legacy city-tour, fixed GS-origin adapters and default task roots are unchanged.
internal static class MobileTaskNpcContacts
{
    internal static AdventureNavigationNpc? Resolve(TaskNpcRole role)
    {
        var ordinary=AdventureNavigation.Npcs.SingleOrDefault(n=>n.Key==role.Key);
        if(ordinary is not null)return ordinary;
        if(role.Key!=MobileTaskClothingNpcCatalog.NpcKey)return null;
        var d=MobileTaskClothingNpcCatalog.Find(role.SourceSpawnId);
        if(d is null||role.Name!=d.Name||role.EntryId!=d.PrototypeId||role.ModelId!=d.ModelId||role.Model!=MobileTaskClothingNpcCatalog.ModelResource||role.MapId!=d.MapId||role.SourceMapId!=d.GsMapId||Math.Abs(role.X-d.X)>0.00001||Math.Abs(role.Z-d.Z)>0.00001)return null;
        return CityTourContacts.Npcs.Single(n=>n.Key==MobileTaskClothingNpcCatalog.NpcKey);
    }
    internal static bool CanContact(AdventureNavigation navigation,AdventurePosition position,string key,IReadOnlyList<AdventureNavigationNpc> bindings)
    {
        var npc=bindings.SingleOrDefault(n=>n.Key==key);
        return npc is not null&&navigation.Contains(position)&&AdventureNavigation.TryQuantize(npc.Position.X,npc.Position.Z,out var target)&&
            AdventureNavigation.Distance(AdventureNavigation.Project(position),npc.Position)<=AdventureNavigation.InteractionRadius&&navigation.ContainsSegment(position,target);
    }
}
