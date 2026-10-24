using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.SourceItems;
internal static class SourceItemWireProjection
{
    internal static SourceItemGrantCapability Capability(SourceItemGrantDefinition d)
    {
        var o = d.Row.Origin;
        var result = new SourceItemGrantCapability(d.Key.Genre, d.Key.Detail, d.Key.Particular, d.Name, d.Weight,
            d.RequiredLevelMetadata, o.Authority, o.Commit, o.SourcePath, o.Bytes, o.SourceSha256, o.GitBlob,
            o.PhysicalLine, o.RowSha256, o.Identity, d.Identity, d.PolicyIdentity, SourceItemCatalog.PolicyId,
            SourceItemCatalog.Mechanism, !d.CanEquip, d.CanEquip, false, false) {SourceArgumentCount=d.SourceArgumentCount,SourceEquipmentSlot=d.Equipment?.NativeSlot??0,EquipmentSlot=d.Equipment?.InventorySlot??0,EquipmentMechanism=d.Equipment?.Mechanism??""};
        return SourceItemGrantContract.IsCapabilityValid(result) ? result : throw new InvalidDataException("source_item_wire_capability");
    }
    internal static SourceItemGrantReceiptView Receipt(SourceItemGrantReceipt r)
    {
        var c = r.Context;
        return new(c.OwnerId, c.OwnerGeneration, c.Sequence, c.TaskId, c.ActionSourceId, c.TaskDefinitionIdentity,
            c.OperationId, c.RequestHash, c.PlayerRevisionBefore, c.PlayerRevisionAfter, c.AcceptedMs,
            r.InstanceId, r.InstanceGeneration, r.Quantity, r.InitialBagCell, r.SourceIdentity, r.DefinitionIdentity,
            r.CapabilityIdentity, TaskOnlySourceItemInventoryAdapter.ReceiptIdentity(r));
    }
}
