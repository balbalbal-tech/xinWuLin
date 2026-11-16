using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // Display ownership only. No request, pause, resume or controller retirement.
    private enum OrdinaryDetailKind { Retaliation, Lethal, EarlyGas }
    private sealed record OrdinaryDetailSelection(OrdinaryDetailKind Kind,uint Character,int Generation,string Movement,int Map,Control Page);
    private OrdinaryDetailSelection? _ordinaryDetailSelection;

    private bool OrdinaryDetailCurrent(OrdinaryDetailSelection selection)=>
        ReferenceEquals(selection,_ordinaryDetailSelection)&&ReferenceEquals(selection.Page,_page)&&Page=="adventure"&&
        GodotObject.IsInstanceValid(selection.Page)&&!selection.Page.IsQueuedForDeletion();
    private bool TryOrdinaryDetail(OrdinaryDetailKind kind,uint character,int generation,string movement,int map,out OrdinaryDetailSelection selection)
    {
        selection=_ordinaryDetailSelection!;
        return selection is not null&&OrdinaryDetailCurrent(selection)&&selection.Kind==kind&&selection.Character==character&&
            selection.Generation==generation&&selection.Movement==movement&&selection.Map==map;
    }
    private void ClearOrdinaryDetail(OrdinaryDetailKind kind)
    {
        if(_ordinaryDetailSelection?.Kind==kind)_ordinaryDetailSelection=null;
    }
    private OrdinaryDetailSelection? SelectOrdinaryDetail(OrdinaryDetailKind kind,uint character,int generation,string movement,int map)
    {
        if(Page!="adventure"||character==0||generation<1||string.IsNullOrEmpty(movement)||
            !GodotObject.IsInstanceValid(_page)||_page.IsQueuedForDeletion())return null;
        // A new reference is the token, including selection of the same panel.
        var selection=new OrdinaryDetailSelection(kind,character,generation,movement,map,_page);
        _ordinaryDetailSelection=selection;
        var retaliation=_retaliationPanel;var lethal=_lethalPanel;var early=_earlyGasPanel;
        _retaliationPanel=null;_lethalPanel=null;_earlyGasPanel=null;
        _retaliationVisible=false;_lethalVisible=false;
        // Retire all references before any UI callback. Only captured old panels
        // are hidden/freed; a reentrant selection and its new panels remain intact.
        HideOrdinaryDetail(retaliation);HideOrdinaryDetail(lethal);HideOrdinaryDetail(early);
        return OrdinaryDetailCurrent(selection)?selection:null;
    }
    private static void HideOrdinaryDetail(Control? panel)
    {
        if(panel is null||!GodotObject.IsInstanceValid(panel)||panel.IsQueuedForDeletion())return;
        panel.Visible=false;
        if(GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion())panel.QueueFree();
    }
}
