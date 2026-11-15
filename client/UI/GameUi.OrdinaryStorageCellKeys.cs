using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    // NEW focus navigation only. Never invoke a cell's action or confirmation.
    private void BindStorageCellKeys(StorageCell cell)
    {
        cell.Button.GuiInput+=input=>
        {
            if(input is not InputEventKey {Pressed:true,Echo:false} key||key.AltPressed||key.CtrlPressed||key.MetaPressed||key.ShiftPressed||
               key.Keycode is not (Key.Left or Key.Right or Key.Up or Key.Down))return;
            var panel=_storagePanel;var state=_storageUiState;
            long epoch=_storageRenderEpoch;int page=_storageBagPage;
            bool Current()=>StorageSelectionPanelCurrent(panel)&&ReferenceEquals(state,_storageUiState)&&epoch==_storageRenderEpoch&&page==_storageBagPage&&
                _storageRenderedPage==page&&!_storageUiBusy&&_storageUiFresh&&_storageCells.Contains(cell)&&
                GodotObject.IsInstanceValid(cell.Button)&&!cell.Button.IsQueuedForDeletion()&&cell.Button.IsVisibleInTree()&&!cell.Button.Disabled&&cell.Button.HasFocus();
            if(!Current()||cell.Warehouse&&cell.Index>=24)return;
            var grid=cell.Root.GetParent();
            int step=key.Keycode switch {Key.Left=>-1,Key.Right=>1,Key.Up=>-5,_=>5};
            bool horizontal=key.Keycode is Key.Left or Key.Right;
            int first=horizontal?cell.Index/5*5:0,last=horizontal?Math.Min(first+5,cell.Warehouse?24:30):(cell.Warehouse?24:30);
            StorageCell? destination=null;
            for(int index=cell.Index+step;index>=first&&index<last;index+=step)
            {
                var next=_storageCells.SingleOrDefault(c=>c.Index==index&&c.Warehouse==cell.Warehouse&&c.Expansion==cell.Expansion&&ReferenceEquals(c.Root.GetParent(),grid));
                if(next is not null&&GodotObject.IsInstanceValid(next.Button)&&!next.Button.IsQueuedForDeletion()&&next.Button.IsVisibleInTree()&&!next.Button.Disabled)
                {destination=next;break;}
            }
            // Own the key even at a boundary, so it cannot reach world movement.
            cell.Button.AcceptEvent();
            if(!Current()||destination is not{} target||!_storageCells.Contains(target)||
               !GodotObject.IsInstanceValid(target.Button)||target.Button.IsQueuedForDeletion()||!target.Button.IsVisibleInTree()||target.Button.Disabled)return;
            target.Button.GrabFocus(); // No writes after synchronous focus callbacks.
        };
    }
}
