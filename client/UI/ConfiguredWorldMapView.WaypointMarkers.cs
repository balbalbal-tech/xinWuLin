using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // Read-only image annotations, not a connected path or an input surface.
    private Action<IReadOnlyList<LocalWaypoint>> CreateLocalWaypointMarkers(OriginalWorldMapLocalMap map,Func<bool> current)
    {
        var preview=_detailEntityPreview;var projection=_detailImageMap;var size=_detailImageSize;
        if(!current()||projection is null||projection.MapId!=map.MapId||preview is null||
            !GodotObject.IsInstanceValid(preview)||preview.IsQueuedForDeletion()||
            preview.GetParent() is not Control holder||size.X<=0||size.Y<=0)return _=>{};
        var layer=new Control{Name="WorldMapLocalWaypointMarkers",MouseFilter=MouseFilterEnum.Ignore,Size=size};
        holder.AddChild(layer);
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree();
        bool CurrentLayer()=>current()&&ReferenceEquals(projection,_detailImageMap)&&_detailImageSize==size&&
            ReferenceEquals(preview,_detailEntityPreview)&&Live(preview)&&Live(holder)&&Live(layer)&&
            holder.IsVisibleInTree()&&IsAncestorOf(holder)&&ReferenceEquals(preview.GetParent(),holder)&&
            ReferenceEquals(layer.GetParent(),holder);
        long revision=0;
        return points=>
        {
            if(!CurrentLayer())return;
            long own=++revision;
            foreach(Node child in layer.GetChildren())
            {
                layer.RemoveChild(child);
                if(GodotObject.IsInstanceValid(child)&&!child.IsQueuedForDeletion())child.QueueFree();
                if(!CurrentLayer()||own!=revision)return;
            }
            for(int i=0;i<Math.Min(8,points.Count);i++)
            {
                var point=points[i];
                if(!WorldMapCoordinateInspect.TryLocate(map,point.X.ToString("R",CultureInfo.InvariantCulture),
                    point.Z.ToString("R",CultureInfo.InvariantCulture),size.X,size.Y,size.X,size.Y,out var at,out _))continue;
                var anchor=new ColorRect{Name="WorldMapWaypointAnchor_"+(i+1),Color=Ui.Gold,
                    MouseFilter=MouseFilterEnum.Ignore,Size=new(4,4),Position=new((float)at.X-2,(float)at.Y-2)};
                layer.AddChild(anchor);if(!CurrentLayer()||own!=revision)return;
                var caption=Ui.Label((i+1).ToString(CultureInfo.InvariantCulture),14,Ui.Gold);
                caption.Name="WorldMapWaypointNumber_"+(i+1);caption.MouseFilter=MouseFilterEnum.Ignore;
                layer.AddChild(caption);if(!CurrentLayer()||own!=revision)return;
                var extent=caption.GetCombinedMinimumSize();
                // Only the caption is inset at an image edge; the point itself is never clamped.
                caption.Position=new(Mathf.Clamp((float)at.X+3,0,Mathf.Max(0,size.X-extent.X)),
                    Mathf.Clamp((float)at.Y-extent.Y,0,Mathf.Max(0,size.Y-extent.Y)));
                if(!CurrentLayer()||own!=revision)return;
            }
        };
    }
}
