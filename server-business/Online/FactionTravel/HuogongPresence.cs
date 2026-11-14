using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.FactionTravel;
// NEW exact client-instance bridge, not original GS coordinate equivalence.
internal static class HuogongPresence
{
    internal const string Key="huo-gong-tou";
    internal const uint SourceSpawnId=15288;
    internal static readonly AdventureVisibleNpc Visible=new(Key,"伙工头","npc_10048",new Vec3(45.9552001953125f,0,56.35770034790039f),180,false,false);
}
