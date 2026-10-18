using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business
{
    internal partial class OrdinaryObjectActorAdapter
    {
        private sealed record Shown(New_OrdinaryObject Entry,object Creation,OrdinaryAssetContract Asset,ActorView Actor);
        private readonly Dictionary<ObjGuid,Shown> shown=[];
        private readonly New_OrdinaryRenderScope scope;
        private bool Current()=>scope.Registry.Active;
        internal OrdinaryObjectActorAdapter(New_OrdinaryRenderScope value,New_OrdinaryObject entry)
        {scope=value;shown[entry.Guid]=new(entry,entry.CreationIdentity,OrdinaryAssetContract.Male1011,new());}
        internal float? InspectHeading(New_OrdinaryObject entry)=>RemoteCombatHeading(scope.Project(entry));
    }
}
