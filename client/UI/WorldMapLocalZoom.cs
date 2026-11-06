namespace Jianxia2.Client.UI;

// NEW display-only fit-relative zoom, not an original default or movement rule.
public readonly record struct WorldMapLocalImageLayout(double ViewportWidth,double ViewportHeight,double CanvasWidth,double CanvasHeight);
public static class WorldMapLocalZoom
{
    // NEW fixed 11-step, fit-relative display rule. Original button increments
    // do not establish slider drag quantization or its actual startup scale.
    public const int MaxStep=10;
    public static int ClampStep(int step)=>Math.Clamp(step,0,MaxStep);
    public static int Shift(int step,int direction)=>Math.Clamp(ClampStep(step)+Math.Sign(direction),0,MaxStep);
    public static bool TryLayout(OriginalWorldMapLocalMap? map,double maxWidth,double maxHeight,int step,out WorldMapLocalImageLayout layout)
    {
        layout=default;
        if(map is null||map.Width<=0||map.Height<=0||!double.IsFinite(maxWidth)||!double.IsFinite(maxHeight)||maxWidth<=0||maxHeight<=0)return false;
        double fit=Math.Min(maxWidth/map.Width,maxHeight/map.Height);
        double width=map.Width*fit,height=map.Height*fit,scale=1+ClampStep(step)/10d;
        double canvasWidth=width*scale,canvasHeight=height*scale;
        if(!double.IsFinite(width)||!double.IsFinite(height)||!double.IsFinite(canvasWidth)||!double.IsFinite(canvasHeight)||
            width<=0||height<=0||canvasWidth<=0||canvasHeight<=0)return false;
        layout=new(width,height,canvasWidth,canvasHeight);return true;
    }
}
