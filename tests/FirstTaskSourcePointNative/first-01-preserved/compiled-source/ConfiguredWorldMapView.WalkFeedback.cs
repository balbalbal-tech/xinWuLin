using Godot;

namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private WorldMapPointWalkSelection? _walkRequest;
    private Control? _walkRequestMarker;

    // Main calls this only after beginning an ordinary Move send. This is a
    // request receipt, never a server-approved path or another action button.
    public void ShowSubmittedPoint(WorldMapPointWalkSelection point)
    {
        if(!CurrentPointRequest(point))return;
        _walkRequest=point;
        UpdateLocation();
    }
    public void ClearPointWalkFeedback()
    {
        _walkRequest=null;
        UpdateLocation();
    }
    private void ObservePointWalkLocation(uint mapId,double x,double z,long epoch,OriginalWorldMapLocalMap? projection)
    {
        if(_walkRequest is not{} request)return;
        if(request.MapId!=mapId||request.OwnerEpoch!=epoch||projection is null||
            !double.IsFinite(x)||!double.IsFinite(z)||x<projection.MinX||x>projection.MaxX||z<projection.MinZ||z>projection.MaxZ||
            Math.Abs(x-request.X)<=.05&&Math.Abs(z-request.Z)<=.05)
            _walkRequest=null;
    }
    private void CreatePointWalkFeedback(Control holder)
    {
        var marker=new Panel{Name="WorldMapWalkRequestedPoint",Size=new(22,22),MouseFilter=MouseFilterEnum.Ignore,Visible=false};
        marker.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=Colors.Transparent,BorderColor=new Color("65d7ff"),
            BorderWidthLeft=2,BorderWidthTop=2,BorderWidthRight=2,BorderWidthBottom=2});
        holder.AddChild(marker);_walkRequestMarker=marker;
    }
    private void RefreshPointWalkFeedback(OriginalWorldMapLocalMap projection,Vector2 size)
    {
        if(_walkRequestMarker is not{} marker||!GodotObject.IsInstanceValid(marker))return;
        marker.Visible=false;
        if(!IsOpen||!_detail||_walkRequest is not{} request||request.MapId!=_state.CurrentMapId||
            request.MapId!=_state.SelectedMapId||request.OwnerEpoch!=_state.OwnerEpoch||!ExperimentalMapAllowed(request.MapId))return;
        marker.Position=new Vector2((float)((request.X-projection.MinX)/(projection.MaxX-projection.MinX)*size.X),
            (float)((projection.MaxZ-request.Z)/(projection.MaxZ-projection.MinZ)*size.Y))-marker.Size/2;
        marker.Visible=true;
        if(_currentPosition is not null)_currentPosition.Text+=$"\n□ 步行请求点 X {Number(request.X)} / Z {Number(request.Z)}（不是已确认路线）";
    }
}
