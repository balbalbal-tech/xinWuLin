using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Bounded pending-operation staging. No inventory mutation occurs until Finish
// validates the final typed receipt and both complete original102 identities.
internal sealed class MobileRootWeaponPairBuffer(MobileRootWeaponSupplyRequest request)
{
    private readonly Dictionary<uint,InventoryCreateMessage> _items=[];
    private bool _finished;
    internal int Count=>_items.Count;
    internal static bool Namespace(uint wire,uint character)=>MobileRootWeaponInventoryCatalog.Entries.Any(e=>wire==(e.WirePrefix|character));
    internal void Add(InventoryCreateMessage message)
    {
        if(_finished||request.Action!="grant"||_items.Count>=2)throw new InvalidDataException("root_weapon_supply_unexpected_102");
        var w=message.Item.Item;var d=MobileRootWeaponInventoryCatalog.Find(w.TypeId);
        if(d is null||message.Storage!=1||message.Item.Slot>=64||w.Count!=1||w.Owner!=request.CharacterId||w.Creator!=request.CharacterId||w.Status!=0||
            w.Guid!=MobileRootWeaponInventoryCatalog.WireGuid(request.CharacterId,w.TypeId)||w.SerialNumber!=w.Guid||
            _items.ContainsKey(w.TypeId)||_items.Values.Any(v=>v.Item.Slot==message.Item.Slot))throw new InvalidDataException("root_weapon_supply_102_identity");
        _items.Add(w.TypeId,message);
    }
    internal static void ValidateReply(MobileRootWeaponSupplyRequest request,ushort op,MobileRootWeaponSupplyReply r)
    {
        if(r.Version!=1||r.RequestId!=request.RequestId||r.RequestOpcode!=op||r.Action!=request.Action||r.PolicyId!=MobileRootWeaponSupplyContract.PolicyId||r.PolicyVersion!=1||
            r.CapabilitySha256!=MobileRootWeaponSupplyContract.Sha256||r.CharacterId!=request.CharacterId||r.Generation!=request.Generation||r.MovementSession!=request.MovementSession||
            r.MapId!=request.MapId||r.TargetNpc!=request.TargetNpc||r.Code is null||r.Code.Length>256||
            r.State is not null&&!MobileRootWeaponSupplyContract.ValidState(r.State,r.CharacterId)||r.Accepted&&(!r.Saved||r.State is null)||
            r.Action!="grant"&&r.Grant is not null||!r.Accepted&&r.Grant is not null)
            throw new InvalidDataException("root_weapon_supply_reply_identity");
    }
    internal IReadOnlyList<InventoryCreateMessage> Finish(MobileRootWeaponSupplyReply r)
    {
        if(_finished)throw new InvalidDataException("root_weapon_supply_duplicate_reply");
        ValidateReply(request,MobileRootWeaponSupplyContract.Grant,r);
        if(!r.Accepted||r.WasReplay)
        {
            if(_items.Count!=0)throw new InvalidDataException("root_weapon_supply_rejected_or_replay_102");
            if(r.Accepted&&(!MobileRootWeaponSupplyContract.ValidGrant(r.Grant,request.CharacterId)||r.Grant!.OperationId!=MobileRootWeaponSupplyContract.OperationId(request)||r.Grant.RequestHash!=MobileRootWeaponSupplyContract.RequestHash(request)))
                throw new InvalidDataException("root_weapon_supply_replay_receipt");
            _finished=true;return [];
        }
        var g=r.Grant;
        if(!MobileRootWeaponSupplyContract.ValidGrant(g,request.CharacterId)||_items.Count!=2||g!.OperationId!=MobileRootWeaponSupplyContract.OperationId(request)||
            g.RequestHash!=MobileRootWeaponSupplyContract.RequestHash(request)||g.OwnerRevisionBefore!=request.ExpectedOwnerRevision||
            g.PlayerRevisionBefore<request.ExpectedPlayerRevision||g.ActorRevision!=request.ExpectedActorRevision||r.State is not{HasExtension:true} s||
            s.OwnerRevision!=g.OwnerRevisionAfter||s.PlayerRevision!=g.PlayerRevisionAfter||s.ActorRevision!=g.ActorRevision)
            throw new InvalidDataException("root_weapon_supply_incomplete_receipt");
        foreach(var i in g.Items)
        {
            if(!_items.TryGetValue(i.Type,out var wire)||i.WireGuid!=wire.Item.Item.Guid||i.Serial!=wire.Item.Item.SerialNumber||i.Storage!=wire.Storage||i.Slot!=wire.Item.Slot||!s.Items.Contains(i))
                throw new InvalidDataException("root_weapon_supply_receipt_102_mismatch");
        }
        _finished=true;return g.Items.Select(i=>_items[i.Type]).ToArray();
    }
}
