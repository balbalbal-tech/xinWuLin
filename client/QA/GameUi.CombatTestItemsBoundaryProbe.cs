using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal SourcePrefabView? C2BoundaryPanel=>_combatItemsPanel;
    internal SourcePrefabView? C2BoundaryTip=>_sourceItemTip;
    internal bool C2BoundaryBusy=>_combatItemsBusy;
    internal Control C2BoundaryModal=>_modal;
    internal Button[] C2BoundaryItemButtons(long id,bool equipped=false)
    {
        string prefix=(equipped?"CombatTestEquippedItem_":"CombatTestBagItem_")+id;
        return _combatItemsPanel is{} panel?Tree(panel).OfType<Button>().Where(b=>b.Name.ToString()==prefix||b.Name.ToString().StartsWith(prefix+"_Icon",StringComparison.Ordinal)).ToArray():[];
    }
    internal Button[] C2BoundaryActions()=>_sourceItemTip is{} tip?Tree(tip).OfType<Button>().Where(b=>b.Name.ToString().StartsWith("CombatTestItemAction_",StringComparison.Ordinal)).ToArray():[];
    internal Button C2BoundaryPage(bool next)=>Tree(_combatItemsPanel!).OfType<Button>().Single(b=>b.Name==(next?"CombatTestBagNext":"CombatTestBagPrevious"));
    internal Label[] C2BoundaryNames()=>_combatItemsPanel is{} panel?Tree(panel).OfType<Label>().Where(l=>l.Name=="CombatTestOwnedItemName").ToArray():[];
    internal bool C2BoundaryNameMatchesAuthoredRect(Label label)
    {
        // The source slot itself is a zero-sized legacy GameObject. Its direct
        // Button owns the authored 90x90 bag / 78x78 equipment rectangle.
        if(label.GetParent() is not Control slot)return false;
        var source=slot.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Size.X>0&&b.Size.Y>0);
        if(source is null)return false;
        return slot.Size==Vector2.Zero&&label.Size.X>0&&label.Size.Y>0&&
            label.Position.IsEqualApprox(source.Position)&&label.Size.IsEqualApprox(source.Size)&&
            label.GetGlobalRect().Position.IsEqualApprox(source.GetGlobalRect().Position)&&
            label.GetGlobalRect().Size.IsEqualApprox(source.GetGlobalRect().Size)&&
            (source.Size.IsEqualApprox(new Vector2(90,90))||source.Size.IsEqualApprox(new Vector2(78,78)));
    }
}
