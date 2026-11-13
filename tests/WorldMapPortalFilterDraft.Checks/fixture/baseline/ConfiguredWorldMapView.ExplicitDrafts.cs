using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // Only explicit same-context zoom, portal sort and UI Refresh call this.
    // Never invoke from BuildWindow, selection or public lifecycle setters.
    private void PreserveExplicitLocalDrafts(long generation,WorldMapCatalog? catalog)
    {
        if(!Current(generation)||!_detail||catalog is null||!ReferenceEquals(catalog,_state.Catalog))return;
        var entity=_npcSearch;
        if(CurrentExplicitDraftControl(entity)&&entity!.Text!=_npcQuery)
        { _npcQuery=entity!.Text;_npcPage=0; }
        var x=_coordinateX;var z=_coordinateZ;
        if(_state.SelectedMapId==_state.CurrentMapId&&_coordinateDraftMap==_state.CurrentMapId&&
            _coordinateDraftEpoch==_state.OwnerEpoch&&CurrentExplicitDraftControl(x)&&CurrentExplicitDraftControl(z))
        { _coordinateXDraft=x!.Text;_coordinateZDraft=z!.Text; }
    }
    private bool CurrentExplicitDraftControl(LineEdit? input)=>input is not null&&
        GodotObject.IsInstanceValid(input)&&input.IsInsideTree()&&input.IsVisibleInTree()&&IsAncestorOf(input);
}
