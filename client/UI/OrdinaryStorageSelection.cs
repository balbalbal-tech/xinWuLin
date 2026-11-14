using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

// NEW local preview, not an authorization or server reservation.
internal sealed record OrdinaryStorageSelection(OrdinaryStorageState Context,OrdinaryStorageItem Item,bool Deposit,int Page,long Epoch)
{
    internal static OrdinaryStorageSelection? Capture(OrdinaryStorageState state,OrdinaryStorageItem item,bool deposit,int page,long epoch)
    {
        var selection=new OrdinaryStorageSelection(state,item,deposit,page,epoch);
        return selection.Matches(state,page,epoch)?selection:null;
    }
    internal bool Matches(OrdinaryStorageState? state,int page,long epoch) =>
        ReferenceEquals(Context,state)&&Page==page&&Epoch==epoch&&Context.CharacterId>0&&Context.Generation>0&&
        Context.Unlocked&&Item.InstanceId>0&&Item.Generation>0&&Item.Quantity==1&&Item.Slot>=0&&Item.Slot<(Deposit?64:24)&&
        (Deposit?Context.Depositable:Context.Stored).Contains(Item)&&
        (Deposit?Context.BagItems:Context.Stored).Any(i=>ReferenceEquals(i,Item))&&
        (Deposit?Context.BagItems:Context.Stored).Count(i=>i.InstanceId==Item.InstanceId)==1&&
        (Deposit?Context.BagItems:Context.Stored).Count(i=>i.Slot==Item.Slot)==1;
}
