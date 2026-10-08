using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.NoviceHunting;
internal static class NoviceContacts
{
    // Source Unity24870/entry1467/model4252; GS100 locator1415,3057 is a hint.
    internal static readonly AdventureNavigationNpc Baixiaosheng=new("baixiaosheng","百晓生",1415,3057,24870,1467,"npc_10132",new Vec3(64.1633f,0,39.2458f),180,0,"NEW GS100 semantic contact; original Unity display anchor");
    internal static IReadOnlyList<AdventureNavigationNpc> AllNpcs=>StarterTownContacts.AllNpcs.Append(Baixiaosheng).ToArray();
    internal static IReadOnlyList<AdventureNavigationNpc> ForGender(string gender)=>StarterTownContacts.ForGender(gender).Append(Baixiaosheng).ToArray();
    internal static bool CanContact(AdventureNavigation nav,AdventurePosition p,string key)=>key==Baixiaosheng.Key&&nav.Contains(p)&&AdventureNavigation.TryQuantize(Baixiaosheng.Position.X,Baixiaosheng.Position.Z,out var target)&&AdventureNavigation.Distance(AdventureNavigation.Project(p),Baixiaosheng.Position)<=AdventureNavigation.InteractionRadius&&nav.ContainsSegment(p,target);
    internal static void Validate(AdventureNavigation nav)
    {
        foreach(var point in Enumerable.Range(1,NovicePolicy.RabbitCount).Select(id=>AdventureNavigation.Project(RabbitPosition(id))).Append(Baixiaosheng.Position))
            if(!AdventureNavigation.TryQuantize(point.X,point.Z,out var position)||!nav.Contains(position)||!nav.TryPlan(AdventureNavigation.NewSpawn,point.X,point.Z,out _,out _))throw new InvalidDataException("novice_anchor_unreachable");
    }
    internal static AdventurePosition RabbitPosition(int id)
    {
        if(id is <1 or >NovicePolicy.RabbitCount)throw new InvalidDataException("rabbit_id");
        // NEW finite encounter on previously admitted walkable training-area strip.
        if(!AdventureNavigation.TryQuantize(64+(id-1)%5,75+(id-1)/5,out var p))throw new InvalidDataException("rabbit_anchor");return p;
    }
}
