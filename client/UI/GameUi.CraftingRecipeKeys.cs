using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private bool LiveCraftingRecipe(SourcePrefabView panel,Button button,int id)=>
        CurrentCraftingPanel(panel)&&ReferenceEquals(_sourcePanel,panel)&&
        panel.IsInsideTree()&&panel.IsVisibleInTree()&&
        GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
        button.IsInsideTree()&&button.IsVisibleInTree()&&!button.Disabled&&
        _craftingRecipeButtons.TryGetValue(id,out var current)&&ReferenceEquals(current,button);
    private void SelectCraftingRecipe(SourcePrefabView panel,Button button,int id,bool focus)
    {
        if(!LiveCraftingRecipe(panel,button,id))return;
        long epoch=OrdinaryCraftingViewEpoch;
        long render=_craftingRenderGeneration;
        if(OrdinaryCraftingRecipeId!=id)
        {
            OrdinaryCraftingRecipeId=id;epoch=++OrdinaryCraftingViewEpoch;
            _craftingCount=1;_craftingSelectionLimit=0;_craftingCountAdjustment="";
            bool Current()=>_craftingRenderGeneration==render&&OrdinaryCraftingViewEpoch==epoch&&OrdinaryCraftingRecipeId==id&&LiveCraftingRecipe(panel,button,id);
            // Only local selection changes. The controller must refresh admitted offers.
            UpdateCraftingCount(panel,true,Current);
        }
        if(focus&&_craftingRenderGeneration==render&&OrdinaryCraftingViewEpoch==epoch&&OrdinaryCraftingRecipeId==id&&LiveCraftingRecipe(panel,button,id))
            button.GrabFocus(); // No mutation after the focus callback.
    }
    private void BindCraftingRecipeKeys(SourcePrefabView panel,Button button,int id)
    {
        button.GuiInput+=input=>
        {
            if(input is not InputEventKey{Pressed:true,Echo:false} key||key.CtrlPressed||key.AltPressed||key.ShiftPressed||key.MetaPressed||
                key.Keycode is not(Key.Up or Key.Down)||!LiveCraftingRecipe(panel,button,id)||!button.HasFocus())return;
            int target=id+(key.Keycode==Key.Down?1:-1);
            button.AcceptEvent();
            if(!_craftingRecipeButtons.TryGetValue(target,out var next)||!LiveCraftingRecipe(panel,next,target))return;
            SelectCraftingRecipe(panel,next,target,true);
        };
    }
}
