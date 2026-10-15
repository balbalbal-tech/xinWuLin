using Jianxia2.Shared;
namespace Jianxia2.MobileMetric;

// Output-only NEW business projection. These numbers are NOT GS fixed1024.
public readonly record struct MetricBusinessMirror(long XQ16,long YQ16,int ScriptX,int ScriptY);
public static class MetricProjection
{
    public const double MetricUnitsPerScriptX=.32, MetricUnitsPerScriptY=-.16;
    public const double AnchorX=125.55599975585938,AnchorZ=52.40060043334961;
    public static MetricPoint ImportInitialFixedMillion(long x,long z)
    {
        var p=new MetricPoint(x/1000000d,z/1000000d);
        if(!p.IsValid) throw new ArgumentOutOfRangeException(nameof(x));
        return p;
    }
    public static bool TryBusinessMirror(MetricPoint point,out MetricBusinessMirror mirror) => TryBusinessMirror(point,MobileMapDefinition.Default,out mirror);
    public static bool TryBusinessMirror(MetricPoint point,MobileMapDefinition map,out MetricBusinessMirror mirror)
    {
        mirror=default; if(!point.IsValid) return false;
        double x=map.BusinessAnchorGsX+(point.X-map.BusinessAnchorX)/MetricUnitsPerScriptX,y=map.BusinessAnchorGsY+(point.Z-map.BusinessAnchorZ)/MetricUnitsPerScriptY;
        if(Math.Abs(x)>100000 || Math.Abs(y)>100000) return false;
        long qx=checked((long)Math.Round(x*65536,MidpointRounding.AwayFromZero));
        long qy=checked((long)Math.Round(y*65536,MidpointRounding.AwayFromZero));
        mirror=new(qx,qy,checked((int)Math.Floor(qx/65536d)),checked((int)Math.Floor(qy/65536d))); return true;
    }
}
