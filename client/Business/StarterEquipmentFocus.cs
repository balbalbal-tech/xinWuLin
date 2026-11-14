using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// Read-only focus projection from the exact saved ordinary equipment reply.
internal static class StarterEquipmentFocus
{
    internal const string Catalog="a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec";
    internal static long From(StarterStoryReply reply,string requestId,ushort opcode,long instance,int itemGeneration,
        uint character,int generation,long previousRevision,long now)
    {
        if(opcode is not(StarterStoryOp.Equip or StarterStoryOp.Unequip)||instance<=0||itemGeneration<1||
            reply.RequestId!=requestId||reply.RequestOpcode!=opcode||!reply.Accepted||!reply.Saved||!reply.Enabled||
            reply.State is not{} state||state.CharacterId!=character||state.Generation!=generation||state.Revision<=previousRevision||
            reply.InventoryContext is not{} context||context.CharacterId!=character||context.Generation!=generation||
            context.Revision!=state.Revision||context.Session.Length==0||context.ExpiresUnixMs<=now)return 0;
        var matches=state.Items.Where(i=>i.InstanceId==instance).ToArray();
        if(matches.Length!=1)return 0;
        var item=matches[0];
        if(item.Generation!=itemGeneration||item.Genre!=0||item.Detail!=0||item.Particular!=10015||item.Quantity!=1||item.SourceCatalogSha256!=Catalog)return 0;
        bool position=opcode==StarterStoryOp.Equip?item.EquipmentSlot==2&&item.BagCell==-1:
            item.EquipmentSlot==0&&item.BagCell>=0&&item.BagCell<state.FreeCells+state.Items.Count(i=>i.BagCell>=0);
        return position?instance:0;
    }
}
