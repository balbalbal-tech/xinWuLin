using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private Node2D? _mapFacingIndicator;
    private (uint Map,long Epoch,ulong Actor)? _mapFacingOwner;
    public void BindMapFacingOwner(uint map,long epoch,ulong actor)
    {
        if(actor==0||map!=_state.CurrentMapId||epoch!=_state.OwnerEpoch)return;
        _mapFacingOwner=(map,epoch,actor);HideMapFacing();
    }
    public void RetireMapFacingOwner(){_mapFacingOwner=null;HideMapFacing();}
    public void HideMapFacing()
    {if(_mapFacingIndicator is{} arrow&&GodotObject.IsInstanceValid(arrow))arrow.Visible=false;}
    private void CreateMapFacingIndicator(TextureRect marker)
    {
        // NEW geometry retains the original circular position icon. It is not
        // an invented reconstruction of the original player's arrow sprite.
        var arrow=new Node2D{Name="WorldMapFacingArrow",Position=marker.Size/2,Visible=false};
        arrow.AddChild(new Line2D{Name="FacingStem",Points=[new(0,-7),new(0,-17)],Width=2,DefaultColor=Ui.Jade,Antialiased=true});
        arrow.AddChild(new Polygon2D{Name="FacingTip",Polygon=[new(0,-22),new(-4,-13),new(4,-13)],Color=Ui.Jade});
        marker.AddChild(arrow);_mapFacingIndicator=arrow;
    }
    public void UpdateMapFacing(uint map,long epoch,ulong actor,float? renderedYaw)
    {
        if(_mapFacingOwner is not{} owner||owner!=(map,epoch,actor)||
            map!=_state.CurrentMapId||epoch!=_state.OwnerEpoch)return;
        if(_mapFacingIndicator is not{} arrow||!GodotObject.IsInstanceValid(arrow))return;
        bool visible=IsOpen&&_detail&&_state.SelectedMapId==map&&ExperimentalMapAllowed(map)&&
            _currentMarker is{} marker&&GodotObject.IsInstanceValid(marker)&&marker.Visible&&
            renderedYaw is float value&&float.IsFinite(value);
        arrow.Visible=visible;
        // Source +Z maps upward; rendered +Z is reflected. The geometry starts
        // upward, so -rendered yaw matches the current axis-aligned projection.
        if(visible)arrow.Rotation=Mathf.Wrap(-renderedYaw!.Value,-Mathf.Pi,Mathf.Pi);
    }
}
