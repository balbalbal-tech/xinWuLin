namespace Jianxia2.Client.UI;

// NEW static configuration-point distance, never a path cost, proximity
// admission, live entity location or arrival decision.
public static class WorldMapEntityDistance
{
    public static bool TryMeasure(uint currentMap,double? x,double? z,OriginalWorldMapLocalMap? projection,
        WorldMapCatalogNpc? point,out double distance)
    {
        distance=0;
        if(projection is null||point is null||currentMap==0||projection.MapId!=currentMap||point.MapId!=currentMap||
            x is not double px||z is not double pz||
            !double.IsFinite(projection.MinX)||!double.IsFinite(projection.MaxX)||
            !double.IsFinite(projection.MinZ)||!double.IsFinite(projection.MaxZ)||
            projection.MinX>=projection.MaxX||projection.MinZ>=projection.MaxZ)return false;
        bool Inside(double a,double b)=>double.IsFinite(a)&&double.IsFinite(b)&&
            a>=projection.MinX&&a<=projection.MaxX&&b>=projection.MinZ&&b<=projection.MaxZ;
        if(!Inside(px,pz)||!Inside(point.X,point.Z))return false;
        double dx=Math.Abs(point.X-px),dz=Math.Abs(point.Z-pz);
        double high=Math.Max(dx,dz),low=Math.Min(dx,dz);
        if(!double.IsFinite(high))return false;
        double result=high==0?0:high*Math.Sqrt(1+(low/high)*(low/high));
        if(!double.IsFinite(result))return false;
        distance=result;return true;
    }
}
